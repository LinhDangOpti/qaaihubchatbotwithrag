using EPiServer;
using EPiServer.Core;
using EPiServer.Framework.Cache;
using EPiServer.ServiceLocation;
using Ericsson.Core.ContentProviders.Constants;
using Ericsson.Core.ContentProviders.Events.Models;
using Ericsson.Core.ContentProviders.Initialization;
using Ericsson.Core.ContentProviders.Services;
using Ericsson.Core.Services.Interfaces.Logging;
using Newtonsoft.Json;
using System;
using System.Globalization;
using System.Threading.Tasks;

namespace Ericsson.Core.ContentProviders.Events.RemoteEventHanlder
{
    public interface IRemoteEventHandler
    {
        Task<bool> HandleEvent(string message);
    }
    public abstract class BaseEventHandler<T> : IRemoteEventHandler where T : BaseEvent
    {
        private readonly IObjectInstanceCache _instanceCache;
        private readonly IWebsiteLogger _logger;
        protected LocalEventService LocalEventService;

        protected BaseEventHandler()
        {
            LocalEventService = ServiceLocator.Current.GetInstance<LocalEventService>();
            _logger = ServiceLocator.Current.GetInstance<IWebsiteLogger>();
            _instanceCache = ServiceLocator.Current.GetInstance<IObjectInstanceCache>();
        }

        /// <summary>
        /// Process remote event and sync up data to current instances (add, remove, update contents)
        /// </summary>
        /// <param name="event"></param>
        /// <returns></returns>
        protected abstract Task<bool> HandleRemoteEvent(T @event);

        public async Task<bool> HandleEvent(string message)
        {

            var @event = GetEventFromRemote(message);
            if (@event == null)
            {
                return false;
            }
            // turn off index when event is from other instances, the custom index will base on this value, if existing value => won't index otherwise
            _instanceCache.Insert(ProviderConstant.NewsProviderDisableIndexCacheKey, true, ProviderConstant.NewsProviderIndexCacheEvictionPolicy);
            var result = await HandleRemoteEvent(@event);
            // turn on index when event is from other instances is handled
            _instanceCache.Remove(ProviderConstant.NewsProviderDisableIndexCacheKey);
            return result;
        }

        /// <summary>
        /// get changed content from remote event
        /// </summary>
        /// <param name="remoteEvent">event that raise from other instance</param>
        /// <returns></returns>
        protected IContent GetContent(BaseEvent remoteEvent)
        {
            var repository = ServiceLocator.Current.GetInstance<IContentRepository>();
            return repository.TryGet<IContent>(remoteEvent.ContentLink, new CultureInfo(remoteEvent.ContentLanguage), out var content) ? content : null;
        }

        /// <summary>
        /// Get event from string which receive from other instances though message bus
        /// </summary>
        /// <param name="message">message from other instances</param>
        /// <returns></returns>
        protected T GetEventFromRemote(string message)
        {
            _logger.Information("NewsProvider using string through message bus");
            try
            {
                var @event = JsonConvert.DeserializeObject<T>(message);

                // if the event is raise by current instances => do nothing
                if (@event != null && @event.InstanceSender != ContentProviderEventInitialization.InstanceIdentify)
                {
                    _logger.Information($"newsprovider message from other instance {@event.InstanceSender} will be handled by this instance {ContentProviderEventInitialization.InstanceIdentify}");
                    return @event;
                }

                _logger.Information(
                    $"newsprovider this is from current instance {ContentProviderEventInitialization.InstanceIdentify}");
                return null;

            }
            catch (Exception e)
            {
                _logger.Error(e, "NewsProvider some Information happend when desialize");
            }

            return null;
            //throw new Exception("Event from other instance invalid format");
        }

    }
}
