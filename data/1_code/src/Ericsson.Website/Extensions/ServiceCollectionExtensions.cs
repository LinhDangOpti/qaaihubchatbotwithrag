using AutoMapper;
using EPiBootstrapArea;
using EPiServer;
using EPiServer.CdnSupport;
using EPiServer.CloudPlatform.Cms.Internal;
using EPiServer.Cms.Shell.UI.Rest.Models.Transforms;
using EPiServer.Cms.TinyMce.Core;
using EPiServer.Core;
using EPiServer.Core.Routing.Pipeline;
using EPiServer.Framework.Web.Resources;
using EPiServer.Shell.Modules;
using EPiServer.Shell.Navigation;
using EPiServer.Web;
using EPiServer.Web.Mvc;
using EPiServer.Web.Mvc.Html;
using Ericsson.Configuration;
using Ericsson.Configuration.CachingRules;
using Ericsson.Configuration.Global;
using Ericsson.Configuration.Kaltura;
using Ericsson.Configuration.ResponsiveImages;
using Ericsson.Configuration.Search;
using Ericsson.Configuration.SsoSettings;
using Ericsson.Core;
using Ericsson.Core.Business;
using Ericsson.Core.Business.Authorization;
using Ericsson.Core.Business.Channels;
using Ericsson.Core.Business.CustomAssetRouters;
using Ericsson.Core.Business.EPiForms;
using Ericsson.Core.Business.Rendering;
using Ericsson.Core.Business.StructuredData;
using Ericsson.Core.ContentProviders.AdminMenu;
using Ericsson.Core.MappingProfiles;
using Ericsson.Core.Models.Entities;
using Ericsson.Core.Schedulers.Cision.Helpers;
using Ericsson.Core.Schedulers.Cision.Interfaces;
using Ericsson.Core.Schedulers.Cision.Variables;
using Ericsson.Core.Schedulers.Marketplace.Helpers;
using Ericsson.Core.Schedulers.Marketplace.Interfaces;
using Ericsson.Core.Schedulers.Marketplace.Variables;
using Ericsson.Core.Schedulers.ProductCatalog.Helper;
using Ericsson.Core.Schedulers.ProductCatalog.Interfaces;
using Ericsson.Core.Schedulers.ProductCatalog.Variables;
using Ericsson.Core.Schedulers.SiteMap.Helpers;
using Ericsson.Core.Services.Implementations;
using Ericsson.Core.Services.Implementations.Caching;
using Ericsson.Core.Services.Implementations.Dds;
using Ericsson.Core.Services.Implementations.Globalization;
using Ericsson.Core.Services.Implementations.MailService;
using Ericsson.Core.Services.Implementations.Report;
using Ericsson.Core.Services.Implementations.Search;
using Ericsson.Core.Services.Interfaces;
using Ericsson.Core.Services.Interfaces.AvaamoBots;
using Ericsson.Core.Services.Interfaces.Caching;
using Ericsson.Core.Services.Interfaces.CdnImageResizers;
using Ericsson.Core.Services.Interfaces.CdnSwitchers;
using Ericsson.Core.Services.Interfaces.Configuration;
using Ericsson.Core.Services.Interfaces.ContentAreaToStringRenderers;
using Ericsson.Core.Services.Interfaces.CustomViewRenderers;
using Ericsson.Core.Services.Interfaces.Dds;
using Ericsson.Core.Services.Interfaces.FacebookFeedServices;
using Ericsson.Core.Services.Interfaces.Globalization;
using Ericsson.Core.Services.Interfaces.IBusinessPortalFeedServices;
using Ericsson.Core.Services.Interfaces.MailService;
using Ericsson.Core.Services.Interfaces.QbankApiServices;
using Ericsson.Core.Services.Interfaces.QRCodeGeneratingServices;
using Ericsson.Core.Services.Interfaces.Remote;
using Ericsson.Core.Services.Interfaces.Report;
using Ericsson.Core.Services.Interfaces.Repository;
using Ericsson.Core.Services.Interfaces.Repository.RecentlyChangedContents;
using Ericsson.Core.Services.Interfaces.Search;
using Ericsson.Core.Services.Interfaces.TwitterFeedServices;
using Ericsson.Core.Services.RecentlyChangedContents;
using Ericsson.Core.WebApi;
using Ericsson.Core.WebApi.ClientTypes;
using Ericsson.Core.WebApi.Graph.Helpers;
using Ericsson.Core.WebApi.Graph.TokenCache;
using Ericsson.Core.WebApi.Helpers;
using Ericsson.Core.WebApi.Interfaces;
using Ericsson.Core.WebApi.Models.Dds;
using Ericsson.FindSearch;
using Ericsson.GstSearch;
using Ericsson.Infrastructure.Configuration;
using Ericsson.Infrastructure.Data;
using Ericsson.Infrastructure.Provider;
using Ericsson.Infrastructure.Remote;
using Ericsson.Infrastructure.Repository;
using Ericsson.Infrastructure.Repository.HostnameMappings;
using Ericsson.Infrastructure.Repository.RecentlyChangedContents;
using Ericsson.Infrastructure.Services;
using Ericsson.Website.CmsEditorPlugins;
using Ericsson.Website.Helpers;
using Ericsson.Website.Plugins.ChangingIndexValue.Helpers;
using Ericsson.Website.Plugins.ExcludePageFromSitemap.Helpers;
using Ericsson.Website.Plugins.FileIndexSettingManager.Services;
using Ericsson.Website.Plugins.IncludeFeedbackToPage.Helpers;
using Ericsson.Website.Plugins.PlpSearchBoosters;
using Ericsson.Website.Plugins.WebExperimentationMassEditPlugins;
using Ericsson.Website.Reports.LinkStatus.Helpers;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Razor;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Identity.Client;
using MimeKit.Cryptography;
using Polly;
using Polly.Registry;
using Qbank.Connector.EpiServerModule;
using System;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using EPiServer.Labs.LanguageManager.Service;
using Ericsson.Website.Initialization;
using Ericsson.Core.Services.UpdateContentServices;
using EPiServer.Cms.Shell.Service;
using EPiServer.Cms.Shell.Service.Internal;
using EPiServer.Forms.Core.Options;
using EPiServer.Forms.Core.Internal;
using EPiServer.LinkAnalyzer;
using EPiServer.ServiceLocation;
using Ericsson.Application;
using Ericsson.Application.ContentRecommendation;
using Ericsson.Application.Contracts;
using Ericsson.Application.Contracts.ContentRecommendation;
using Ericsson.Application.Contracts.DatabaseExecutor;
using Ericsson.Application.Contracts.rApp;
using Ericsson.Application.DatabaseExecutor;
using Ericsson.Application.rApp;
using Ericsson.Core.Helpers;
using Ericsson.Core.Services.Rss;
using Ericsson.Application.Contracts.SessionSpeaker;
using Ericsson.Application.Contracts.User;
using Ericsson.Application.Contracts.YoutubeData;
using Ericsson.Application.SessionSpeaker;
using Ericsson.Application.User;
using Ericsson.Application.YoutubeData;
using Ericsson.Core.Services.Interfaces.MappingServices;
using Ericsson.Core.Services.MappingServices;
using Ericsson.Website.Plugins.BulkTagging.Services;

