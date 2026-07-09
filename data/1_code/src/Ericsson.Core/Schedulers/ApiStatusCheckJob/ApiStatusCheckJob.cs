using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EPiServer;
using EPiServer.Core;
using EPiServer.DataAbstraction;
using EPiServer.PlugIn;
using Ericsson.Configuration;
using Ericsson.Core.Helpers;
using Ericsson.Core.Models;
using Ericsson.Core.Models.Entities;
using Ericsson.Core.Models.Pages;
using Ericsson.Core.Schedulers.ApiStatusCheckJob.Models;
using Ericsson.Core.Schedulers.Base;
using Ericsson.Core.Schedulers.Marketplace.Interfaces;
using Ericsson.Core.Schedulers.ProductCatalog.Helper;
using Ericsson.Core.Schedulers.ProductCatalog.Interfaces;
using Ericsson.Core.Services.Interfaces.MailService;
using Ericsson.Core.Services.Interfaces.Repository;
using Ericsson.Core.WebApi.ClientTypes;
using Ericsson.Core.WebApi.Interfaces;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace Ericsson.Core.Schedulers.ApiStatusCheckJob;

[ScheduledPlugIn(DisplayName = "3rd API status check - customized", Description =
        "This job checks the status of 3rd party APIs (product catalog, marketplace, ebusiness) and logs the results.",
    GUID = JobId,
    IntervalType = ScheduledIntervalType.Days, IntervalLength = 1)]
public class ApiStatusCheckJob : EricssonBaseScheduleJobAsync
{
    public const string JobId = "7c912aa3-417c-4340-b75c-24abcae3c501";
    public const string SuccessStatus = "Success";
    public const string ErrorStatus = "Error";

    private static readonly string TempFolderLocation = $@"{AppDomain.CurrentDomain.BaseDirectory}\{EriDocHelper.TempFolderLocation}";
    private const string PrefixTempFileName = "api_status_check_";
    private DirectoryInfo _tempFolderInfo;
    
    private readonly IEricssonApiStatusLogRepository _ericssonApiStatusLogRepository;

    private readonly IHttpClientHelper<Pcat> _productCatalogHttpClient;
    private readonly IHttpClientHelper<WebApi.ClientTypes.Marketplace> _marketplaceHttpClient;
    private readonly IHttpClientHelper<Ebiz> _ebusinessHttpClient;
    private readonly IHttpClientHelper<EriDoc> _eriDocHttpClient;
    private readonly IHttpClientHelper<Csr> _csrHttpClient;

    private readonly IMarketplaceHelper _marketplaceHelper;
    private readonly IEriDocHelper _eriDocHelper;
    private readonly IProductReaderHelper _productReaderHelper;
    
    private readonly IContentRepository _contentRepository;
    private readonly GeneralConfiguration _generalConfiguration;
    private readonly IMailService _mailService;
    
    public ApiStatusCheckJob(
        IEricssonApiStatusLogRepository ericssonApiStatusLogRepository,
        IHttpClientHelper<Pcat> productCatalogHttpClient,
        IHttpClientHelper<WebApi.ClientTypes.Marketplace> marketplaceHttpClient,
        IHttpClientHelper<Ebiz> ebusinessHttpClient,
        IHttpClientHelper<EriDoc> eriDocHttpClient,
        IHttpClientHelper<Csr> csrHttpClient,
        IContentRepository contentRepository, 
        IMarketplaceHelper marketplaceHelper, 
        IEriDocHelper eriDocHelper, 
        IProductReaderHelper productReaderHelper, 
        GeneralConfiguration generalConfiguration, 
        IMailService mailService)
    {
        _ericssonApiStatusLogRepository = ericssonApiStatusLogRepository;
        _contentRepository = contentRepository;
        
        _productCatalogHttpClient = productCatalogHttpClient;
        _marketplaceHttpClient = marketplaceHttpClient;
        _ebusinessHttpClient = ebusinessHttpClient;
        _eriDocHttpClient = eriDocHttpClient;
        _csrHttpClient = csrHttpClient;
        
        _marketplaceHelper = marketplaceHelper;
        _eriDocHelper = eriDocHelper;
        _productReaderHelper = productReaderHelper;
        _generalConfiguration = generalConfiguration;
        _mailService = mailService;
        
        //create temp folder to store eridoc files if not exists
        _tempFolderInfo = new DirectoryInfo(TempFolderLocation);
        if (!_tempFolderInfo.Exists)
            _tempFolderInfo.Create();
    }

