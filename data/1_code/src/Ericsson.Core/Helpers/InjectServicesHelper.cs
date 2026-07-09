using System;
using System.Threading;
using Advanced.CMS.ExternalReviews;
using EPiServer;
using EPiServer.Core;
using EPiServer.DataAbstraction;
using EPiServer.ServiceLocation;
using Ericsson.Core.Services.Interfaces.Logging;
using Microsoft.AspNetCore.Http;

namespace Ericsson.Core.Helpers;

public static class InjectServicesHelper
{
    public static IServiceProvider ServiceProvider => ServiceLocator.Current;

    public static T GetService<T>()
    {
        return ServiceProvider.GetInstance<T>();
    }

    public static Lazy<T> CreateLazyService<T>()
    {
        return new Lazy<T>(GetService<T>());
    }

    private static readonly Lazy<IHttpContextAccessor> HttpContextAccessorService =
        CreateLazyService<IHttpContextAccessor>();

    public static IHttpContextAccessor HttpContextAccessor => HttpContextAccessorService.Value;

    private static readonly Lazy<ExternalReviewState> ExternalReviewStateService =
        CreateLazyService<ExternalReviewState>();

    public static ExternalReviewState ExternalReviewState => ExternalReviewStateService.Value;

    private static readonly Lazy<IContentRepository> ContentRepositoryService = CreateLazyService<IContentRepository>();

    public static IContentRepository ContentRepository => ContentRepositoryService.Value;
    
    private static readonly Lazy<IContentTypeRepository> ContentTypeRepositoryService = CreateLazyService<IContentTypeRepository>();

    public static IContentTypeRepository ContentTypeRepository => ContentTypeRepositoryService.Value;
    
    private static readonly Lazy<IContentModelUsage> ContentUsageRepositoryService = CreateLazyService<IContentModelUsage>();

    public static IContentModelUsage ContentUsageRepository => ContentUsageRepositoryService.Value;

    private static readonly Lazy<IWebsiteLogger> WebLoggerService = CreateLazyService<IWebsiteLogger>();

    public static IWebsiteLogger WebLogger => WebLoggerService.Value;

    public static readonly SemaphoreSlim MetadataPluginSemaphore = new(1, 1);
    
    public static readonly SemaphoreSlim RecentlyChangedPluginSemaphore = new(1, 1);
    
    public static readonly SemaphoreSlim EpiFindFetchingSemaphore = new(3,3);
}