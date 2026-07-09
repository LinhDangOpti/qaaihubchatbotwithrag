using AutoMapper;
using AutoMapper.QueryableExtensions;
using Ericsson.Core.Services.Interfaces.CdnSwitchers;
using Ericsson.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Ericsson.Infrastructure.Repository.HostnameMappings
{
    /// <summary>
    /// Default implementation for ICustomerRepository (provide access to Ebiz customer's stored information like selected market &amp; portal Id). This class also provide an in-memory caching mechanism for the customer's data.
    /// </summary>
    public class HostnameMappingReadRepository : IHostnameMappingReadRepository
    {
        private readonly EriDbContext _dbContext;
        private readonly IMapper _mapper;

        public HostnameMappingReadRepository(
            EriDbContext dbContext,
            IMapper mapper)
        {
            _dbContext = dbContext;
            _mapper = mapper;
        }

        public async Task<List<HostnameMappingReadModel>> GetAllMappingAsync()
        {
            List<HostnameMappingReadModel> dataFromDb = await _dbContext.HostnameMappings
                .ProjectTo<HostnameMappingReadModel>(_mapper.ConfigurationProvider)
                .ToListAsync();

            return dataFromDb;
        }
    }
}