namespace Ericsson.Website.Extensions
{
    public static class ServiceCollectionExtensions
    {
        private const string InvalidAuthorizationResponse = " Token specified is invalid or has expired.";

        public static void AddEricsson(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddHttpClient(Global.GlobalHttpClientName, client =>
            {
                var generalConfiguration = ServiceLocator.Current.GetInstance<GeneralConfiguration>();
                
                if(generalConfiguration?.HttpClientTimeout > 0)
                    client.Timeout = TimeSpan.FromSeconds(generalConfiguration.HttpClientTimeout);
            });
            
            services.Configure<RazorViewEngineOptions>(options =>
            {
                options.ViewLocationExpanders.Add(new SiteViewEngineLocationExpander());
            });
            services.AddTransient<IUpdateContentService, UpdateContentService>();
            services.AddTransient<PageViewContextFactory, PageViewContextFactory>();
            services.Configure<MvcOptions>(options => { options.Filters.Add<PageContextActionFilter>(); });

            services.AddDisplayResolutions();
            services.AddDetection();
            services.AddRequiredServices();
            services.AddConfigurations();
            services.AddDataAccess();
            services.AddDds();
            services.AddSearches();
            services.AddCaching();
            services.AddPolly(configuration);
            services.AddApi();
            services.AddAutoMapper();
            services.AddGraph(configuration);
            services.AddRedis(configuration);
            services.AddChatbot();
            services.AddPcat();
            services.AddMarketplace();
            services.AddCision();
            services.AddSitemap();
            services.AddPlugins();
            services.AddReports();
            services.AddEpiCustom();
            services.AddSession();
            services.AddAssetRouters();
            services.Configure<CdnSupportOptions>(o => o.MaxAge = TimeSpan.FromSeconds(1));
            services.AddCdnSupport();
            services.AddQbankAddonHandler();
            services.AddTinyMceConfiguration();
            services.AddApplicationInsightsScript();
            services.AddGroupingHeader();
            services.AddQRCode();
            services.AddContentRecommendation();

            services.AddQbankCustomization();
            services.AddLimitedReportsMenu();

            services.AddPlpSearchBoosters();
            services.AddWebExperimentationMassEditPlugin();
            
            services.AddEpiFormCustomization();

            CryptographyContext.Register(typeof(MyGnuPGContext));
            //We need increase ExternalLinkErrorThreshold for avoid job stop, for default is 100
            //Add skip domain in siteSettingPage for skip domain in Link validation job
            services.Configure<LinkValidatorOptions>(options =>
            {
                options.ExternalLinkErrorThreshold = Global.LinkValidatorConstants.ExternalLinkErrorThreshold;
                options.UserAgent = Global.EricssonDefaultAgent;
                
                var settingRepos = ServiceLocator.Current.GetInstance<ISettingRepository>();
                var skipDomain = settingRepos.GetGlobalSiteSettings()?.SkipDomain?.ToList();
                if (skipDomain != null && skipDomain.Any())
                {
                    foreach (var domain in skipDomain)
                    {
                        options.ExcludePatterns.Add(domain);
                    }
                }
            });

            services.AddSingleton<ISessionSpeakerService, SessionSpeakerService>();
            services.AddSingleton<IMwcDtoMappingService, MwcDtoMappingService>();
        }

