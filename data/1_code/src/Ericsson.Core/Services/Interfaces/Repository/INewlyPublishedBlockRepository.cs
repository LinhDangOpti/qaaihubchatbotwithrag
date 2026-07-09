using Ericsson.Core.Models.ViewModels.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Ericsson.Core.Services.Interfaces.Repository
{
    public interface INewlyPublishedBlockRepository : IWritableRepository
    {
        Task<List<NewlyPublishedBlockReadModel>> GetAsync(NewlyPublishedBlockGetAsyncParams input);
        Task AddIfNotExistAsync(NewlyPublishedBlockAddModel data);
        void Delete(IEnumerable<long> ids);
    }
}
