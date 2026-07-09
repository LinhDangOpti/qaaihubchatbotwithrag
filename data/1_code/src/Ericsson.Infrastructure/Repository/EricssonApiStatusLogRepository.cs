using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Ericsson.Core.Models.Entities;
using Ericsson.Core.Services.Interfaces.Repository;
using Ericsson.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;

namespace Ericsson.Infrastructure.Repository;

public class EricssonApiStatusLogRepository : IEricssonApiStatusLogRepository
{
    private readonly EriDbContext _context;

    public EricssonApiStatusLogRepository(EriDbContext context)
    {
        _context = context;
    }

    public async Task<List<EricssonApiStatusLog>> GetAllAsync()
    {
        var results = await _context.EricssonApiStatusLogs
            .GroupBy(l => l.ServiceName)
            .Select(g => g
                .OrderByDescending(l => l.CheckedAt)
                .FirstOrDefault())
            .ToListAsync();
        
        return results;
    }

    public async Task<EricssonApiStatusLog> WriteAsync(EricssonApiStatusLog log)
    {
        if (log == null)
        {
            throw new ArgumentNullException(nameof(log), "Log cannot be null");
        }
        
        var existingServiceLog = await _context.EricssonApiStatusLogs.FirstOrDefaultAsync(i =>
            i.ServiceName.Equals(log.ServiceName));

        if (existingServiceLog != null)
        {
            existingServiceLog.Status = log.Status;
            existingServiceLog.ErrorMessage = log.ErrorMessage;
            existingServiceLog.CheckedAt = log.CheckedAt;

            await SaveChangesAsync();
            return existingServiceLog;
        }

        var result = await _context.EricssonApiStatusLogs.AddAsync(log);
        await SaveChangesAsync();
        return result.Entity;
    }
    
    public async Task SaveChangesAsync()
    {
        await _context.SaveChangesAsync();
    }
}