        private static void AddDisplayResolutions(this IServiceCollection services)
        {
            services.AddSingleton<StandardResolution>();
            services.AddSingleton<IpadHorizontalResolution>();
            services.AddSingleton<IphoneVerticalResolution>();
            services.AddSingleton<AndroidVerticalResolution>();
        }

        public static void AddRequiredServices(this IServiceCollection services)
        {
            services.AddScoped<ContentLocator, ContentLocator>();
            services.AddScoped<IBusinessPortalFeedService, BusinessPortalFeedService>();
            services.AddScoped<IContentAreaToStringRenderer, ContentAreaToStringRenderer>();
            services.AddScoped<IFacebookFeedService, FacebookFeedService>();
            services.AddScoped<ITwitterFeedService, TwitterFeedService>();
            services.AddScoped<ICustomViewRenderer, CustomViewRenderer>();
            services.AddTransient<ViewFinder>();
            services.AddTransient(sp => sp.GetRequiredService<IHtmlHelper>() as HtmlHelper);
            services.AddScoped<IGlobalizationService, GlobalizationService>();
            services.AddTransient<IMailService, MailService>();
            services.AddScoped<ICdnSwitcher, CdnSwitcher>();
            services.AddScoped<IHostnameMappingReadService, HostnameMappingReadService>();
            services.AddScoped<IHostnameMappingReadRepository, HostnameMappingReadRepository>();
            services.AddScoped<IHostnameMappingCacheService, HostnameMappingMemoryCacheService>();
            services.AddScoped<IHostnameMappingWriteService, HostnameMappingWriteService>();
            services.AddScoped<IHostnameMappingWriteRepository, HostnameMappingWriteRepository>();

            services.AddScoped<IRecentlyChangedContentReadRepository, RecentlyChangedContentReadRepository>();
            services.AddScoped<IRecentlyChangedContentWriteRepository, RecentlyChangedContentWriteRepository>();
            services.AddScoped<IRecentlyChangedContentService, RecentlyChangedContentService>();

            services.AddScoped<ICdnImageResizer, CfImageResizer>();
            services.AddScoped<ICfCacheService, CfCacheService>();
            services.AddScoped<CmsEditorPluginAuthorizeService>();
            services.AddControllers(configure =>
            {
                configure.Filters.Add(new ReportAuthorizationActionFilter());
            });
            services.AddScoped<IMarketTagPageRepository, MarketTagPageRepository>();
            services.AddScoped<IStructuredDataManager, StructuredDataManager>();
            services.AddScoped<IEricssonLogRepository, EricssonLogRepository>();
            services.AddScoped<IDatabaseExecutorService, DatabaseExecutorService>();
            services.AddScoped<IScheduledJobService, ScheduledJobService>();
            services.AddScoped<IEricssonApiStatusLogRepository, EricssonApiStatusLogRepository>();
            
            // Register RSS services
            services.AddSingleton<INewsRssService, NewsRssService>();
            services.AddSingleton<IBlogRssService, BlogRssService>();
            services.AddSingleton<IGenericRssService, GenericRssService>();
            
            // rApp
            services.AddScoped<IRAppRepository, RAppRepository>();
            services.AddScoped<IRAppService, RAppService>();
            services.AddScoped<IUserService, UserService>();
            
            //Youtube metadata service
            services.AddSingleton<IYoutubeDataService, YoutubeDataService>();

            services.AddScoped<IBulkTaggingParserService, BulkTaggingParserService>();
        }

