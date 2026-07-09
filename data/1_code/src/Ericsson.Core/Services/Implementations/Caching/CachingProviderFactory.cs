using System.Linq;
using EPiServer.Logging;
using EPiServer.ServiceLocation;
using Ericsson.Core.Services.Interfaces.Caching;
using Microsoft.AspNetCore.Http;

namespace Ericsson.Core.Services.Implementations.Caching;

public class CachingProviderFactory : ICachingProviderFactory
{
    private readonly IHttpContextAccessor _contextAccessor;

    public CachingProviderFactory(IHttpContextAccessor contextAccessor)
    {
        _contextAccessor = contextAccessor;
    }

    /// <summary>
    /// Create cache implementation based on request
    /// </summary>
    /// <returns></returns>
    public IWebsiteCache Create(bool forceCache = false)
    {
        return CreateCacheInternal(_contextAccessor, forceCache);
    }

    public static IWebsiteCache CreateCache(bool forceCache = false)
    {
        var contextAccessor = ServiceLocator.Current.GetInstance<IHttpContextAccessor>();

        return CreateCacheInternal(contextAccessor, forceCache);
    }

    private static IWebsiteCache CreateCacheInternal(IHttpContextAccessor contextAccessor, bool forceCache = false)
    {
        var currentUser = contextAccessor?.HttpContext?.User;

        if (!forceCache && currentUser != null && Global.CmsUsers.Any(role => currentUser.IsInRole(role)))
            return ServiceLocator.Current.GetInstance<NoCache>();

        return ServiceLocator.Current.GetInstance<WebsiteCache>();
    }
}