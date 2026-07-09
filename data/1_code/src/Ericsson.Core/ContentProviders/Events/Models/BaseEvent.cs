using EPiServer.Core;
using System;
using System.Runtime.Serialization;

namespace Ericsson.Core.ContentProviders.Events.Models
{
    public enum EventType
    {
        PublishedContent,
        CreatedContent,
        MovedContent,
        DeletedContentLanguage
    }
    
    [KnownType(typeof(BaseEvent))]
    public class BaseEvent
    {
        /// <summary>
        /// changed content link
        /// </summary>
        public ContentReference ContentLink { get; set; }
        
        /// <summary>
        /// change content language
        /// </summary>
        public string ContentLanguage { get; set; }
        
        /// <summary>
        /// id of sender instance
        /// </summary>
        public Guid InstanceSender { get; set; }
        
        /// <summary>
        /// type of local event
        /// </summary>
        public EventType EventType { get; set; }

        public BaseEvent()
        {

        }

        public BaseEvent(BaseEvent other)
        {
            EventType = other.EventType;
            ContentLanguage = other.ContentLanguage;
            ContentLink = other.ContentLink;
            InstanceSender = other.InstanceSender;
        }
    }

    public class EventMessage
    {

    }
}
