using Ericsson.Core.Models.Entities;
using Ericsson.Core.Services.Interfaces.Repository;
using System.Threading.Tasks;

namespace Ericsson.Core.Services.Interfaces.CdnSwitchers
{
    public interface IHostnameMappingWriteRepository : IWritableRepository
    {
        void Add(HostnameMapping input);
        Task UpdateAsync(HostnameMapping input);
        Task DeleteAsync(int id);
    }
}