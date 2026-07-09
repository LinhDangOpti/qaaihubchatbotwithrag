using Ericsson.Core.Services.Interfaces.CdnSwitchers;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Ericsson.Core.Services.Implementations
{
    public sealed class HostnameMappingReadService : IHostnameMappingReadService
    {
        private readonly IHostnameMappingReadRepository _hostnameMappingReadRepository;
        private readonly IHostnameMappingCacheService _hostnameMappingCacheService;

        public HostnameMappingReadService(
            IHostnameMappingReadRepository hostnameMappingReadRepository,
            IHostnameMappingCacheService hostnameMappingCacheService)
        {
            this._hostnameMappingReadRepository = hostnameMappingReadRepository;
            this._hostnameMappingCacheService = hostnameMappingCacheService;
        }

        public async Task<List<HostnameMappingReadModel>> GetAllMappingAsync()
        {
            List<HostnameMappingReadModel> dataFromCache = await _hostnameMappingCacheService.GetAllAsync();
            if (dataFromCache != null)
            {
                return dataFromCache;
            }

            List<HostnameMappingReadModel> dataFromDb = await _hostnameMappingReadRepository.GetAllMappingAsync();
            await _hostnameMappingCacheService.SetAsync(dataFromDb);
            return dataFromDb;
        }

        public async Task<HostnameMappingReadModel> GetMappingAsync(string fromHost)
        {
            return (await this.GetAllMappingAsync()).FirstOrDefault(x => x.FromHost == fromHost);
        }

        public async Task<HostnameMappingReadModel> GetMappingAsync(int id)
        {
            return (await this.GetAllMappingAsync()).FirstOrDefault(x => x.Id == id);
        }
    }
}
