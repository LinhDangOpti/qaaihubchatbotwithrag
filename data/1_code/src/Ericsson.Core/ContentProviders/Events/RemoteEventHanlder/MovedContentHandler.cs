using Ericsson.Core.ContentProviders.Events.Models;
using System.Threading.Tasks;

namespace Ericsson.Core.ContentProviders.Events.RemoteEventHanlder
{
    /// <summary>
    /// Handle sync move content raised from other instances
    /// </summary>
    public class MovedContentHandler : BaseEventHandler<MovedContentEvent>
    {
        protected override Task<bool> HandleRemoteEvent(MovedContentEvent @event)
        {
            return LocalEventService.OnMovedEventWithRetry(GetContent(@event), @event.OriginalContentLink);
        }
    }
}
