using Ericsson.Core.Models.Entities;
using Ericsson.Core.Models.ViewModels.Entities;
using Ericsson.Core.Services.Interfaces.Repository;
using Ericsson.Infrastructure.Data;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Ericsson.Infrastructure.Repository
{
    /// <summary>
    /// Repository to store cache can be purged in cloudflare cdn
    /// </summary>
    public class CacheToBePurgedRepository : ICacheToBePurgedRepository
    {
        private readonly EriDbContext _context;

        public CacheToBePurgedRepository(EriDbContext db)
        {
            _context = db;
        }

        public void Add(IEnumerable<CacheToBePurgedAddModel> data)
        {
            _context.CacheToBePurgeds.AddRange(data.Select(x => new CacheToBePurged
            {
                ContentUrl = x.ContentUrl,
                ContentId = x.ContentId,
                CultureInfoName = x.CultureInfo?.Name,
                CreatedAtUtc = DateTime.Now.ToUniversalTime(),
            }));
        }

        public void Delete(IEnumerable<long> ids)
        {
            var entities = ids.Select(id => _context.CacheToBePurgeds.Find(id));
            foreach (CacheToBePurged entity in entities)
            {
                _context.CacheToBePurgeds.Remove(entity);
            }
        }

        public async Task DeleteBySqlAsync(DeleteBySqlParams input)
        {
            var entitiesToDelete = _context.CacheToBePurgeds
                .Where(x => x.CreatedAtUtc == null ||
                            (input.CreatedBeforeUtc != null && x.CreatedAtUtc < input.CreatedBeforeUtc));
            
            _context.CacheToBePurgeds.RemoveRange(entitiesToDelete);

            await _context.SaveChangesAsync();
        }

        public async Task<List<CacheToBePurgedReadModel>> GetAsync(GetCacheToBePurgedParams input)
        {
            return (await _context.CacheToBePurgeds.AsAsyncEnumerable()
                    .Where(x => (input.CreatedFromUtc == null || x.CreatedAtUtc >= input.CreatedFromUtc)
                               && (input.CreatedToUtc == null || x.CreatedAtUtc <= input.CreatedToUtc))
                .Select(x => new
                {
                    x.Id,
                    x.ContentId,
                    x.ContentUrl,
                    x.CultureInfoName,
                    x.CreatedAtUtc,
                })
                .ToListAsync())
                .Select(x => new CacheToBePurgedReadModel
                {
                    CreatedDate = x.CreatedAtUtc,
                    Id = x.Id,
                    ContentId = x.ContentId,
                    ContentUrl = x.ContentUrl,
                    CultureInfoName = x.CultureInfoName,
                })
                .ToList();
        }

        public Task SaveChangesAsync()
        {
            return _context.SaveChangesAsync();
        }
    }
}
