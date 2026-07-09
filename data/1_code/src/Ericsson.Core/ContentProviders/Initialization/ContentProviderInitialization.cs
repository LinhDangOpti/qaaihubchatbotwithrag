using EPiServer;
using EPiServer.Core;
using EPiServer.Find.ClientConventions;
using EPiServer.Find.Framework;
using EPiServer.Framework;
using EPiServer.Framework.Initialization;
using EPiServer.Initialization.Internal;
using EPiServer.ServiceLocation;
using Ericsson.Core.ContentProviders.Events;
using Ericsson.Core.ContentProviders.Events.Models;
using Ericsson.Core.ContentProviders.Events.RemoteEventHanlder;
using Ericsson.Core.ContentProviders.Helper;
using Ericsson.Core.ContentProviders.Services;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Diagnostics;
using System.Threading.Tasks;
using Ericsson.Core.Models.Pages;
using Ericsson.Core.Services.Interfaces.Configuration;
using EventType = Ericsson.Core.ContentProviders.Events.Models.EventType;

namespace Ericsson.Core.ContentProviders.Initialization
{
    [InitializableModule]
    [ModuleDependency(typeof(CmsDataInitialization))]
    [ModuleDependency(typeof(EPiServer.Find.Cms.Module.IndexingModule))]
    public class ContentProviderEventInitialization : IConfigurableModule
    {
        public static readonly Guid InstanceIdentify;
        private LocalEventService _localEventService;

        static ContentProviderEventInitialization()
        {
            InstanceIdentify = Guid.NewGuid();
        }

        public void Initialize(InitializationEngine context)
        {
            InitFindIndex();
            InitGlobalRemoteEvent(context);

            // init provider in background
            var newsProviderServiceManager = context.Locate.Advanced.GetInstance<NewsProviderManagerService>();
            ProviderTaskHelper.RunBackgroundQueueTask(() => newsProviderServiceManager.InitializeProviderForMiniSite(),
                5 * 60 * 1000);
            _localEventService = context.Locate.Advanced.GetInstance<LocalEventService>();

            context.InitComplete += (_, _) =>
            {
                // this one to make our event run very lastly in chain events
                InitializeContentEvent(context);
            };
        }

        #region Find Init

        private void InitFindIndex()
        {
            // Include the custom NewsProvider field
            SearchClient.Instance.Conventions.ForInstancesOf<PageData>().IncludeField(x => x.IsContentInNewsProvider());
        }

        #endregion

        #region global remote event

        /// <summary>
        /// the remote event that raise event to other instances after news provider of current instance updated
        /// usually run after cms content has been changed
        /// </summary>
        /// <param name="context"></param>
        private void InitGlobalRemoteEvent(InitializationEngine context)
        {
            var remoteService = context.Locate.Advanced.GetInstance<RemoteEventService>();
            remoteService.RegisterEvent();
        }

        #endregion

        #region internal event

        private void InitializeContentEvent(InitializationEngine context)
        {
            var events = context.Locate.Advanced.GetInstance<IContentEvents>();
            events.PublishedContent += OnPublishedEvent;
            events.MovedContent += OnMovedEvent;
            events.DeletedContentLanguage += OnDeletedLanguageEvent;
            // events.CreatedContent += OnCreatedEvent;
        }

        /// <summary>
        /// Raise a event to other instance, due to content provider only exists in memory of each instance
        /// when one instance has published contents, other instances need to know that contents have been changed
        /// then they will update their content provider
        /// </summary>
        /// <param name="localHandlerResult">update news provider result of current instance</param>
        /// <param name="args"></param>
        /// <param name="eventType"></param>
        /// <returns></returns>
        private async Task RaiseRemoteEvent(Func<LocalEventService, Task<bool>> localHandlerResult,
            ContentEventArgs args, EventType eventType)
        {
            var shouldRaiseRemoteEvent = await localHandlerResult(_localEventService);
            if (shouldRaiseRemoteEvent)
            {
                var eventFactory = new EventFactory();
                var remoteMessage = eventFactory.CreateRemotelySendMessage(args, eventType, InstanceIdentify);
                var remoteService = ServiceLocator.Current.GetInstance<RemoteEventService>();
                remoteService.SendRemoteMessage(remoteMessage);
            }
        }

        private void OnPublishedEvent(object sender, ContentEventArgs args)
        {
            if (args.Content is SiteSettingsPage || ProviderContentHelper.ContentBelongToAnyProvider(args.Content))
            {
                Task.Run(async () =>
                {
                    await RaiseRemoteEvent(
                        (localEventService) => localEventService.PublishedEventWithRetry(args.Content), args,
                        EventType.PublishedContent);
                });

            }
        }

        private void OnMovedEvent(object sender, ContentEventArgs args)
        {
            if (args is not MoveContentEventArgs contentEventArgs)
            {
                return;
            }

            if (ProviderContentHelper.ContentBelongToAnyProvider(args.Content)
                || ProviderContentHelper.ContentBelongToAnyProvider(contentEventArgs.OriginalParent))
            {
                Task.Run(async () =>
                {
                    await RaiseRemoteEvent(
                        (localEventService) =>
                            localEventService.OnMovedEventWithRetry(args.Content, contentEventArgs.OriginalParent),
                        args,
                        EventType.MovedContent);
                });
             
            }
        }


        private void OnDeletedLanguageEvent(object sender, ContentEventArgs args)
        {
            if (ProviderContentHelper.ContentBelongToAnyProvider(args.Content))
            {
                Task.Run(async () =>
                {
                    await RaiseRemoteEvent(
                        (localEventService) => localEventService.OnDeletedLanguageEventWithRetry(args.Content), args,
                        EventType.DeletedContentLanguage);
                });

            }
           
        }

        #endregion

        public void Uninitialize(InitializationEngine context)
        {
            var events = context.Locate.Advanced.GetInstance<IContentEvents>();
            events.PublishedContent -= OnPublishedEvent;
            events.MovedContent -= OnMovedEvent;
            events.DeletedContentLanguage -= OnDeletedLanguageEvent;
        }

        public void ConfigureContainer(ServiceConfigurationContext context)
        {
            // register remote event handler
            context.Services.AddTransient<BaseEventHandler<PublishedContentEvent>, PublishedContentHandler>();
            context.Services.AddTransient<BaseEventHandler<MovedContentEvent>, MovedContentHandler>();
            context.Services
                .AddTransient<BaseEventHandler<DeletedContentLanguageEvent>, DeletedContentLanguageHandler>();
            context.Services.AddTransient<BaseEventHandler<CreatedContentEvent>, CreatedContentHandler>();
        }
    }
}