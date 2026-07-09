using EPiServer;
using EPiServer.Core;
using Ericsson.Core.ContentProviders.Events.Models;
using System;

namespace Ericsson.Core.ContentProviders.Events
{
    /// <summary>
    /// remote event factory
    /// </summary>
    internal class EventFactory
    {
        public RemoteMessage CreateRemotelySendMessage(ContentEventArgs eventArgs, EventType eventType, Guid senderGuid)
        {
            var @event = new BaseEvent()
            {
                ContentLink = eventArgs.ContentLink,
                InstanceSender = senderGuid,
                ContentLanguage = (eventArgs.Content as ILocalizable)?.Language?.Name
            };
            BaseEvent @senderEvent;
            switch (eventType)
            {
                case EventType.CreatedContent:

                    @senderEvent = new CreatedContentEvent(@event);
                    break;
                case EventType.DeletedContentLanguage:
                    @senderEvent = new DeletedContentLanguageEvent(@event);
                    break;
                case EventType.MovedContent:
                    @senderEvent = new MovedContentEvent(@event)
                    {
                        OriginalContentLink = (eventArgs as MoveContentEventArgs)?.OriginalContentLink
                    };
                    break;
                case EventType.PublishedContent:
                    @senderEvent = new PublishedContentEvent(@event);
                    break;
                default:
                    throw new Exception("Event Type is invalid");
            }

            return new RemoteMessage(@senderEvent);
        }
    }
}
