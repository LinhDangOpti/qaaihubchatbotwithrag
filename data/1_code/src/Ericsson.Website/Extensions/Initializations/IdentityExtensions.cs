using Advanced.CMS.AdvancedReviews;
using EPiServer.Cms.UI.AspNetIdentity;
using EPiServer.ServiceLocation;
using EPiServer.Shell.Modules;
using Ericsson.Configuration.SsoSettings;
using Ericsson.Core;
using Ericsson.Core.Business;
using Ericsson.Core.Business.Authorization.ExternalReviewAuthorization;
using Ericsson.Core.Business.Extensions;
using Ericsson.Core.Helpers;
using Ericsson.Core.Services.Interfaces;
using Ericsson.Core.Services.Interfaces.IBusinessPortalFeedServices;
using Ericsson.Core.Services.Interfaces.Logging;
using Ericsson.Core.WebApi.Graph.Helpers;
using Ericsson.Infrastructure.Extensions;
using Ericsson.Infrastructure.Services;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.OpenIdConnect;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Identity.Web;
using Microsoft.IdentityModel.Protocols.OpenIdConnect;
using Microsoft.IdentityModel.Tokens;
using Microsoft.Net.Http.Headers;
using System;
using System.Linq;
using System.Net;
using System.Security;
using System.Security.Claims;
using System.Text;
using Ericsson.Configuration.Authentication;
using Microsoft.AspNetCore.Authentication.JwtBearer;

namespace Ericsson.Website.Extensions.Initializations
{
    public static class IdentityExtensions
    {
        /// <summary>
        /// config application identity, both sso (using azure ad) and local cms login (using microsoft identity)
        /// </summary>
        /// <param name="services"></param>
        /// <param name="configuration"></param>
        /// <returns></returns>
        public static IServiceCollection ConfigApplicationIdentity(this IServiceCollection services,
            IConfiguration configuration)
        {
            services.AddScoped<IAuthenticationService, AuthenticationService>();
            services.ConfigExternalReviewAuthorize();
            services
                .ConfigCmsIdentity()
                .AddSso(configuration)
                .AddJwt(configuration);

            return services;
        }

        public static IServiceCollection ConfigCmsIdentity(this IServiceCollection services)
        {
            services.AddCmsAspNetIdentity<ApplicationUser>();
            services.Configure<IdentityOptions>(options => { options.User.RequireUniqueEmail = false; });
            // re-config default local signin, when login by local user, forward all login data to sso signin schema so local login data will be treated as login by sso
            services.Configure<CookieAuthenticationOptions>(IdentityConstants.ApplicationScheme,
                options => { options.ForwardSignIn = CookieAuthenticationDefaults.AuthenticationScheme; });
            // need to intercept identity service to add custom claims for users
            services.AddTransient<CustomApplicationSignInManager>()
                .AddServiceAccessor<CustomApplicationSignInManager>();
            services.Intercept<ServiceAccessor<ApplicationSignInManager<ApplicationUser>>>((provider, _) =>
                provider.GetService<ServiceAccessor<CustomApplicationSignInManager>>());

            return services;
        }

