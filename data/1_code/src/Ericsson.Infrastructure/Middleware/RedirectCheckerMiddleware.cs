using EPiServer.DataAbstraction;
using EPiServer.Framework.Cache;
using EPiServer.ServiceLocation;
using Ericsson.Core.Services.Interfaces.Caching;
using Ericsson.Core.Services.Interfaces.Logging;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.Extensions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Ericsson.Infrastructure.Middleware;

/// <summary>
/// Force redirect to non-ending-slash and lowercase url for all content page (normally start with {language}/ - "/en", "/ja"....)
/// </summary>
public class RedirectCheckerMiddleware
{
    private readonly RequestDelegate _next;
    private readonly IWebsiteLogger _websiteLogger;
    private readonly IWebsiteCache _websiteCache;
    private const string CacheKey = "enable_lang_segment";

    private IEnumerable<PathString> EnableLanguageSegments
    {
        get
        {
            if (_websiteCache.TryGet<List<PathString>>(CacheKey, out var cacheData))
            {
                return cacheData;
            }
            var listLanguages = ServiceLocator.Current.GetInstance<ILanguageBranchRepository>().ListEnabled()
                .Select(m => new PathString($"/{m.LanguageID}")).ToList();
            _websiteCache.Insert(CacheKey, listLanguages, new CacheEvictionPolicy(new[] { "EP:LanguageBranch" }));
            return listLanguages;
        }
    }

    public RedirectCheckerMiddleware(
        RequestDelegate next,
        IWebsiteLogger websiteLogger,
        ICachingProviderFactory cachingProviderFactory)
    {
        _next = next;
        _websiteLogger = websiteLogger;
        _websiteCache = cachingProviderFactory.Create();
    }

    public Task Invoke(HttpContext httpContext)
    {
        try
        {
            var request = httpContext.Request;
            if (ShouldRedirect(request.Path))
            {
                var lowercasePathString = GetRedirectPath(request.Path);
                
                // to lowercase for current path
                var location = UriHelper.BuildRelative(request.PathBase, lowercasePathString, request.QueryString);

                httpContext.Response.Headers.Location = location;
                httpContext.Response.StatusCode = 301;
                return Task.CompletedTask;
            }
        }
        catch (Exception e)
        {
            _websiteLogger.Error(e, "Force redirect to lower middleware error");
        }

        return _next(httpContext);
    }

    /// <summary>
    /// Get lowercase and non-ending-slash redirect path
    /// </summary>
    /// <param name="oldPath">current path</param>
    /// <returns>lowercase and non-ending-slash</returns>
    private PathString GetRedirectPath(PathString oldPath)
    {
        return new PathString(oldPath.Value?.ToLowerInvariant().TrimEnd('/'));
    }

    /// <summary>
    /// Check if current url should redirect to lowercase or not
    /// </summary>
    /// <param name="path">current url</param>
    /// <returns>true if need to redirect</returns>
    private bool ShouldRedirect(PathString path)
    {
        // path is consider as redirect url if path end with slash or start with language segment (content page) and includes upper case
        return (PathContainSlashTail(path.Value) || PathIncludeUpperCase(path))
               && EnableLanguageSegments.Any(lang => path.StartsWithSegments(lang, StringComparison.OrdinalIgnoreCase));
    }

    private bool PathContainSlashTail(string pathString)
    {
        return !string.IsNullOrWhiteSpace(pathString)
               && !pathString.Equals("/")
               && pathString.EndsWith("/");
    }

    private bool PathIncludeUpperCase(PathString pathString)
    {
        return pathString.Value?.ToLowerInvariant() != pathString.Value;
    }
}