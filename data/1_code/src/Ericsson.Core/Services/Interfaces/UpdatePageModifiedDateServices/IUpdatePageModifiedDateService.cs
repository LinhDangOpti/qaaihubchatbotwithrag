using System.Collections.Generic;
using System.Threading.Tasks;

namespace Ericsson.Core.Services.Interfaces.UpdatePageModifiedDateServices
{
    public interface IUpdatePageModifiedDateService
    {
        Task SaveNewlyPublishedBlockReferenceInBackground(NewlyPublishedBlockReference blockReference);
        Task<HashSet<ContentReferenceWithLanguageBranch>> UpdatePagesModifiedDateAsync(UpdatePageModifiedDateParams parameters);
    }
}