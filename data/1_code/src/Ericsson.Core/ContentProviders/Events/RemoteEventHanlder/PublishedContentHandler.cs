using Ericsson.Core.ContentProviders.Events.Models;
using System.Threading.Tasks;

namespace Ericsson.Core.ContentProviders.Events.RemoteEventHanlder
{
    /// <summary>
    /// Handle sync published content raised from other instances
    /// </summary>
    public class PublishedContentHandler : BaseEventHandler<PublishedContentEvent>
    {
        protected override Task<bool> HandleRemoteEvent(PublishedContentEvent @event)
        {
            return LocalEventService.PublishedEventWithRetry(GetContent(@event));
        }
    }
}
