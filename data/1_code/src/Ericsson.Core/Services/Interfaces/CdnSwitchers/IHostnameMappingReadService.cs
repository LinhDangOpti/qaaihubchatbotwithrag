using System.Collections.Generic;
using System.Threading.Tasks;

namespace Ericsson.Core.Services.Interfaces.CdnSwitchers
{
    public interface IHostnameMappingReadService
    {
        Task<List<HostnameMappingReadModel>> GetAllMappingAsync();
        Task<HostnameMappingReadModel> GetMappingAsync(string fromHost);
        Task<HostnameMappingReadModel> GetMappingAsync(int id);
    }
}