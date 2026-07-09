#nullable enable
using AutoMapper;
using AutoMapper.QueryableExtensions;
using Ericsson.Core.Models.Entities;
using Ericsson.Core.Services.Interfaces.Repository.PlpBoosters;
using Ericsson.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Ericsson.Infrastructure.Repository
{
    public class PlpBoosterReadRepository : IPlpBoosterReadRepository
    {
        private readonly ILogger<PlpBoosterReadRepository> _logger;
        private readonly EriDbContext _dbContext;
        private readonly IMapper _mapper;

        public PlpBoosterReadRepository(
            ILogger<PlpBoosterReadRepository> logger,
            EriDbContext dbContext,
            IMapper mapper)
        {
            this._logger = logger;
            this._dbContext = dbContext;
            _mapper = mapper;
        }

        /// <inheritdoc/>
        public async Task<PaginationOutput<PlpBoosterReadModel>> GetPaginatedResultAsync(GetPlpBoosterPaginationInput input)
        {
            IQueryable<PrioritizedLandingPage> query = _dbContext.PrioritizedLandingPages
                .Where(dbRow =>
                    (input.IsBoosted == null || input.IsBoosted == dbRow.IsBoosted)
                    && (input.IsOutdated == null || input.IsOutdated == dbRow.IsOutdated));
            int totalCount = await query.CountAsync();

            List<PlpBoosterReadModel> rows = new();
            try
            {
                int skip = (input.PageNo - 1) * input.PageSize;
                rows = await query
                    .OrderBy(x => x.ContentId)
                    .Skip(skip)
                    .Take(input.PageSize)
                    .ProjectTo<PlpBoosterReadModel>(_mapper.ConfigurationProvider)
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Couldn't get data from db. Input: {input}.", JsonConvert.SerializeObject(input));
            }

            return new PaginationOutput<PlpBoosterReadModel>
            {
                PageNo = input.PageNo,
                PageSize = input.PageSize,
                Items = rows,
                TotalCount = totalCount,
            };
        }
    }
}
