using EPiServer;
using EPiServer.Core;
using EPiServer.Core.Routing;
using EPiServer.Data.Dynamic;
using EPiServer.DataAbstraction;
using EPiServer.Framework;
using EPiServer.Framework.Initialization;
using EPiServer.Logging;
using EPiServer.Scheduler;
using EPiServer.ServiceLocation;
using EPiServer.Web;
using Ericsson.Website.Plugins.MetadataGeneratorAddOn.Models.DynamicStore;
using Ericsson.Website.Plugins.MetadataGeneratorAddOn.Options;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using Ericsson.Website.Plugins.MetadataGeneratorAddOn.Initialization.Jobs;
using Ericsson.Website.Plugins.MetadataGeneratorAddOn.Services.MetadataSetting;

namespace Ericsson.Website.Plugins.MetadataGeneratorAddOn.Initialization
{
    [InitializableModule]
    public class MetadataInitializeModule : IConfigurableModule
    {
        public ILogger Logger = LogManager.GetLogger(typeof(MetadataInitializeModule));

        public void Initialize(InitializationEngine context)
        {
            var contentUrlGeneratorEvents = context.Locate.Advanced.GetInstance<IContentUrlGeneratorEvents>();
            contentUrlGeneratorEvents.GeneratingUrl += OnGeneratingUrl;
            var contentEvent = context.Locate.Advanced.GetInstance<IContentEvents>();
            contentEvent.LoadingContent += OnLoadingContent;
            RunCleanUp(context);
        }

        private void RunCleanUp(InitializationEngine context)
        {
            Task.Run(async () =>
            {
                try
                {
                    if (context.Locate.Advanced.GetInstance<MetadataGeneratorSection>()?.ForceRemoveOldData != true)
                    {
                        return;
                    }

                    var cleanJob = context.Locate.Advanced.GetInstance<IScheduledJobRepository>()
                        .Get(new Guid(MetadataCleanJob.JobId));

                    var jobResult = await context.Locate.Advanced.GetInstance<IScheduledJobExecutor>()
                        .StartAsync(cleanJob);
                    Logger.Information($"clean old data {jobResult.Message}");

                    var ddsStore = typeof(MetadataGeneratorDDSSetting).GetOrCreateStore();
                    foreach (var metadataGeneratorDdsSetting in ddsStore.LoadAll<MetadataGeneratorDDSSetting>())
                    {
                        ddsStore.Delete(metadataGeneratorDdsSetting);
                    }
                }
                catch (Exception e)
                {
                    Logger.Error("RunCleanUp fail", e);
                }
            });
        }

        private void OnLoadingContent(object sender, ContentEventArgs e)
        {
            try
            {
                var metadataConfigurationOptions = ServiceLocator.Current.GetInstance<IHttpContextAccessor>()
                    .HttpContext
                    ?.RequestServices.GetInstance<MetadataConfigurationState>();
                if (metadataConfigurationOptions?.IsOnMetadataMode != true)
                {
                    return;
                }

                var metadataSetting = ServiceLocator.Current.GetInstance<IMetadataSettingService>()
                    ?.GetSettingModel(false);

                if (metadataSetting?.DisablePlugin == true)
                {
                    return;
                }

                var exposedItem = metadataConfigurationOptions.ExposeListItem.FirstOrDefault(m =>
                    m.ID == e.ContentLink.ID && m.WorkID != e.ContentLink.WorkID);
                if (exposedItem == null)
                {
                    return;
                }

                var lang = e.Content is ILocalizable localizable ? localizable.Language.Name : "en";
                if (!ServiceLocator.Current.GetInstance<IContentRepository>()
                        .TryGet<IContent>(exposedItem, new CultureInfo(lang), out var latestContentItem))
                {
                    return;
                }

                e.Content = latestContentItem;
                e.ContentLink = latestContentItem.ContentLink;
                e.CancelAction = true;
            }
            catch (Exception exception)
            {
                Logger.Error("Loading data fail", exception);
            }
        }

        private void OnGeneratingUrl(object sender, UrlGeneratorEventArgs args)
        {
            var metadataConfigurationOptions = ServiceLocator.Current.GetInstance<IHttpContextAccessor>()
                .HttpContext?.RequestServices.GetInstance<MetadataConfigurationState>();

            if (metadataConfigurationOptions?.IsOnMetadataMode == true)
            {
                args.Context.ContextMode = ContextMode.Default;
            }
        }

        public void Uninitialize(InitializationEngine context)
        {
            var contentUrlGeneratorEvents = context.Locate.Advanced.GetInstance<IContentUrlGeneratorEvents>();
            contentUrlGeneratorEvents.GeneratingUrl -= OnGeneratingUrl;
            var contentEvent = context.Locate.Advanced.GetInstance<IContentEvents>();
            contentEvent.LoadingContent -= OnLoadingContent;
        }

        public void ConfigureContainer(ServiceConfigurationContext context)
        {
            context.Services.AddScoped<MetadataGeneratorSection>();
        }
    }
}