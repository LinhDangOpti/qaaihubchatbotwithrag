using System.Threading.Tasks;

namespace Ericsson.Core.Services.Interfaces.Repository.PlpBoosters
{
    /// <summary>
    /// Get data from table eri.PrioritizedLandingPage. See <see cref="Models.Entities.PrioritizedLandingPage"/>.
    /// </summary>
    public interface IPlpBoosterReadRepository
    {
        /// <summary>
        /// Get prioritized landing page as paginated list.
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        Task<PaginationOutput<PlpBoosterReadModel>> GetPaginatedResultAsync(GetPlpBoosterPaginationInput input);
    }
}
