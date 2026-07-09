using System.Runtime.Serialization;

namespace Ericsson.Core.ContentProviders.Events.Models
{
    /// <summary>
    /// capture event deleted language content of cms event
    /// will use to send to other instances after current instance handle it
    /// </summary>
    [KnownType(typeof(DeletedContentLanguageEvent))]
    public class DeletedContentLanguageEvent : BaseEvent
    {
        public DeletedContentLanguageEvent(BaseEvent baseEvent) : base(baseEvent)
        {
            EventType = EventType.DeletedContentLanguage;
        }
        public DeletedContentLanguageEvent()
        {
            EventType = EventType.DeletedContentLanguage;
        }
    }
}
