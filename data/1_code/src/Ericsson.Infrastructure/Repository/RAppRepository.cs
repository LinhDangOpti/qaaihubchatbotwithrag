using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Ericsson.Core.Models.Entities;
using Ericsson.Core.Services.Interfaces.Repository;
using Ericsson.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Ericsson.Infrastructure.Repository;

public class RAppRepository : IRAppRepository
{
    private readonly EriDbContext _context;

    public RAppRepository(EriDbContext context)
    {
        _context = context;
    }

    public async Task<List<RAppFilter>> GetAllRAppFiltersAsync()
    {
        return await _context.RAppFilter
            .Include(i => i.RAppFilterValues)
            .ToListAsync();
    }

    public async Task<List<RAppProductFilterValue>> GetRAppFilterValuesByProductCodeAsync(string productCode)
    {
        var items = await _context.RAppProductFilterValue
            .Include(i => i.RAppFilterValue)
            .Where(i => i.ProductCode == productCode)
            .AsNoTracking()
            .ToListAsync();
        
        return items;
    }

    public async Task<Dictionary<int, int>> GetRAppFilterValueProductCountsAsync()
    {
        return await _context.RAppProductFilterValue
            .GroupBy(pfv => pfv.RAppFilterValueId)
            .Select(g => new { FilterValueId = g.Key, ProductCount = g.Count() })
            .ToDictionaryAsync(k => k.FilterValueId, v => v.ProductCount);
    }

    public async Task<List<RAppFilterValue>> GetAllRAppFilterValuesAsync()
    {
        return await _context.RAppFilterValue
            .Include(i => i.RAppProductFilterValues)
            .AsNoTracking()
            .ToListAsync();
    }

    public async Task<RAppFilter> InsertRAppFilterAsync(RAppFilter rAppFilter)
    {
        var insertedItem = await _context.RAppFilter.AddAsync(rAppFilter);
        
        return insertedItem.Entity;
    }

    public async Task<RAppFilter> UpdateRAppFilterAsync(RAppFilter rAppFilter)
    {
        var existingItem = await _context.RAppFilter.FirstOrDefaultAsync(i => i.Id == rAppFilter.Id);

        if (existingItem == null) return null;

        existingItem.Order = rAppFilter.Order;
        existingItem.DisplayName = rAppFilter.DisplayName;

        return existingItem;
    }

    public async Task<RAppFilterValue> InsertRAppFilterValueAsync(RAppFilterValue rAppFilterValue)
    {
        var insertedItem = await _context.RAppFilterValue.AddAsync(rAppFilterValue);
        
        await _context.SaveChangesAsync();
        
        return insertedItem.Entity;
    }
    
    public async Task<RAppProductFilterValue> InsertRAppProductFilterValueAsync(RAppProductFilterValue rAppProductFilterValue)
    {
        var insertedItem = await _context.RAppProductFilterValue.AddAsync(rAppProductFilterValue);
        
        await _context.SaveChangesAsync();
        
        return insertedItem.Entity;
    }
    
    public async Task<int> DeleteRAppProductFilterValuesByIdsAsync(List<int> idsToRemove)
    {
        return await _context.RAppProductFilterValue
            .Where(i => idsToRemove.Contains(i.Id))
            .ExecuteDeleteAsync();
    }

    public async Task<int> DeleteRAppProductFilterValuesByProductCodeAsync(string productCode)
    {
        return await _context.RAppProductFilterValue
            .Where(i => i.ProductCode == productCode)
            .ExecuteDeleteAsync();
    }

    public async Task DeleteUnusedRAppFiltersAndValuesAsync()
    {
        // Clear the change tracker to avoid tracking issues
        _context.ChangeTracker.Clear();
        
        
        // Get filter value IDs that have no associated products
        var usedFilterValueIds = await _context.RAppProductFilterValue
            .Select(pfv => pfv.RAppFilterValueId)
            .Distinct()
            .ToListAsync();
        
        await _context.RAppFilterValue
            .Where(v => !usedFilterValueIds.Contains(v.Id))
            .ExecuteDeleteAsync();
        
        // Now remove filters that have no associated filter values
        await _context.RAppFilter
            .Include(i => i.RAppFilterValues)
            .Where(f => f.RAppFilterValues == null || !f.RAppFilterValues.Any())
            .ExecuteDeleteAsync();
    }

    public void ResetRAppTables()
    {
        _context.Database.ExecuteSqlRaw("EXEC Ericsson_RAppResetTables");
    }

    public async Task SaveChangesAsync()
    {
        await _context.SaveChangesAsync();
    }
}