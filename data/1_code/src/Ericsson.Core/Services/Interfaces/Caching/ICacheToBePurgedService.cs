using System.Collections.Generic;
using System.Threading.Tasks;
using Ericsson.Core.Models.ViewModels.Entities;

namespace Ericsson.Core.Services.Interfaces.Caching
{
    public interface ICacheToBePurgedService
    {
        Task<List<CacheToBePurgedReadModel>> GetAsync(GetCacheToBePurgedParams input);
        Task AddAsync(IEnumerable<CacheToBePurgedAddModel> data);
        Task DeleteAsync(IEnumerable<long> ids);
        Task DeleteOutdatedRecordsAsync();
    }
}
