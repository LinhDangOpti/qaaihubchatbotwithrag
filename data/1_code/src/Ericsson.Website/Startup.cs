using EPiBootstrapArea.Providers;
using EPiServer.Cms.Shell;
using EPiServer.Cms.TinyMce;
using EPiServer.Cms.UI.Admin;
using EPiServer.Cms.UI.VisitorGroups;
using EPiServer.Data;
using EPiServer.Find;
using EPiServer.Find.Cms;
using EPiServer.Find.Framework;
using EPiServer.Find.Statistics;
using EPiServer.Find.UI;
using EPiServer.Framework.Serialization.Internal;
using EPiServer.Framework.Web.Resources;
using EPiServer.Scheduler;
using EPiServer.Web.Mvc.Html;
using EPiServer.Web.Routing;
using Ericsson.Core;
using Ericsson.Core.WebApi.Graph;
using Ericsson.Infrastructure.Middleware;
using Ericsson.Infrastructure.Provider;
using Ericsson.Website.Extensions;
using Ericsson.Website.Initialization;
using Hangfire;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.AspNetCore.Rewrite;
using Microsoft.AspNetCore.Server.Kestrel.Core;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.FileProviders;
using Microsoft.Extensions.Hosting;
using Newtonsoft.Json;
using System;
using System.IO;
using System.Linq;
using EPiServer.Core;
using EPiServer.DataAbstraction;
using Ericsson.Website.Extensions.Initializations;
using Ericsson.Website.WebApi.Controllers;
using Hangfire.Redis.StackExchange;
using Microsoft.AspNetCore.Mvc.Controllers;
using Microsoft.AspNetCore.ResponseCompression;

namespace Ericsson.Website
{
    public class Startup
    {
        private readonly IWebHostEnvironment _webHostingEnvironment;
        private readonly IConfiguration _configuration;

        public Startup(IWebHostEnvironment webHostingEnvironment, IConfiguration configuration)
        {
            _webHostingEnvironment = webHostingEnvironment;
            _configuration = configuration;
        }