    protected override async Task<string> ExecuteAsync()
    {
        var globalSiteSettings = SiteSettingHelpers.SettingRepository.GetGlobalSiteSettings();
        
        if (globalSiteSettings == null)
        {
            return "Global site settings not found.";
        }
        
        if (ContentReference.IsNullOrEmpty(globalSiteSettings.ApiStatusCheckInput))
        {
            return "API status check input not configured in global site settings.";
        }

        //ApiStatusCheckInput is JSON file. read JSON file and deserialize it to ApiConfiguration list
        var jsonFile = _contentRepository.Get<MediaData>(globalSiteSettings.ApiStatusCheckInput);

        List<ApiStatusCheckSetting> apiStatusCheckSettings = null;
        
        if (jsonFile is { BinaryData: not null })
        {
            await using var stream = jsonFile.BinaryData.OpenRead();

            using var reader = new StreamReader(stream);
            
            var fileContent = await reader.ReadToEndAsync();
            
            apiStatusCheckSettings = JsonConvert.DeserializeObject<List<ApiStatusCheckSetting>>(fileContent);
        }
        
        if(apiStatusCheckSettings == null || apiStatusCheckSettings.Count == 0)
        {
            return "No API status check settings found in the input file.";
        }

        var failedAPIs = new List<string>();
        
        foreach (var setting in apiStatusCheckSettings)
        {
            var result = new KeyValuePair<bool, Exception>(true, null);
            
            var log = new EricssonApiStatusLog
            {
                ServiceName = setting.ServiceName,
            };

            try
            {
                switch (setting.Category)
                {
                    case ApiStatusCheckCategory.EBusiness:
                        result = await VerifyEbusinessEndpointAsync(setting);
                        break;
                    case ApiStatusCheckCategory.Marketplace:
                        result = await VerifyMarketplaceEndpointAsync(setting);
                        break;
                    case ApiStatusCheckCategory.Portfolio:
                        result = await VerifyPortfolioEndpointAsync(setting);
                        break;
                    case ApiStatusCheckCategory.Eridoc:
                        result = await VerifyEridocEndpointAsync(setting);
                        break;
                }

                log.Status = result.Key ? SuccessStatus : ErrorStatus;
                log.ErrorMessage = result.Value != null
                    ? result.Value.Message
                    : result.Key
                        ? null
                        : "API response did not match the expected result.";
            }
            catch (Exception ex)
            {
                log.ErrorMessage = ex.Message;
                log.Status = ErrorStatus;
            }
            finally
            {
                //clean up temp download files
                if (_tempFolderInfo.Exists)
                {
                    try
                    {
                        _tempFolderInfo.Delete(true);
                    }
                    catch (Exception e)
                    {
                        // ignored
                    }
                }
                    
            }

            if(log.Status.Equals(ErrorStatus, StringComparison.OrdinalIgnoreCase))
            {
                failedAPIs.Add(setting.ServiceName);
            }
            
            await _ericssonApiStatusLogRepository.WriteAsync(log);
        }
        
        //send summary email to admin
        if (failedAPIs.Any())
        {
            await SendSummaryEmailAsync(globalSiteSettings, failedAPIs);    
        }
        
        return $"{apiStatusCheckSettings.Count} API status checks successfully completed.";
    }

