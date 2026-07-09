#nullable enable
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Runtime.CompilerServices;
using System.Security.Claims;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using EnumsNET;
using EPiServer;
using EPiServer.Cms.Shell.UI.Rest;
using EPiServer.Cms.Shell.UI.Rest.Models;
using EPiServer.Core;
using EPiServer.Data.Dynamic;
using EPiServer.DataAccess;
using EPiServer.Framework.Cache;
using EPiServer.ServiceLocation;
using Ericsson.Configuration.Authentication;
using Ericsson.Core.Business.RecentlyChangedContent;
using Ericsson.Core.Exceptions;
using Ericsson.Core.Models.Apis.Contents;
using Ericsson.Core.Services.Interfaces.Logging;
using Ericsson.Core.WebApi.Graph;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using Newtonsoft.Json;

namespace Ericsson.Core.Services.UpdateContentServices;

[ServiceConfiguration(ServiceType = typeof(IUpdateContentService))]
public class UpdateContentService : IUpdateContentService
{
    private readonly HttpClient _httpClient;

    private readonly IConfiguration _configuration;
    private readonly IWebsiteLogger _websiteLogger;
    private readonly IContentRepository _contentRepository;
    private readonly IContentStoreModelCreator _contentStoreModelCreator;
    private readonly IObjectInstanceCache _objectInstanceCache;

    public const string BearerTokenCacheKey = "__bearer__token__cache";

    public UpdateContentService(IHttpClientFactory httpClientFactory, IConfiguration configuration,
        IWebsiteLogger websiteLogger, IContentRepository contentRepository,
        IContentStoreModelCreator contentStoreModelCreator, IObjectInstanceCache objectInstanceCache)
    {
        _configuration = configuration;
        _websiteLogger = websiteLogger;
        _contentRepository = contentRepository;
        _contentStoreModelCreator = contentStoreModelCreator;
        _objectInstanceCache = objectInstanceCache;
        _httpClient = httpClientFactory.CreateClient();
    }

    public async Task<PropertiesUpdateResult> SaveContentPropertiesThoughApiAsync(ContentReference contentReference,
        IDictionary<string, string> properties, SaveAction saveAction = SaveAction.Patch, bool keepModifiedDate = false,
        CancellationToken cancellationToken = default, [CallerMemberName] string functionCaller = "",
        [CallerFilePath] string fileCaller = "")
    {
        var contentInfo =
            $" {functionCaller} - {fileCaller} - {contentReference} - {JsonConvert.SerializeObject(properties)} - {saveAction.AsString()} - {keepModifiedDate}";
        try
        {
            _websiteLogger.Error(
                $"Update content through api {contentInfo}");
            if (ContentReference.IsNullOrEmpty(contentReference))
            {
                throw new ArgumentNullException(nameof(contentReference));
            }

            if (!properties.Any())
            {
                throw new InvalidDataException($"at least 1 properties in {nameof(properties)}");
            }

            if (!_contentRepository.TryGet<IContent>(contentReference, out var content))
            {
                throw new NotFoundException($"Not found content {contentReference}");
            }
            

            var editHost = _configuration.GetSection("EditHost")?.Value;
            if (string.IsNullOrWhiteSpace(editHost))
            {
                throw new ArgumentNullException(editHost, "Edit host cannot be null");
            }
            LogCurrentInstanceContentAsync(content, functionCaller, fileCaller);

            var lastChanged = (content as IChangeTrackable)?.ChangedBy;
            var token = GetOrGenerateBearerToken(lastChanged);

            _httpClient.DefaultRequestHeaders.Clear();
            _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
            _httpClient.DefaultRequestHeaders.UserAgent.ParseAdd(
                Global.EricssonDefaultAgent);
            _httpClient.DefaultRequestHeaders.Add(Global.RequestDevice, ContentDeviceType.System.AsString());
            var body = new PatchContentDetail
            {
                Properties = properties,
                ContentId = contentReference,
                KeepModifiedDate = keepModifiedDate,
                SaveAction = saveAction
            };
            var apiUrl = $"{editHost}{ContentApiConstants.RouteBaseName}";
            var request = new HttpRequestMessage(HttpMethod.Patch, apiUrl);
            request.Content = new StringContent(JsonConvert.SerializeObject(body), Encoding.UTF8, "application/json");

            var response =
                await _httpClient.SendAsync(request, cancellationToken);
            if (response.IsSuccessStatusCode)
            {
                PropertiesUpdateResult? contentData = null;
                var contentDataStr =
                    await response.Content.ReadAsStringAsync(cancellationToken);
                
                if (!string.IsNullOrWhiteSpace(contentDataStr))
                {
                    contentData = JsonConvert.DeserializeObject<PropertiesUpdateResult>(contentDataStr);
                }
                if (contentData == null)
                {
                    throw new Exception($"parsing content get error");
                }

                _websiteLogger.Error(
                    $"Content from api {JsonConvert.SerializeObject(contentData)}, request- {contentInfo}");
                return contentData;
            }

            var errorMessage = await response.Content.ReadAsStringAsync(cancellationToken);
            throw new Exception($"getting content get error {errorMessage}");
        }
        catch (Exception e)
        {
            _websiteLogger.Error(e,
                $"Update content through api error {contentInfo}");
            throw;
        }
    }