        public void ConfigureServices(IServiceCollection services)
        {
            services.AddResponseCompression(options =>
            {
                options.EnableForHttps = true; // Enable compression for HTTPS connections
                options.Providers.Add<BrotliCompressionProvider>(); // Enable Brotli compression
                options.Providers.Add<GzipCompressionProvider>(); // Enable Gzip compression
            });

            services.AddMemoryCache();

            services.Configure<SchedulerOptions>(o => { o.Enabled = true; });

            var connectionstring = _configuration.GetConnectionString(Global.ConnectionStringName.CmsDb);
            var redisConnectionString = _configuration.GetConnectionString(Global.ConnectionStringName.RedisDb)!;
            services.Configure<DataAccessOptions>(o => { o.SetConnectionString(connectionstring); });
            services.ConfigApplicationIdentity(_configuration);

            if (_webHostingEnvironment.IsDevelopment())
            {
                services.Configure<ClientResourceOptions>(uiOptions => { uiOptions.Debug = true; });
            }
            else
            {
                services.AddCmsCloudPlatformSupport(_configuration);
            }

            services.AddMvc((mopts) =>
            {
                // We need to roll our own support for DefaultDisplayOptionAttribute (for EPiBootstrapArea)
                mopts.ModelMetadataDetailsProviders.Add(new DefaultDisplayOptionMetadataProvider());
            });

            services.AddHttpContextAccessor();

            services.AddCmsHost()
                .AddCmsHtmlHelpers()
                .AddCmsUI()
                .AddAdmin()
                .AddVisitorGroupsUI()
                .AddTinyMce();

            try
            {
                // we're not using find api tracking so remove it's implement
                var findApiTrackingService =
                    services.FirstOrDefault(
                        m => m.ImplementationType?.IsAssignableFrom(typeof(ScriptInjection)) == true);
                if (findApiTrackingService != null)
                {
                    services.Remove(findApiTrackingService);
                }
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
            }

            services.AddSingleton<ObjectSerializerFactory, ObjectSerializerFactory>();

            services.AddEmbeddedLocalization<Startup>();

            services.AddFindCms();
            services.AddFindStatistics();
            services.AddFind();
            services.AddFindFramework();
            services.AddFindCore();

            // HangFire background jobs
            services.AddHangfire((sp, config) =>
            {
                config.UseSerializerSettings(new JsonSerializerSettings
                    {ReferenceLoopHandling = ReferenceLoopHandling.Ignore});
                config.UseRedisStorage(redisConnectionString);
            });
            services.AddHangfireServer(options => { options.WorkerCount = 5; });

            services.AddControllers().AddNewtonsoftJson(options =>
                options.SerializerSettings.ReferenceLoopHandling = ReferenceLoopHandling.Ignore
            );

            // Register required services for Ericsson
            services.AddEricsson(_configuration);

            // If using Kestrel:
            long fileSizeLimit = _configuration.GetValue<long>("EPiServer:CmsUI:Upload:FileSizeLimit");
            services.Configure<KestrelServerOptions>(options =>
            {
                options.Limits.MaxRequestBodySize = fileSizeLimit;
                options.AllowSynchronousIO = true;
            });
            services.Configure<FormOptions>(options => { options.MultipartBodyLengthLimit = fileSizeLimit; });

            //Add AdvancedReviews plugin
            services.ConfigExternalReviewAuthorize();
            services.AddAuthorization(options =>
            {
                options.AddPolicy(ClaimConstants.HasEBizAccess,
                    policy => policy.RequireClaim(ClaimConstants.HasEBizAccess));
            });

            if (!_webHostingEnvironment.IsProduction())
            {
                services.AddSwaggerGen(options =>
                {
                    options.DocInclusionPredicate((s, description) =>
                    {
                        if (string.IsNullOrWhiteSpace(description.HttpMethod))
                        {
                            return false;
                        }

                        if (description.ActionDescriptor is not ControllerActionDescriptor actionDescriptor)
                        {
                            return false;
                        }
                        return actionDescriptor.ControllerTypeInfo?.IsAssignableTo(typeof(BaseApiController)) == true;
                    });
                });
            }
        }