        public static void AddConfigurations(this IServiceCollection services)
        {
            services.AddScoped<ISettingRepository, SettingRepository>();
            services.AddSingleton<PcatConfiguration, PcatConfiguration>();
            services.AddSingleton<MarketplaceConfiguration, MarketplaceConfiguration>();
            services.AddSingleton<ChatbotConfiguration, ChatbotConfiguration>();
            services.AddSingleton<CisionConfiguration, CisionConfiguration>();
            services.AddSingleton<EbusinessConfiguration, EbusinessConfiguration>();
            services.AddSingleton<EridocConfiguration, EridocConfiguration>();
            services.AddSingleton<GeneralConfiguration, GeneralConfiguration>();
            services.AddSingleton<GraphConfiguration, GraphConfiguration>();
            services.AddSingleton<UtmConfiguration, UtmConfiguration>();
            services.AddSingleton<SsoSettingsSection, SsoSettingsSection>();
            services.AddSingleton<GstSection, GstSection>();
            services.AddSingleton<ResponsiveImageSection, ResponsiveImageSection>();
            services.AddSingleton<KalturaSection, KalturaSection>();
            services.AddSingleton<GlobalSection, GlobalSection>();
            services.AddSingleton<CachingRuleSection, CachingRuleSection>();
            services.AddSingleton<AssetsConfiguration, AssetsConfiguration>();
            services.AddSingleton<CloudflareConfiguration>();
            services.AddSingleton<CmsEditorPluginConfiguration>();
            services.AddSingleton<YoutubeApiSection>();
        }

        public static void AddCaching(this IServiceCollection services)
        {
            services.AddScoped<ICachingProviderFactory, CachingProviderFactory>();
            services.AddScoped<ICdnCacheHelpers, CdnCacheHelpers>();
            services.AddScoped<ICacheToBePurgedService, CacheToBePurgedService>();
            services.AddScoped<ICacheToBePurgedRepository, CacheToBePurgedRepository>();
        }

        public static void AddDataAccess(this IServiceCollection services)
        {
            services.AddDbContext<EriDbContext>(
                options => options.UseSqlServer($"name=ConnectionStrings:{Global.ConnectionStringName.CustomTableDb}"));
            services.AddDbContext<MembershipContext>(options =>
                options.UseSqlServer($"name=ConnectionStrings:{Global.ConnectionStringName.CustomTableDb}"));
        }

        public static void AddPcat(this IServiceCollection services)
        {
            services.AddSingleton<IProductImportHelper, ProductImportHelper>();
            services.AddSingleton<IProductPageCreatorHelper, ProductPageCreatorHelper>();
            services.AddSingleton<IProductReaderHelper, ProductReaderHelper>();
            services.AddSingleton<IProductSearchHelper, ProductSearchHelper>();
            services.AddSingleton<IProductVariables, ProductVariables>();
            services.AddSingleton<IEriDocHelper, EriDocHelper>();
            services.AddScoped<IEridocDownloadHistoryRepository, EridocDownloadHistoryRepository>();
            services.AddScoped<IEridocDownloadHistoryService, EridocDownloadHistoryService>();
        }

        public static void AddMarketplace(this IServiceCollection services)
        {
            services.AddTransient<IMarketplaceHelper, MarketplaceHelper>();
            services.AddTransient<IMarketplaceSearchHelper, MarketplaceSearchHelper>();
            services.AddTransient<IMarketplaceProductImportHelper, MarketplaceProductImportHelper>();
            services.AddTransient<IMarketplaceProductDeleteHelper, MarketplaceProductDeleteHelper>();
            services.AddTransient<IMarketplaceCompanyImportHelper, MarketplaceCompanyImportHelper>();
            services.AddTransient<IMarketplaceCompanyDeleteHelper, MarketplaceCompanyDeleteHelper>();
            services.AddTransient<IMarketplaceProductVariables, MarketplaceProductVariables>();
            services.AddTransient<ICompanyVariables, CompanyVariables>();
            services.AddScoped<IMarketplaceRepository, MarketplaceRepository>();
            services.AddTransient<IMarketplaceService, MarketplaceService>();
            services.AddScoped<IMarketplaceBadgeService, MarketplaceBadgeService>();
        }

