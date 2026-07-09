using Ericsson.Core.Models.ViewModels.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Ericsson.Core.Services.Interfaces.Repository
{
    public interface ICacheToBePurgedRepository : IWritableRepository
    {
        Task<List<CacheToBePurgedReadModel>> GetAsync(GetCacheToBePurgedParams input);
        void Add(IEnumerable<CacheToBePurgedAddModel> data);
        void Delete(IEnumerable<long> ids);
        Task DeleteBySqlAsync(DeleteBySqlParams input);
    }
}
