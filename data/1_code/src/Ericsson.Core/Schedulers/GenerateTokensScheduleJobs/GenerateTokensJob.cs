using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Threading.Tasks;
using EPiServer.DataAbstraction;
using EPiServer.PlugIn;
using Ericsson.Configuration;
using Ericsson.Core.Schedulers.Base;
using Ericsson.Core.WebApi;
using Ericsson.Core.WebApi.Models;
using Microsoft.Extensions.Configuration;

namespace Ericsson.Core.Schedulers.GenerateTokensScheduleJobs;

[ScheduledPlugIn(DisplayName = "Generate api gateway tokens - customized",
    Description = "This job re-generate all tokens used to connect to Api gateway",
    GUID = "ea71ac44-7753-4f46-942f-0a1007e3b8fe", IntervalType = ScheduledIntervalType.Minutes, IntervalLength = 30)]
public class GenerateTokenJob : EricssonBaseScheduleJobAsync
{
    private readonly IConfiguration _configuration;

    public GenerateTokenJob(IConfiguration configuration)
    {
        _configuration = configuration;
        JobLogger = CommonLogger.GetLogger(ScheduledJobId.ToString(), TimeSpan.FromHours(1));
    }

    protected override async Task<string> ExecuteAsync()
    {
        var eBusinessConfiguration = new EbusinessConfiguration(_configuration);
        var eBusinessApiConfiguration = new ApiTokenConfiguration()
        {
            TokenCacheKey = "eBusiness Api",
            ClientSecret = eBusinessConfiguration.ClientSecret,
            ClientId = eBusinessConfiguration.ClientId,
            ApiKey = eBusinessConfiguration.TokenUrl
        };

        var marketplaceConfiguration = new MarketplaceConfiguration(_configuration);
        var marketPlaceApiConfiguration = new ApiTokenConfiguration
        {
            TokenCacheKey = "Marketplace Api",
            ClientId = marketplaceConfiguration.MarketplaceClientId,
            ClientSecret = marketplaceConfiguration.MarketplaceClientSecret,
            Scope = marketplaceConfiguration.MarketplaceScope,
            ApiKey = marketplaceConfiguration.MarketplaceTokenUrl
        };

        var portfolioConfig = new PcatConfiguration(_configuration);
        var portfolioApiConfiguration = new ApiTokenConfiguration
        {
            TokenCacheKey = "Portfolio Api",
            ClientSecret = portfolioConfig.PcatClientSecret,
            ClientId = portfolioConfig.PcatClientId,
            ApiKey = portfolioConfig.PcatApiKey
        };

        string GetApiConfigDetail(ApiConfiguration configuration)
        {
            return $"api: {configuration.ApiKey}";
        }

        var tokenList = new List<ApiTokenConfiguration>()
        {
            eBusinessApiConfiguration,
            // marketPlaceApiConfiguration,
            portfolioApiConfiguration
        };

        var generateTokenService = new JobApiService();

        using var jobMessageScope = new JobMessageScope(OnStatusChanged, "Generate token job");
        var info = $"Start generate token for {tokenList.Count} api";
        JobMessageScope.OnStatusChanged(info);
        SummaryMessage.AppendLine(info);
        var results = new List<JobMessageResult>();
        foreach (var apiConfiguration in tokenList)
        {
            var stopwatch = Stopwatch.StartNew();
            var detailResult = new JobMessageResult()
            {
                Key = apiConfiguration.TokenCacheKey,
            };
            results.Add(detailResult);
            JobMessageScope.OnStatusChanged($"Start generating token for api {apiConfiguration.ApiKey}");
            ThrowIfCancellationRequested();
            try
            {
                var token = await generateTokenService.GenerateToken(apiConfiguration);
                ThrowIfCancellationRequested();
                stopwatch.Stop();
                if (!string.IsNullOrWhiteSpace(token?.TokenValue))
                {
                    detailResult.Message =
                        $" - created at: {token.CreatedTime}, expired at: {token.ExpireDate}, take: {stopwatch}";
                    detailResult.Status = JobResultStatus.Success;
                }
                else
                {
                    detailResult.Status = JobResultStatus.Error;
                }
            }
            catch (Exception e)
            {
                detailResult.Status = JobResultStatus.Error;
                detailResult.Message = e.Message;
            }


            JobMessageScope.OnStatusChanged($"Finish generating token for api {apiConfiguration.ApiKey}");
        }

        var errorMessage = new List<string>();
        foreach (var jobMessageResult in results)
        {
            if (jobMessageResult.Status == JobResultStatus.Error)
            {
                errorMessage.Add(jobMessageResult.ToString());
            }

            SummaryMessage.AppendLine($" - {jobMessageResult.ToString()}");
        }

        var jobMessage = SummaryMessage.ToString();
        await JobLogger.WriteLogAsync(jobMessage);
        var downloadLink = GetDownloadLink();
        ThrowIfErrors(errorMessage, $"See more information here: {downloadLink}");
        return GetSummary();
    }

    private class JobApiService : ApiClient
    {
        protected override string AccessTokenCacheKey { get; }
    }

    private class ApiTokenConfiguration : ApiConfiguration
    {
        public string ApiName { get; set; }
    }
}