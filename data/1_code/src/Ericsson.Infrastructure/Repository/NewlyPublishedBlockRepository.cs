using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Ericsson.Core.Models.Entities;
using Ericsson.Core.Models.ViewModels.Entities;
using Ericsson.Core.Services.Interfaces.Repository;
using Ericsson.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Ericsson.Infrastructure.Repository
{
    public class NewlyPublishedBlockRepository : INewlyPublishedBlockRepository
    {
        private readonly EriDbContext _context;

        public NewlyPublishedBlockRepository(EriDbContext db)
        {
            _context = db;
        }

        public async Task AddIfNotExistAsync(NewlyPublishedBlockAddModel data)
        {
            if (!await _context
                .NewlyPublishedBlocks.AsAsyncEnumerable()
                .Where(x => x.ContentId == data.ContentId && x.CultureInfoName == data.CultureInfo.Name)
                .AnyAsync())
            {
                _context.NewlyPublishedBlocks.Add(new NewlyPublishedBlock
                {
                    ContentId = data.ContentId,
                    CultureInfoName = data.CultureInfo?.Name,
                    CreatedAtUtc = DateTime.Now.ToUniversalTime(),
                });
            }
        }

        public void Delete(IEnumerable<long> ids)
        {
            var entities = ids.Select(id => _context.NewlyPublishedBlocks.Find(id));
            foreach (NewlyPublishedBlock entity in entities)
            {
                _context.NewlyPublishedBlocks.Remove(entity);
            }
        }

        public Task<List<NewlyPublishedBlockReadModel>> GetAsync(NewlyPublishedBlockGetAsyncParams input)
        {
            return _context.NewlyPublishedBlocks.AsQueryable()
                .Where(x => input.CreatedFromUtc == null || x.CreatedAtUtc >= input.CreatedFromUtc)
                .Select(x => new NewlyPublishedBlockReadModel
                {
                    Id = x.Id,
                    ContentId = x.ContentId,
                    CultureInfoName = x.CultureInfoName,
                })
                .ToListAsync();
        }

        public Task SaveChangesAsync()
        {
            return _context.SaveChangesAsync();
        }
    }
}