        // This method gets called by the runtime. Use this method to configure the HTTP request pipeline.
        public void Configure(
            IApplicationBuilder app,
            IWebHostEnvironment env)
        {
            app.UseResponseCompression();
            app.UseMiddleware<AddHeadersMiddleware>();
            app.UseMiddleware<OverwriteHostMiddleware>();
            app.UseMiddleware<MsOfficeLinkPrefetchMiddleware>();
            app.UseMiddleware<FormExceptionHandlerMiddleware>();

            /*TODO:
             * Advanced Reviews has issues in latest version (1.3.3). I must overwrite some classes to make it works.
             * Issue 1: only show eng version in view mode
             * Issue 2: return blank page in review mode
             * When new version is released, pls remove "AdvancedReviewsMiddleware" and re-test the issues.
             */
            app.UseMiddleware<AdvancedReviewsMiddleware>();

            if (env.IsDevelopment())
            {
                // rewrite cf resized image urls when debugging
                var options = new RewriteOptions().AddRedirect("cdn-cgi\\/image\\/[^\\/]+\\/(.*)", "$1", 301);
                app.UseRewriter(options);

                app.UseDeveloperExceptionPage();
            }
            else
            {
                app.UseMiddleware<AiExceptionHandlerMiddleware>();
            }

            app.UseMiddleware<Custom404HandlerMiddleware>();

            env.ContentRootFileProvider = new CaseAwarePhysicalFileProvider(env.ContentRootPath);
            env.WebRootFileProvider = new CaseAwarePhysicalFileProvider(env.WebRootPath);

            app.UseStaticFiles();
            app.UseMiddleware<AddInstanceMiddleware>();

            app.UseStaticFiles(new StaticFileOptions
            {
                FileProvider = new PhysicalFileProvider(Path.Combine(env.ContentRootPath,
                    "CdnSwitchers/HostnameMappings/Views/scripts")),
            });
            app.UseStaticFiles(new StaticFileOptions
            {
                FileProvider = new PhysicalFileProvider(Path.Combine(env.ContentRootPath,
                    "Plugins/CleanUpNonCompliantMedia/Views/scripts")),
            });
            app.UseStaticFiles(new StaticFileOptions
            {
                FileProvider = new PhysicalFileProvider(Path.Combine(env.ContentRootPath,
                    "CmsEditorPlugins/CacheManagements/Views/dist")),
                RequestPath = "/editorplugins/cachemanagements/views/dist"
            });
            app.UseStaticFiles(new StaticFileOptions
            {
                FileProvider = new PhysicalFileProvider(Path.Combine(env.ContentRootPath,
                    "Plugins/CleanFilesUploadedViaForms/Views/scripts")),
            });
            app.UseStaticFiles(new StaticFileOptions
            {
                FileProvider =
                    new PhysicalFileProvider(Path.Combine(env.ContentRootPath, "Reports/UserGroups/Views/dist")),
                RequestPath = "/reports/usergroups/views/dist"
            });
            app.UseStaticFiles(new StaticFileOptions
            {
                FileProvider = new PhysicalFileProvider(Path.Combine(env.ContentRootPath,
                    "Plugins/CleanupQbankMedia/Views/scripts")),
            });

            app.UseStaticFiles(new StaticFileOptions
            {
                FileProvider = new PhysicalFileProvider(Path.Combine(env.ContentRootPath,
                    "Plugins/ScheduleJobsSettings/frontend/app/dist")),
                RequestPath = "/schedule-job-settings/views/dist"
            });
            app.UseStaticFiles(new StaticFileOptions
            {
                FileProvider = new PhysicalFileProvider(Path.Combine(env.ContentRootPath,
                    "Plugins/ServerCacheControl/frontend/app/dist")),
                RequestPath = "/Plugins/ServerCacheControl/frontend/app/dist"
            });
            app.UseMiddleware<RedirectCheckerMiddleware>();

            app.UseRouting();

            // This is required for Episerver forms captcha block
            app.UseSession();

            app.UseAuthentication();
            app.UseAuthorization();

            if (!env.IsProduction())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            // should use this method for static file that belongs to cms module (report, custom admin)
            app.UseRestrictedStaticResource(Global.CmsAdmins, new StaticFileOptions
            {
                FileProvider =
                    new PhysicalFileProvider(Path.Combine(env.ContentRootPath, "Reports/Resources")),
                RequestPath = "/reports/resources",
            });
            
            app.UseRestrictedStaticResource(Global.CmsUsers, new StaticFileOptions
            {
                FileProvider =
                    new PhysicalFileProvider(Path.Combine(env.ContentRootPath, "Plugins")),
                RequestPath = "/plugins",
            });

            app.UseEndpoints(endpoints =>
            {
                endpoints.MapContent();
                endpoints.MapRazorPages();

                // Controller route for Embeddable application block
                endpoints.MapControllerRoute("EmbeddedResource",
                    $"{EmbeddableApplicationSupport.Constants.EmbeddedResource}/{{*paths}}",
                    new {controller = "EmbeddedResource", action = "Index"});

                endpoints.MapControllerRoute("MarketplaceRequestProductQuote",
                    "MarketplaceRequestProductQuote/{action}",
                    new {controller = "MarketplaceProductPage", action = "RequestQuote"});

                endpoints.Map("api/location", async context => { await context.Response.WriteAsync($"ok"); });
            });

            app.UseHangfireDashboard("/hangfire", new DashboardOptions
            {
                Authorization = new[] {new HangfireDashboardAuthorizationFilter()}
            });

            app.UseCdnSupport();
        }
    }
}