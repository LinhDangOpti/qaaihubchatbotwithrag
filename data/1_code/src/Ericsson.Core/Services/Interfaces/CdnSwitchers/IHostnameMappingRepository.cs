using System.Collections.Generic;
using System.Threading.Tasks;

namespace Ericsson.Core.Services.Interfaces.CdnSwitchers
{
    public interface IHostnameMappingReadRepository
    {
        Task<List<HostnameMappingReadModel>> GetAllMappingAsync();
    }
}