        public static void AddCision(this IServiceCollection services)
        {
            services.AddSingleton<IPressReleaseSearchHelper, PressReleaseSearchHelper>();
            services.AddSingleton<ICisionFeedReaderHelper, CisionFeedReaderHelper>();
            services.AddSingleton<ICisionImportHelper, CisionImportHelper>();
            services.AddSingleton<ICisionPageCreatorHelper, CisionPageCreatorHelper>();
            services.AddSingleton<ICisionVariable, CisionVariable>();
        }

        public static void AddPlugins(this IServiceCollection services)
        {
            services.AddScoped<INewlyPublishedBlockRepository, NewlyPublishedBlockRepository>();
            services.AddTransient<IQRCodeGeneratingService, QRCodeGeneratingService>();
            services.AddTransient<IFileIndexSettingService, FileIndexSettingService>();
            services.AddSingleton<IUploadedKalturaFileService, UploadedKalturaFileService>();
            services.AddScoped<IChangePageIndexHelpers, ChangePageIndexHelpers>();
            services.AddSingleton<IExcludePageFromSitemapHelper, ExcludePageFromSitemapHelper>();
            services.AddScoped<IIncludeFeedbackToPageHelper, IncludeFeedbackToPageHelper>();
        }

        public static void AddReports(this IServiceCollection services)
        {
            services.AddSingleton<IReportFilterService, ReportFilterService>();
            services.AddSingleton<IReportQueryService, ReportQueryService>();
            services.AddSingleton<IQbankAssetService, QbankAssetService>();
            services.AddScoped<CustomContentSoftLinkDb, CustomContentSoftLinkDb>();
        }

        public static void AddSearches(this IServiceCollection services)
        {
            services.AddScoped<IFindHelper, FindHelper>();
            services.AddSingleton<IWebsiteSearchProvider, EpiFindSearchProvider>();
            services.AddSingleton<IGstSearchProvider, GstSearchProvider>();
            services.AddSingleton<IRequestSender, HttpRequestSender>();
        }

        public static void AddDds(this IServiceCollection services)
        {
            // Register concrete type for DDS data access service
            services.AddTransient(typeof(IBaseDdsService<>), typeof(BaseDdsService<>));
            services.AddTransient(typeof(IBaseDdsService<ApiAccessToken>), typeof(BaseDdsService<ApiAccessToken>));
        }

        public static void AddApi(this IServiceCollection services)
        {
            services.AddSingleton<IApiHelper, ApiHelper>();
            services.AddSingleton<IApiClient<Pcat>, PcatApiClient>();
            services.AddSingleton<IApiClient<Csr>, CsrApiClient>();
            services.AddSingleton<IApiClient<EriDoc>, EriDocApiClient>();
            services.AddSingleton<IApiClient<Ebiz>, PortalApiClient>();
            services.AddSingleton<IApiClient<Marketplace>, MarketplaceApiClient>();
            services.AddSingleton<IApiClient<CookieManager>, CookieManagerApiClient>();
            services.AddSingleton<IApiClient<Gst>, GstApiClient>();
            services.AddSingleton<IKalturaClient, KalturaClient>();

            services.AddTransient(typeof(IHttpClientHelper<>), typeof(HttpClientHelper<>));
            services.AddTransient(typeof(IHttpClientHelper<EriDoc>), typeof(BasicHttpClientHelper));
        }

        //Custom asset url segments
        public static void AddAssetRouters(this IServiceCollection services)
        {
            services.AddSingleton<IContentRouteRegister, CustomGlobalAssetRouter>();
            services.AddSingleton<IContentRouteRegister, CustomSiteAssetRouter>();
            services.AddSingleton<IContentRouteRegister, CustomContentAssetRouter>();
        }

