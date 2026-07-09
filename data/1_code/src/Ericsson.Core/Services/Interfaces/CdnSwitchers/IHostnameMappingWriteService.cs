using System.Threading.Tasks;

namespace Ericsson.Core.Services.Interfaces.CdnSwitchers
{
    public interface IHostnameMappingWriteService
    {
        Task<int> AddAsync(HostnameMappingAddInput input);
        Task<bool> UpdateAsync(HostnameMappingUpdateInput input);
        Task<bool> DeleteAsync(int id);
    }
}