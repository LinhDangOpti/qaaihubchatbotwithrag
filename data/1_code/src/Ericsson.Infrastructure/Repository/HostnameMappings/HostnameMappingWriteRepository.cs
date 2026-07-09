using AutoMapper;
using Ericsson.Core.Models.Entities;
using Ericsson.Core.Services.Interfaces.CdnSwitchers;
using Ericsson.Infrastructure.Data;
using System.Threading.Tasks;

namespace Ericsson.Infrastructure.Repository.HostnameMappings
{
    /// <summary>
    /// Default implementation for ICustomerRepository (provide access to Ebiz customer's stored information like selected market &amp; portal Id). This class also provide an in-memory caching mechanism for the customer's data.
    /// </summary>
    public class HostnameMappingWriteRepository : IHostnameMappingWriteRepository
    {
        private readonly EriDbContext _dbContext;
        private readonly IMapper _mapper;

        public HostnameMappingWriteRepository(
            EriDbContext dbContext,
            IMapper mapper)
        {
            _dbContext = dbContext;
            this._mapper = mapper;
        }

        public void Add(HostnameMapping input)
        {
            _dbContext.HostnameMappings.Add(input);
        }

        public async Task DeleteAsync(int id)
        {
            HostnameMapping entity = await _dbContext.HostnameMappings.FindAsync(id);
            if (entity != null)
            {
                _dbContext.Remove(entity);
            }
        }

        public Task SaveChangesAsync()
        {
            return _dbContext.SaveChangesAsync();
        }

        public async Task UpdateAsync(HostnameMapping input)
        {
            HostnameMapping entity = await _dbContext.HostnameMappings.FindAsync(input.Id);
            if (entity != null)
            {
                _mapper.Map(input, entity);
                _dbContext.Update(entity);
            }
        }
    }
}