        public static void AddPolly(this IServiceCollection services, IConfiguration configuration)
        {
            var generalConfig = new GeneralConfiguration(configuration);
            var tokenTimeout = TimeSpan.FromSeconds(generalConfig.HttpClientTimeout > 0
                ? generalConfig.HttpClientTimeout
                : Global.Timeout.TwoMinutes);
            // Configure Polly retry policy
            var registry = new PolicyRegistry
            {
                // Default Polly retry policy for API Gateway (when access token expired, the call will be retried once with new access token).
                {
                    Global.PollyStrategies.ApiGatewayResilienceStrategy, 
                    Policy
                        .Handle<HttpRequestException>()
                        .OrResult<HttpResponseMessage>(t => t.StatusCode == HttpStatusCode.Unauthorized)
                        .RetryAsync(async (responseMessage, retryCount, context) =>
                        {
                            var error = await responseMessage.Result.Content.ReadAsStringAsync();
                            error += $" {responseMessage.Exception?.Message}";
                            InjectServicesHelper.WebLogger.Error(
                                $"Run api get un-authorize response {error}, need to generate new token and retry {retryCount} again");
                            // If cannot get API Client & API configuration from context, do nothing.
                            if (!context.TryGetApiClient(out var apiClient))
                                return;
                            
                            if (!context.TryGetApiConfiguration(out var apiConfiguration))
                                return;

                            await apiClient
                                .GenerateTokenNoError(apiConfiguration);
                            
                        })
                },
                {
                    Global.PollyStrategies.ApiGatewayTokenStrategy, 
                    Policy
                        .TimeoutAsync(tokenTimeout, (context, timespan, task, exception) =>
                        {
                            if (!context.TryGetApiClient(out var apiClient))
                                return Task.FromResult(0);
                            if (context.TryGetLogger(out var logger))
                            {
                                logger.Error(
                                    $"[Provider: {apiClient.GetType().Name}: Request token execution timed out after {timespan.TotalSeconds} seconds.");
                            }
                
                            return Task.FromResult(0);
                        })
                }
            };

            services.AddSingleton<IReadOnlyPolicyRegistry<string>>(registry);
        }

        public static void AddSitemap(this IServiceCollection services)
        {
            // don't change it scope, it should recreate every request
            services.AddTransient<ISitemapXmlGenerator, SitemapXmlGenerator>();
        }

        public static void AddAutoMapper(this IServiceCollection services)
        {
            var config = new MapperConfiguration(cfg =>
            {
                // Add all profiles in current assembly
                cfg.AddMaps(
                    typeof(ServiceCollectionExtensions).Assembly,
                    typeof(BusinessPortalFeedProfile).Assembly,
                    typeof(CdnSwitcherMappingProfile).Assembly
                );
            });

            services.AddSingleton(config);
            services.AddTransient<IMapper>(ctx => new Mapper(ctx.GetRequiredService<MapperConfiguration>()));
        }

        public static void AddGraph(this IServiceCollection services, IConfiguration configuration)
        {
            // Azure Graph API authorization provider
            services.AddScoped<IGraphAuthProvider, GraphAuthProvider>();
            ServiceCollectionServiceExtensions.AddScoped(services, ctx =>
                {
                    var httpContextAccessor = ctx.GetRequiredService<IHttpContextAccessor>();
                    if (httpContextAccessor.HttpContext == null)
                    {
                        return null;
                    }

                    var graphConfig = ctx.GetRequiredService<GraphConfiguration>();
                    var ssoConfig = ctx.GetRequiredService<SsoSettingsSection>();
                    var uri = new UriBuilder(httpContextAccessor.HttpContext.Request.Scheme,
                        httpContextAccessor.HttpContext.Request.Host.Host)
                    { Path = ssoConfig.CallbackPath };

                    // More info about MSAL Client Applications: https://github.com/AzureAD/microsoft-authentication-library-for-dotnet/wiki/Client-Applications
                    return ConfidentialClientApplicationBuilder
                        .Create(graphConfig.ClientId)
                        .WithClientSecret(graphConfig.ClientSecret)
                        .WithAuthority(AzureCloudInstance.AzurePublic, AadAuthorityAudience.AzureAdMyOrg)
                        .WithTenantId(graphConfig.TenantId)
                        .WithRedirectUri(uri.ToString())
                        .Build();
                });

            services.AddScoped<IGraphSdkHelper, GraphSdkHelper>();
            services.AddScoped<IMsalTokenCacheProvider, MsalDistributedTokenCacheAdapter>();
            // SQL caching for Graph API token
            services.AddDistributedSqlServerCache(options =>
            {
                options.ConnectionString = configuration.GetConnectionString(Global.ConnectionStringName.TokenCacheDb);
                options.SchemaName = Schemas.Eri;
                options.TableName = nameof(Core.Models.Entities.TokenCache);
            });
            services.AddSingleton(ctx => new DistributedCacheEntryOptions { SlidingExpiration = TimeSpan.FromDays(14) });
        }

