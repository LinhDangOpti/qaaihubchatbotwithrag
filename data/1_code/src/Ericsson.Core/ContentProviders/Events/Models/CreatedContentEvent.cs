using System.Runtime.Serialization;

namespace Ericsson.Core.ContentProviders.Events.Models
{
    /// <summary>
    /// capture event created content of cms event,
    /// will use to send to other instances after current instance handle it
    /// </summary>
    [KnownType(typeof(CreatedContentEvent))]
    public class CreatedContentEvent : BaseEvent
    {
        public CreatedContentEvent(BaseEvent baseEvent) : base(baseEvent)
        {
            EventType = EventType.CreatedContent;
        }
        public CreatedContentEvent()
        {
            EventType = EventType.CreatedContent;
        }
    }

}
