using Newtonsoft.Json;

namespace Ericsson.Core.ContentProviders.Events.Models
{
    /// <summary>
    /// Message content that can be send to other instances through message bus
    /// help connect information between multiple instances
    /// </summary>
    internal class RemoteMessage
    {
        public RemoteMessage()
        {

        }

        public RemoteMessage(BaseEvent @event)
        {
            EventContent= JsonConvert.SerializeObject(@event);
            EventType = @event.GetType().FullName;
        }
        
        /// <summary>
        /// corresponding type event to map content from remote event to local event
        /// </summary>
        public string EventType { get; set; }
        
        /// <summary>
        /// all remote event data
        /// </summary>
        public string EventContent { get; set; }
    }
}