        public static void AddRedis(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddSingleton<IRedisCacheHelpers, RedisCacheHelpers>();
            var redisConnectionString = configuration.GetConnectionString(Global.ConnectionStringName.RedisDb);
            services.AddSingleton<IRedisConnectionFactory>(provider => new RedisConnectionFactory(redisConnectionString));
            services.AddSingleton<ICustomerRepository, CustomerRepository>();
        }

        public static void AddChatbot(this IServiceCollection services)
        {
            ServiceCollectionServiceExtensions.AddScoped<IAvaamoBotTokenService>(services, ctx =>
            {
                var chatbotConfig = ctx.GetService<ChatbotConfiguration>();
                return new AvaamoBotTokenService(chatbotConfig.UserInfoJwtSecretKey);
            });
        }

        public static void AddEpiCustom(this IServiceCollection services)
        {
            // Register custom implementations that should be used in favour of the default implementations
            services.AddTransient<IContentRenderer, ErrorHandlingContentRenderer>();
            services.AddTransient<ContentAreaRenderer, BootstrapAwareContentAreaRenderer>();
            services.Intercept<IContentAreaLoader>((locator, defaultContentAreaLoader) => new EricssonContentAreaLoader(
                locator.GetRequiredService<IContentLoader>(),
                locator.GetRequiredService<IContextModeResolver>(),
                locator.GetRequiredService<DisplayOptions>(),
                locator.GetRequiredService<IContentLanguageAccessor>(),
                locator.GetRequiredService<IContentLanguageSettingsHandler>()));

            // Register a custom properties transform so that all page types of Public content page has the "Update modified date" checked by default.
            services.AddSingleton<IModelTransform, SitePagePropertiesTransform>();
            // Register custom content service so that we can override createDraft method to add our custom logic
            // for update_modified_date checkbox
            services.AddTransient<IContentService, CustomContentService>();
            services.AddTransient<ContentService, CustomContentService>();

            // Register a custom IChildContentLoader to custom data when duplicating content language version
            services.AddTransient<IChildrenContentLoader, EricssonChildrenContentLoader>();
        }

        public static void AddSession(this IServiceCollection services)
        {
            services.AddSession(options =>
            {
                options.IdleTimeout = TimeSpan.FromMinutes(20);
                options.Cookie.HttpOnly = true;
                options.Cookie.IsEssential = true;
            });
        }

        public static void AddTinyMceConfiguration(this IServiceCollection services)
        {
            services.Configure<TinyMceConfiguration>(config =>
                // Config TinyMCE Default Editor
                config.Default()
                    .AddEpiserverSupport()
                    .AddPlugin("media wordcount anchor code table searchreplace fullscreen")
                    // Remove QBank button on default editor
                    .RemovePlugin("qbankmodule")
                    .Toolbar("epi-link anchor | epi-personalized-content | cut copy pastetext | removeformat | fullscreen code",
                    "bold superscript subscript | numlist bullist styles undo redo | searchreplace",
                    "table tableprops tabledelete | tablerowprops tablecellprops | tableinsertrowbefore tableinsertrowafter tabledeleterow | tableinsertcolbefore tableinsertcolafter tabledeletecol | tablesplitcells tablemergecells") // Note qbankmodule here in toolbar so that the QBankModule will detect it and stop adding Qbank button to toolbar.
                    .AddSetting("image_caption", true)
                    .AddSetting("image_advtab", true)
                    .AddSetting("visual_table_class", "eds-table")
                    .AddSetting("table_default_attributes", new { border = 0 })
                    .AddSetting("extended_valid_elements", "script[*]")
                    .StyleFormats(new { title = "Normal", format = "p" },
                        new { title = "Heading 2", format = "h2" },
                        new { title = "Heading 3", format = "h3" },
                        new { title = "Heading 4", format = "h4" },
                        new { title = "Heading 5", format = "h5" },
                        new { title = "EDS Table", classes = "eds-table", selector = "table" })
            );
        }
        /// <summary>
        /// Add grouping header / footer to group properties in Edit UI
        /// </summary>
        /// <param name="services"></param>
        /// <returns></returns>
        public static IServiceCollection AddGroupingHeader(this IServiceCollection services)
        {
            services.Configure<ProtectedModuleOptions>(
                pm =>
                {
                    if (!pm.Items.Any(i =>
                        i.Name.Equals("Ericsson.GroupingProperty", StringComparison.OrdinalIgnoreCase)))
                    {
                        pm.Items.Add(new ModuleDetails()
                        {
                            Name = "Ericsson.GroupingProperty",
                            Assemblies = { "Ericsson.Core" }
                        });
                    }
                });

            return services;
        }