    private async Task SendSummaryEmailAsync(SiteSettingsPage globalSiteSettings, List<string> failedAPIs)
    {
        var mailList = globalSiteSettings.JobNotificationEmails;
        
        var mailBody = new StringBuilder("<h3>Failed 3rd APIs</h3>")
            .Append($"<p><b>Total {failedAPIs.Count} API(s) got error:</b></p>")
            .Append("<ol>");

        foreach (var api in failedAPIs)
        {
            mailBody.Append($"<li>{api}</li>");
        }
        
        mailBody.Append("</ol>");
        
        var mailRequest = new MailRequest
        {
            Body = mailBody.ToString(),
            Subject = $"Failed 3rd API [{_generalConfiguration.Environment}]",
            SenderName = $"Ericsson {_generalConfiguration.Environment}",
            CcTo = mailList
        };
        
        OnStatusChanged($"Sending mail to {string.Join(",", mailList)} (this step is unstoppable)");

        await _mailService.SendAsync(mailRequest);
    }
    
    private async Task<KeyValuePair<bool, Exception>> VerifyEbusinessEndpointAsync(ApiStatusCheckSetting setting)
    {
        var configuration = BusinessPortalApiHelper.GetApiConfiguration(setting.FeedType);
        return await VerifyApiEndpointsAsync(
            configuration,
            setting.Endpoints,
            async config => await _ebusinessHttpClient.Get<object>(config)
        );
    }
    
    private async Task<KeyValuePair<bool, Exception>> VerifyMarketplaceEndpointAsync(ApiStatusCheckSetting setting)
    {
        var configuration = _marketplaceHelper.GetApiConfiguration(setting.FeedType);
        return await VerifyApiEndpointsAsync(
            configuration,
            setting.Endpoints,
            async config => await _marketplaceHttpClient.Get<object>(config)
        );
    }
    
    private async Task<KeyValuePair<bool, Exception>> VerifyPortfolioEndpointAsync(ApiStatusCheckSetting setting)
    {
        var configuration = _productReaderHelper.GetApiConfiguration(setting.FeedType);
        return await VerifyApiEndpointsAsync(
            configuration,
            setting.Endpoints,
            async config => await _productCatalogHttpClient.Get<object>(config)
        );
    }

    private async Task<KeyValuePair<bool, Exception>> VerifyEridocEndpointAsync(ApiStatusCheckSetting setting)
    {
        var configuration = _eriDocHelper.GetApiConfiguration(setting.FeedType);

        if (setting.Method == ApiStatusCheckRequestMethod.Download)
        {
            var tempFile = new FileInfo($@"{TempFolderLocation}\{PrefixTempFileName}{Guid.NewGuid()}.pdf");
            
            return await VerifyApiEndpointsAsync(
                configuration,
                setting.Endpoints,
                async config => await _eriDocHttpClient.Download(config, tempFile)
            );
        }
            
        return await VerifyApiEndpointsAsync(
            configuration,
            setting.Endpoints,
            async config => await _eriDocHttpClient.Get<object>(config)
        );
    }

    private async Task<KeyValuePair<bool, Exception>> VerifyApiEndpointsAsync<TConfig>(
        TConfig configuration,
        List<ApiStatusCheckEndpoint> endpoints,
        Func<TConfig, Task<object>> apiCall)
    {
        var isSuccess = false;
        Exception error = null;

        foreach (var endpoint in endpoints)
        {
            // Set the request URI for each endpoint
            dynamic config = configuration;
            config.RequestUri = endpoint.Request.Url;

            try
            {
                var result = await apiCall(config);
                isSuccess = CompareApiResponseWithExpected(endpoint, result);
            }
            catch (Exception ex)
            {
                error = ex;
            }

            if (!isSuccess)
                break;
        }

        return new KeyValuePair<bool, Exception>(isSuccess, error);
    }
    
    private bool CompareApiResponseWithExpected(ApiStatusCheckEndpoint endpoint, object apiResponse)
    {
        var isSuccess = true;
        
        switch (endpoint.ExpectedResponse.CheckType)
        {
            case ApiStatusCheckType.Body:
                isSuccess = JsonConvert.SerializeObject(apiResponse).Equals(endpoint.ExpectedResponse.Body);
                break;
            case ApiStatusCheckType.NotEmpty:
                isSuccess = apiResponse is JArray { Count: > 0 };
                break;
            case ApiStatusCheckType.NotNull:
                isSuccess = apiResponse != null;
                break;
        }

        return isSuccess;
    }
}