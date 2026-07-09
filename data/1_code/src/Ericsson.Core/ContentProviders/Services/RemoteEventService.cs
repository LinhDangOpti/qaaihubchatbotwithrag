using EPiServer.Events;
using EPiServer.Events.Clients;
using EPiServer.ServiceLocation;
using Ericsson.Core.ContentProviders.Events.Models;
using Ericsson.Core.ContentProviders.Events.RemoteEventHanlder;
using Ericsson.Core.ContentProviders.Initialization;
using Ericsson.Core.Services.Interfaces.Logging;
using Newtonsoft.Json;
using System;
using System.Threading.Tasks;

namespace Ericsson.Core.ContentProviders.Services
{
    /// <summary>
    /// Handle remote event which raise after news provider content of one instance has been changed 
    /// </summary>
    [ServiceConfiguration(Lifecycle = ServiceInstanceScope.Singleton)]
    internal class RemoteEventService
    {
        public static Guid CustomProviderEventId = new("99D05A73-A0A2-4483-925F-568FFC254245");
        public static Guid CustomProviderRaiseId = new("0E09E2B1-2B38-4697-B6E2-629D9CB49E92");
        private readonly IWebsiteLogger _logger;
        private readonly NewsProviderManagerService _newsProviderManagerService;

        public RemoteEventService(IWebsiteLogger logger, NewsProviderManagerService newsProviderManagerService)
        {
            _logger = logger;
            _newsProviderManagerService = newsProviderManagerService;
        }

        public void RegisterEvent()
        {
            var eventRegistry = ServiceLocator.Current.GetInstance<IEventRegistry>();
            eventRegistry.Get(CustomProviderEventId).Raised += RemoteEventService_Raised;
        }

        private void RemoteEventService_Raised(object sender, EventNotificationEventArgs e)
        {
            HandlerMessage(e).GetAwaiter();
        }

        private async Task HandlerMessage(EventNotificationEventArgs e)
        {
            _logger.Information($"NewsProvider instance {ContentProviderEventInitialization.InstanceIdentify} recieved message{e.Param} from other instaces");
            if (e.Param is not string param)
            {
                _logger.Information("NewsProvider message is invalid");
                return;
            }
            try
            {
                var message = JsonConvert.DeserializeObject<RemoteMessage>(param);
                if (string.IsNullOrWhiteSpace(message?.EventType))
                {
                    _logger.Information("NewsProvider message type is null");
                    return;
                }
                var eventType = GetType().Assembly.GetType(message.EventType);
                if (eventType == null || !typeof(BaseEvent).IsAssignableFrom(eventType))
                {
                    _logger.Information($"NewsProvider message type is not inherit from {nameof(BaseEvent)}");
                    return;
                }

                var handlerType = typeof(BaseEventHandler<>).MakeGenericType(eventType);
                var eventHandlerInstance = ServiceLocator.Current.GetInstance(handlerType);
                if (eventHandlerInstance is not IRemoteEventHandler eventHandler)
                {
                    _logger.Information($"NewsProvider Cannot find handler for remote message");
                    return;
                }

                var isSuccess = await eventHandler.HandleEvent(message.EventContent);
                if (isSuccess)
                {
                    _logger.Information("NewsProvider update success from remote message");
                    return;
                }
                _logger.Information($"NewsProvider update fail from remote message from this instance {ContentProviderEventInitialization.InstanceIdentify}");

            }
            catch (Exception ex)
            {
                _logger.Error(ex, $"NewsProvider some Information happened when deserialize, {e.Param}");
                // if catch any error, will run reset all provider of current instance in back ground
                _newsProviderManagerService.ResetAllProvider(15 * 1000);
            }

        }

        public void SendRemoteMessage(RemoteMessage remoteMessage)
        {
            var eventRegistry = ServiceLocator.Current.GetInstance<IEventRegistry>();
            var messageJson = JsonConvert.SerializeObject(remoteMessage);
            _logger.Information($"Raised Event to other instance {messageJson}");

            eventRegistry.Get(CustomProviderEventId).Raise(CustomProviderRaiseId, messageJson);
        }
    }
}