        /// <summary>
        /// Add QRCode in Edit UI
        /// </summary>
        /// <param name="services"></param>
        /// <returns></returns>
        public static IServiceCollection AddQRCode(this IServiceCollection services)
        {
            services.Configure<ProtectedModuleOptions>(
                pm =>
                {
                    if (!pm.Items.Any(i =>
                            i.Name.Equals("QRCodeGenerator", StringComparison.OrdinalIgnoreCase)))
                    {
                        pm.Items.Add(new ModuleDetails()
                        {
                            Name = "QRCodeGenerator",
                            Assemblies = { "Ericsson.Core" }
                        });
                    }
                });

            return services;
        }

        /// <summary>
        /// Modify the default application insights javascript added by EPiServer.CloudPlatform.Cms package because it conflicts with RequireJS
        /// </summary>
        /// <param name="services"></param>
        /// <param name="configuration"></param>
        public static void AddApplicationInsightsScript(this IServiceCollection services)
        {
            // Remove default app insights client resource provided by EPiServer.CloudPlatform.Cms package
            services.RemoveRegisteredService<IClientResourceProvider, AppInsightsClientResource>();
            services.RemoveRegisteredService<IClientResourceRegistrator, AppInsightsClientResource>();

            // Add our own custom app insights client script.
            services.TryAddSingleton<CustomAppInsightsClientResource>();
            services.TryAddEnumerable(Microsoft.Extensions.DependencyInjection.ServiceDescriptor.Singleton<IClientResourceProvider, CustomAppInsightsClientResource>(sp => sp.GetRequiredService<CustomAppInsightsClientResource>()));
            services.TryAddEnumerable(Microsoft.Extensions.DependencyInjection.ServiceDescriptor.Singleton<IClientResourceRegistrator, CustomAppInsightsClientResource>(sp => sp.GetRequiredService<CustomAppInsightsClientResource>()));
        }

        public static void RemoveRegisteredService<TServiceType, TImplementationType>(this IServiceCollection services)
        {
            var serviceDescriptor = services.FirstOrDefault(descriptor => descriptor.ServiceType == typeof(TServiceType)
                && descriptor.ImplementationFactory?.Method?.ReturnType == typeof(TImplementationType));
            if (serviceDescriptor != null)
                services.Remove(serviceDescriptor);
        }

        private static void AddQbankCustomization(this IServiceCollection services)
        {
            services.AddScoped<IFacebookFeedService, FacebookFeedService>();
            services.AddScoped<IFacebookFeedService, FacebookFeedService>();
            services.AddScoped<IQbankApiService, QbankApiService>();
            services.AddSingleton<QbankApiServiceConfiguration>();
        }
        private static void AddLimitedReportsMenu(this IServiceCollection services)
        {
            services.AddSingleton<MenuAssembler, CustomMenuAssembler>();
        }

        private static void AddEpiFormCustomization(this IServiceCollection services)
        {
            //Add additional file types to default epiform blacklist
            services.Configure<FormsConfigOptions>(opt =>
            {
                var settingRepos = ServiceLocator.Current.GetInstance<ISettingRepository>();
                var defaultBlacklist = opt.DefaultUploadExtensionBlackList;
                var additionalFileTypes = settingRepos.GetGlobalSiteSettings()?.RestrictedUploadFileTypes;

                if (!string.IsNullOrEmpty(additionalFileTypes))
                {
                    defaultBlacklist += "," + additionalFileTypes
                        .Trim()
                        .Replace(".", "")
                        .Replace(" ", "");

                    var sortedList = defaultBlacklist
                        .Split(',')
                        .OrderBy(x => x)
                        .Distinct()
                        .ToList();
                    
                    opt.DefaultUploadExtensionBlackList = string.Join(",", sortedList);
                }
            });
            
            //Add custom PlaceholderService
            services.AddSingleton<PlaceHolderService, CustomPlaceHolderService>();
        }

        private static void AddContentRecommendation(this IServiceCollection services)
        {
            services.AddScoped<IContentRecommendationService, ContentRecommendationService>();
        }
    }
}
