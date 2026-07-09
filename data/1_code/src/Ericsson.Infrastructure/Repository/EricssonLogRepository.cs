using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Ericsson.Application.Contracts.DatabaseExecutor;
using Ericsson.Core.Models.Entities;
using Ericsson.Core.Services.Interfaces.Repository;
using Ericsson.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Ericsson.Infrastructure.Repository;

public class EricssonLogRepository : IEricssonLogRepository
{
    private readonly EriDbContext _context;
    private readonly IDatabaseExecutorService _databaseExecutorService;

    public EricssonLogRepository(
        EriDbContext context, 
        IDatabaseExecutorService databaseExecutorService)
    {
        _context = context;
        _databaseExecutorService = databaseExecutorService;
    }

    public async Task<List<EricssonLog>> GetAllAsync()
    {
        return await _context.EricssonLogs.ToListAsync();
    }

    public Task<List<EricssonLog>> Get(DateTime? from = null, DateTime? to = null)
    {
        var query = _context.EricssonLogs.AsQueryable();

        if (from != null && from.Value != DateTime.MinValue)
        {
            var fromUtcTime = from.Value.ToUniversalTime();

            query = query.Where(i => i.CreatedAtUtc >= fromUtcTime);
        }

        if (to != null && to.Value != DateTime.MinValue)
        {
            var toUtc = to.Value.ToUniversalTime();
            
            query = query.Where(i => i.CreatedAtUtc <= toUtc);
        }

        return query.ToListAsync();
    }

    public async Task<EricssonLog> AddAsync(EricssonLog log)
    {
        log.CreatedAtUtc = DateTime.Now.ToUniversalTime();
        
        var result = await _context.EricssonLogs.AddAsync(log);

        return result.Entity;
    }

    public int DeleteList(long[] ids)
    {
        if (ids?.Any() != true) return 0;
        
        var rowAffected = _databaseExecutorService.DeleteEricssonLog(ids);
        
        return rowAffected;
    }

    public async Task SaveChangesAsync()
    {
        await _context.SaveChangesAsync();
    }
}