using System.Runtime.Serialization;

namespace Ericsson.Core.ContentProviders.Events.Models
{
    /// <summary>
    /// capture event published content of cms event
    /// will use to send to other instances after current instance handle it
    /// </summary>
    [KnownType(typeof(PublishedContentEvent))]
    public class PublishedContentEvent : BaseEvent
    {
        public PublishedContentEvent(BaseEvent baseEvent) : base(baseEvent)
        {
            EventType = EventType.PublishedContent;
        }
        public PublishedContentEvent()
        {
            EventType = EventType.PublishedContent;
        }
    }

}
