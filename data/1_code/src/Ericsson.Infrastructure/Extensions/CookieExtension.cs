using EPiServer.Framework.Cache;
using EPiServer.ServiceLocation;
using Ericsson.Configuration.SsoSettings;
using Ericsson.Core.Services.Interfaces;
using Ericsson.Infrastructure.Provider;
using Ericsson.Infrastructure.Services;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Net.Http.Headers;
using System;
using System.IO;
using System.Net;
using System.Security.Claims;
using System.Threading.Tasks;
using SameSiteMode = Microsoft.AspNetCore.Http.SameSiteMode;

namespace Ericsson.Infrastructure.Extensions
{
    public static class CookieExtension
    {
        public const string AccessDeniedCacheKey = "access_denied_cache_key";
        
        /// <summary>
        /// Getting and store static 401.html file in memory
        /// </summary>
        public static string AccessDeniedFileText
        {
            get
            {
                try
                {
                    var cacheInstance = ServiceLocator.Current.GetInstance<IObjectInstanceCache>();
                    if (cacheInstance.TryGet<string>(AccessDeniedCacheKey, ReadStrategy.Immediate, out var cacheData))
                    {
                        return cacheData;
                    }
                    var environment = ServiceLocator.Current.GetInstance<IWebHostEnvironment>();
                    
                    // Save cache data for 401 page
                    cacheData = File.ReadAllText(Path.Combine(environment.WebRootPath, "Static/html/401.html"));
                    cacheInstance.Insert(AccessDeniedCacheKey, cacheData, CacheEvictionPolicy.Empty);
                    return cacheData;
                }
                catch (Exception e)
                {
                    Console.WriteLine(e);
                    return string.Empty;
                }
            }
        }
        
        /// <summary>
        /// cookie use for my ericsson page, to force clear all my ericsson browser data of last-login every time user login to my ericsson
        /// </summary>
        public const string IsLoginInMyEricsson = "is-access-my-ericsson";
        public static AuthenticationBuilder AddEricssonCookie(this AuthenticationBuilder authenticationBuilder)
        {
            authenticationBuilder.Services.AddScoped<ICookieInformationService, CookieInformationService>();
            authenticationBuilder.Services.AddSingleton<ITicketStore, CookieTicketStore>();
            bool IsAjaxRequest(HttpRequest request)
            {
                return string.Equals(request.Query[HeaderNames.XRequestedWith], "XMLHttpRequest", StringComparison.Ordinal) ||
                       string.Equals(request.Headers.XRequestedWith, "XMLHttpRequest", StringComparison.Ordinal);
            }
            return authenticationBuilder.AddCookie(options =>
            {
                options.AccessDeniedPath = "/Static/html/401.html";
                options.Cookie.SameSite = SameSiteMode.None;
                options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
                options.SlidingExpiration = true;

                // in case user don't have permission to access resource,
                // using Static/html/401.html to display access denied page
                options.Events.OnRedirectToAccessDenied = async context =>
                {
                    if (IsAjaxRequest(context.Request))
                    {
                        context.Response.Headers.Location = context.RedirectUri;
                        context.Response.StatusCode = 403;
                    }
                    else
                    {
                        try
                        {
                            context.Response.ContentType = ViewExecutor.DefaultContentType;
                            context.Response.StatusCode = (int)HttpStatusCode.Unauthorized;
                            await context.Response.WriteAsync(AccessDeniedFileText);
                        }
                        catch (Exception e)
                        {
                            Console.WriteLine(e);
                            context.Response.Redirect(context.RedirectUri);
                        }
                    }
                };
                options.Events.OnSigningIn = context =>
                {
                    if (context?.Principal?.Identity is not ClaimsIdentity claimsIdentity)
                    {
                        return Task.CompletedTask;
                    }

                    var ssoSettings = ServiceLocator.Current.GetRequiredService<SsoSettingsSection>();
                    if (ssoSettings.OpenIdConnectCookieExpiration != TimeSpan.Zero)
                    {
                        context.Properties.IsPersistent = true;
                        context.Properties.AllowRefresh = true;
                        context.Properties.ExpiresUtc = DateTimeOffset.UtcNow.Add(ssoSettings.OpenIdConnectCookieExpiration);
                    }

                    // every time user re-login application, set a flag mark current user hasn't accessed My Ericsson page
                    // then after script remove old data this cookie will be mark "true" which mean next time user access my ericsson page
                    // data of old session will not be clear
                    context.Response.Cookies.Append(IsLoginInMyEricsson, "false", new CookieOptions()
                    {
                        Expires = DateTimeOffset.MaxValue
                    });

                    var cookieInformationService = ServiceLocator.Current
                        .GetInstance<ICookieInformationService>();

                    return cookieInformationService.CreateCustomStoreCookieKey(context);
                };

                // we only sent cookie key of user to client due to issue too large cookies won't work with Akamai,
                // need custom session store to resolve, extend or remove cookie time from cookie key
                options.SessionStore = ServiceLocator.Current.GetInstance<ITicketStore>();
            });
        }
    }
}
