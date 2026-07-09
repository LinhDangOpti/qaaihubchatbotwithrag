using System.Threading.Tasks;

namespace Ericsson.Core.Services.Interfaces.Repository
{
    public interface IWritableRepository
    {
        Task SaveChangesAsync();
    }
}
