using AutoMapper;
using Ericsson.Core.Models.Entities;
using Ericsson.Core.Services.Interfaces.CdnSwitchers;
using System;
using System.Threading.Tasks;

namespace Ericsson.Core.Services.Implementations
{
    public sealed class HostnameMappingWriteService : IHostnameMappingWriteService
    {
        private readonly IMapper _mapper;
        private readonly IHostnameMappingWriteRepository _hostnameMappingWriteRepository;
        private readonly IHostnameMappingCacheService _hostnameMappingCacheService;

        public HostnameMappingWriteService(
            IMapper mapper,
            IHostnameMappingWriteRepository hostnameMappingWriteRepository,
            IHostnameMappingCacheService hostnameMappingCacheService)
        {
            this._mapper = mapper;
            this._hostnameMappingWriteRepository = hostnameMappingWriteRepository;
            this._hostnameMappingCacheService = hostnameMappingCacheService;
        }

        public async Task<int> AddAsync(HostnameMappingAddInput input)
        {
            var entity = _mapper.Map<HostnameMapping>(input);
            entity.LastModifiedAtUtc = DateTime.UtcNow;
            _hostnameMappingWriteRepository.Add(entity);
            await _hostnameMappingWriteRepository.SaveChangesAsync();

            await _hostnameMappingCacheService.PurgeAsync();
            return entity.Id;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            await _hostnameMappingWriteRepository.DeleteAsync(id);
            await _hostnameMappingWriteRepository.SaveChangesAsync();

            await _hostnameMappingCacheService.PurgeAsync();
            return true;
        }

        public async Task<bool> UpdateAsync(HostnameMappingUpdateInput input)
        {
            var model = _mapper.Map<HostnameMapping>(input);
            model.LastModifiedAtUtc = DateTime.UtcNow;
            await _hostnameMappingWriteRepository.UpdateAsync(model);
            await _hostnameMappingWriteRepository.SaveChangesAsync();

            await _hostnameMappingCacheService.PurgeAsync();
            return true;
        }
    }
}
