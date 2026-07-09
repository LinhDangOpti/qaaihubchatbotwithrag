using System.Runtime.Serialization;
using EPiServer.Core;

namespace Ericsson.Core.ContentProviders.Events.Models
{

    /// <summary>
    /// capture event moved content of cms event
    /// will use to send to other instances after current instance handle it
    /// </summary>
    [KnownType(typeof(MovedContentEvent))]
    public class MovedContentEvent : BaseEvent
    {
        public MovedContentEvent(BaseEvent baseEvent) : base(baseEvent)
        {
            EventType = EventType.MovedContent;
        }
        public MovedContentEvent()
        {
            EventType = EventType.MovedContent;
        }
        
        /// <summary>
        /// move to root id
        /// </summary>
        public ContentReference OriginalContentLink { get; set; }
    }
}
