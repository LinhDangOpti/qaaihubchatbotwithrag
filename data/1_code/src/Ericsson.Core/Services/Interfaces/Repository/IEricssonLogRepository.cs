using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Ericsson.Core.Models.Entities;

namespace Ericsson.Core.Services.Interfaces.Repository;

public interface IEricssonLogRepository : IWritableRepository
{
    Task<List<EricssonLog>> GetAllAsync();

    Task<List<EricssonLog>> Get(DateTime? from = null, DateTime? to = null);
    
    Task<EricssonLog> AddAsync(EricssonLog log);

    int DeleteList(long[] ids);
}