        public static IServiceCollection AddSso(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddAuthentication(options =>
                {
                    // Configure default authentication scheme
                    options.DefaultAuthenticateScheme = CookieAuthenticationDefaults.AuthenticationScheme;
                    options.DefaultChallengeScheme = OpenIdConnectDefaults.AuthenticationScheme;
                })
                .AddEricssonCookie()
                .AddOpenIdConnect(options =>
                {
                    var ssoSettings = new SsoSettingsSection(configuration);
                    options.ResponseType = OpenIdConnectResponseType.CodeIdToken;
                    options.SignInScheme = CookieAuthenticationDefaults.AuthenticationScheme;
                    options.ClientId = ssoSettings.ClientId;
                    options.ClientSecret = ssoSettings.ClientSecret;
                    options.Authority = string.Format(ssoSettings.AADInstance, ssoSettings.Authority);
                    options.CallbackPath = ssoSettings.CallbackPath;
                    options.Scope.Add(ssoSettings.Scope);

                    options.Events.OnRemoteFailure = async context =>
                    {
                        context.HttpContext.SetResponseNocacheNostore();
                        if (context.Failure?.Message == "Correlation failed.")
                        {
                            context.HandleResponse();
                            context.Response.Headers.Add(HeaderNames.ContentType, "text/html; charset=utf-8");
                            await context.Response.WriteAsync(
                                "<html><head></head><body><pre style=\"word-wrap: break-word; white-space: pre-wrap;\">You have been idle for so long that the login process has been aborted. Please try again: <a href='/en/myericsson'>Sign in</a>.</pre></body></html>");
                        }
                    };

                    options.TokenValidationParameters = new TokenValidationParameters
                    {
                        ValidateIssuer = false,
                        RoleClaimType = ClaimTypes.Role,
                        NameClaimType = ClaimTypes.Name
                    };

                    options.Events.OnAuthenticationFailed = async context =>
                    {
                        context.HandleResponse();
                        await context.Response.BodyWriter.WriteAsync(
                            Encoding.ASCII.GetBytes(context.Exception.Message));
                    };

                    options.Events.OnRedirectToIdentityProvider = async ctx =>
                    {
                        // If the request ends up here, that means user is unauthorized.
                        // They can either be authenticated or unauthenticated.

                        // disable client caching
                        ctx.HttpContext.SetResponseNocacheNostore();

                        if (ctx.HttpContext?.User?.Identity?.IsAuthenticated != true && !ctx.Request.IsXhrRequest())
                        {
                            // continue redirecting user to signin page
                            return;
                        }

                        // Return 401 response and prevent redirecting to authentication server when user is authorized but has no ebiz access
                        ctx.Response.StatusCode = (int) HttpStatusCode.Unauthorized;
                        if (!ctx.Request.IsXhrRequest())
                        {
                            // return 401 page
                            ctx.Response.Headers.Add(HeaderNames.ContentType, "text/html; charset=utf-8");
                            var inMemoryResponse = EPiServer.ServiceLocation.ServiceLocator.Current
                                .GetService<InMemoryResponse>();
                            await ctx.Response.BodyWriter.WriteAsync(inMemoryResponse.UnauthorizedPageContent);
                        }

                        ctx.HandleResponse();
                    };

                    options.Events.OnTokenValidated = async ctx =>
                    {
                        if (!string.IsNullOrWhiteSpace(ctx.Properties.RedirectUri))
                        {
                            var redirectUri = new Uri(ctx.Properties.RedirectUri, UriKind.RelativeOrAbsolute);
                            if (redirectUri.IsAbsoluteUri)
                            {
                                ctx.Properties.RedirectUri = redirectUri.PathAndQuery;
                            }
                        }

                        var logger = ctx.HttpContext.RequestServices.GetService<IWebsiteLogger>();
                        var authenticationService =
                            ctx.HttpContext.RequestServices.GetService<IAuthenticationService>();
                        // Update name claim to Signum
                        var identity = ctx.Principal?.Identity as ClaimsIdentity;
                        if (identity != null)
                        {
                            var userSignum = identity.GetSignum();
                            if (userSignum == null)
                            {
                                logger?.Error(
                                    $"Signum does not exist in claims, cannot sign in the user ID: {identity.FindFirst(ClaimConstants.ObjectId)}");
                                return;
                            }

                            if (authenticationService != null)
                            {
                                authenticationService.UpdateCommonUserClaims(ctx);
                                await authenticationService.SyncMembershipsAsync(ctx);
                            }
                        }
                    };

                    options.Events.OnAuthorizationCodeReceived = async ctx =>
                    {
                        var logger = ctx.HttpContext.RequestServices.GetService<IWebsiteLogger>();
                        var identity = ctx.Principal?.Identity as ClaimsIdentity;
                        var userSignum = identity.GetSignum();
                        if (userSignum == null)
                        {
                            // If AD does not send signum, prevent user from signing in & log the event.
                            var message =
                                $"Signum does not exist in claims, cannot sign in the user ID: {identity?.FindFirst(ClaimConstants.ObjectId)}";
                            logger?.Error(message);
                            throw new SecurityException(message);
                        }

                        IAuthenticationService authenticationService =
                            ctx.HttpContext.RequestServices.GetRequiredService<IAuthenticationService>();
                        if (authenticationService != null && identity != null)
                        {
                            // Check if user has role WebEditors/WebAdmins, if user exist then this is a CMS editor / admin user
                            var isCmsUser = Global.CmsUsers.Any(t => identity.HasClaim(ClaimTypes.Role, t));
                            await authenticationService.VerifyEBizAccessAsync(ctx, userSignum, isCmsUser);
                            authenticationService.CacheUserMarketWithAdClaim(ctx);

                            // update ecd in background thread
                            _ = ctx.HttpContext.RequestServices.GetRequiredService<IBusinessPortalFeedService>()
                                .UpdateEcdCountryCompanyAsync(new UpdateEcdCountryCompanyInput
                                {
                                    UserSignum = userSignum,
                                });
                        }

                    };
                });

            return services;
        }

        public static void ConfigExternalReviewAuthorize(this IServiceCollection services)
        {
            // add authorize policy for external review
            services.AddAuthorization(opt => opt.AddPolicy(ExternalReviewAuthorizeHandler.ExternalReviewPolicy,
                builder => { builder.AddRequirements(new ExternalReviewAuthorizeRequirement()); }));

            services.AddAdvancedReviews();
            // config advanced review module as public module
            services.Configure<PublicModuleOptions>(publicModuleOptions =>
            {
                if (!publicModuleOptions.Items.Any(i =>
                        i.Name.Equals("advanced-cms-external-reviews", StringComparison.OrdinalIgnoreCase)))
                {
                    publicModuleOptions.Items.Add(new ModuleDetails()
                    {
                        Name = "advanced-cms-external-reviews"
                    });
                }

                if (!publicModuleOptions.Items.Any(i =>
                        i.Name.Equals("advanced-cms-approval-reviews", StringComparison.OrdinalIgnoreCase)))
                {
                    publicModuleOptions.Items.Add(new ModuleDetails()
                    {
                        Name = "advanced-cms-approval-reviews"
                    });
                }
            });
            services.AddScoped<IAuthorizationHandler, ExternalReviewAuthorizeHandler>();
        }

        public static IServiceCollection AddJwt(this IServiceCollection services, IConfiguration configuration)
        {
            var jwtOptions = new JwtOptions(configuration);
            services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
                .AddJwtBearer(options =>
                {
                    options.TokenValidationParameters = new TokenValidationParameters
                    {
                        ValidateIssuer = true,
                        ValidateAudience = true,
                        ValidateLifetime = true,
                        ValidateIssuerSigningKey = true,
                        ValidIssuer = jwtOptions.Issuer,
                        ValidAudience = jwtOptions.Audience,
                        // ValidAudiences = jwtOptions.Audiences,
                        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtOptions.SecretKey))
                    };
                });
            return services;
        }
    }
}