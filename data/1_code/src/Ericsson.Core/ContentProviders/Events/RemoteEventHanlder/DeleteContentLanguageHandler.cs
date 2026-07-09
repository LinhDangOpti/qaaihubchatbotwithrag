using System.Threading.Tasks;
using Ericsson.Core.ContentProviders.Events.Models;

namespace Ericsson.Core.ContentProviders.Events.RemoteEventHanlder
{
    /// <summary>
    /// Handle sync remove content raised from other instances
    /// </summary>
    public class DeletedContentLanguageHandler : BaseEventHandler<DeletedContentLanguageEvent>
    {
        protected override Task<bool> HandleRemoteEvent(DeletedContentLanguageEvent @event)
        {
            return LocalEventService.OnDeletedLanguageEventWithRetry(GetContent(@event));
        }
    }
}
