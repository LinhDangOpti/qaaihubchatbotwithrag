using Ericsson.Core.ContentProviders.Events.Models;
using System.Threading.Tasks;

namespace Ericsson.Core.ContentProviders.Events.RemoteEventHanlder
{
    /// <summary>
    /// Handle sync new content raised from other instances
    /// </summary>
    public class CreatedContentHandler : BaseEventHandler<CreatedContentEvent>
    {
        protected override Task<bool> HandleRemoteEvent(CreatedContentEvent @event)
        {
            // call local created event handler
            return LocalEventService.OnCreatedEventWithRetry(GetContent(@event));
        }
    }
}