    public string GetOrGenerateBearerToken(string? signum)
    {
        if (_objectInstanceCache.TryGet(BearerTokenCacheKey, ReadStrategy.Immediate, out string tokenString))
        {
            return tokenString;
        }

        var jwtOptions = new JwtOptions(_configuration);
        var tokenHandler = new JwtSecurityTokenHandler();
        var key = Encoding.ASCII.GetBytes(jwtOptions.SecretKey);
        var systemName = "system";
        var userName = systemName;
        if (!string.IsNullOrWhiteSpace(signum))
        {
            if (!signum.EndsWith(systemName))
            {
                userName = $"{signum}-{systemName}";
            }
           
        }
        var tokenDescriptor = new SecurityTokenDescriptor
        {
            Audience = jwtOptions.Audience,
            Issuer = jwtOptions.Issuer,
            Subject = new ClaimsIdentity(new Claim[]
            {
                new(ClaimTypes.Name, userName),
                new(ClaimTypes.Role, "Administrators"),
                new(ClaimConstants.Signum, userName),
            }),
            Expires = DateTime.UtcNow.Add(jwtOptions.ExpiredTime), // Token expiration time
            SigningCredentials =
                new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
        };
        var token = tokenHandler.CreateToken(tokenDescriptor);
        tokenString = tokenHandler.WriteToken(token);
        _objectInstanceCache.Insert(BearerTokenCacheKey, tokenString,
            new CacheEvictionPolicy(jwtOptions.ExpiredTime, CacheTimeoutType.Absolute));
        return tokenString;
    }

    public TokenGenerator GetOrGenerateToken()
    {
        var store = typeof(TokenGenerator).GetStore();
        var timeToLive = TimeSpan.FromMinutes(5);
        var existedToken = store.LoadAll<TokenGenerator>().FirstOrDefault();
        if (existedToken == null)
        {
            existedToken = new TokenGenerator
            {
                Token = GenerateRandomToken(300),
                ExpiredTime = DateTime.UtcNow.Add(timeToLive)
            };
            store.Save(existedToken);
        }
        else
        {
            if (existedToken.ExpiredTime < DateTime.UtcNow.AddSeconds(-30))
            {
                existedToken.Token = GenerateRandomToken(300);
                existedToken.ExpiredTime = DateTime.UtcNow.Add(timeToLive);
                store.Save(existedToken);
            }
        }

        return existedToken;
    }

    private string GenerateRandomToken(int length)
    {
        const string validChars = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789";
        var random = new Random();
        var stringBuilder = new StringBuilder();

        for (var i = 0; i < length; i++)
        {
            stringBuilder.Append(validChars[random.Next(validChars.Length)]);
        }

        return stringBuilder.ToString();
    }

    private void LogCurrentInstanceContentAsync(IContent content, string functionCaller, string fileCaller)
    {
        try
        {
            var contentModel =
                _contentStoreModelCreator.CreateContentDataStoreModel<ContentDataStoreModel>(content,
                    new DefaultQueryParameters());
            _websiteLogger.Error(
                $"Content consider as outdated version of current instance-{functionCaller}-{fileCaller} {JsonConvert.SerializeObject(contentModel)}");
            return;
        }
        catch (Exception e)
        {
            _websiteLogger.Error(e, $"LogCurrentInstanceContent got error-{functionCaller}-{fileCaller}");
        }
    }

    public class UpdateInfo
    {
        public UpdateStatus UpdateStatus { get; set; }

        public string? Message { get; set; }
    }

    public enum UpdateStatus
    {
        Success,
        Error,
    }
}