using System.Collections.Generic;
using System.Threading.Tasks;

namespace Ericsson.Core.Services.Interfaces.CdnSwitchers
{
    public interface IHostnameMappingCacheService
    {
        Task<List<HostnameMappingReadModel>> GetAllAsync();
        Task PurgeAsync();
        Task SetAsync(List<HostnameMappingReadModel> data);
    }
}
