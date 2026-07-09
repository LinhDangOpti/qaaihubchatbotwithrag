using Ericsson.Core.Services.Interfaces.Caching;
using Ericsson.Core.Services.Interfaces.Repository;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Ericsson.Core.Models.ViewModels.Entities;

namespace Ericsson.Core.Services.Implementations.Caching
{
    /// <summary>
    /// Service for custom Ericsson cache repository
    /// </summary>
    public class CacheToBePurgedService : ICacheToBePurgedService
    {
        private readonly ICacheToBePurgedRepository _repository;

        public CacheToBePurgedService(ICacheToBePurgedRepository repository)
        {
            _repository = repository;
        }

        public Task AddAsync(IEnumerable<CacheToBePurgedAddModel> data)
        {
            _repository.Add(data);
            return _repository.SaveChangesAsync();
        }

        public Task DeleteAsync(IEnumerable<long> ids)
        {
            _repository.Delete(ids);
            return _repository.SaveChangesAsync();
        }

        public Task DeleteOutdatedRecordsAsync()
        {
            return _repository.DeleteBySqlAsync(new DeleteBySqlParams
            {
                CreatedBeforeUtc = DateTime.UtcNow.AddHours(-24),
            });
        }

        public Task<List<CacheToBePurgedReadModel>> GetAsync(GetCacheToBePurgedParams input)
        {
            return _repository.GetAsync(input);
        }
    }
}
