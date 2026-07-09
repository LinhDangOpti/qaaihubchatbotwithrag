using System.Collections.Generic;
using System.Threading.Tasks;
using Ericsson.Core.Models.Entities;

namespace Ericsson.Core.Services.Interfaces.Repository;

public interface IRAppRepository
{
    /// <summary>
    /// Get all rApp filters with their filter values, including number of products from the database.
    /// </summary>
    /// <returns></returns>
    Task<List<RAppFilter>> GetAllRAppFiltersAsync();
    
    Task<List<RAppProductFilterValue>> GetRAppFilterValuesByProductCodeAsync(string productCode);
    
    /// <summary>
    /// Get the count of products associated with each RAppFilterValue for a given list of filter value ids.
    /// This is used to determine how many products will be shown when a filter value is selected
    /// </summary>
    /// <returns></returns>
    Task<Dictionary<int, int>> GetRAppFilterValueProductCountsAsync();

    /// <summary>
    /// Get all rApp filter value including associated products
    /// </summary>
    /// <returns></returns>
    Task<List<RAppFilterValue>> GetAllRAppFilterValuesAsync();
    
    Task<RAppFilter> InsertRAppFilterAsync(RAppFilter rAppFilter);
    
    Task<RAppFilter> UpdateRAppFilterAsync(RAppFilter rAppFilter);
    
    Task<RAppFilterValue> InsertRAppFilterValueAsync(RAppFilterValue rAppFilterValue);
    
    Task<RAppProductFilterValue> InsertRAppProductFilterValueAsync(RAppProductFilterValue rAppProductFilterValue);
    
    Task<int> DeleteRAppProductFilterValuesByIdsAsync(List<int> idsToRemove);
    
    Task<int> DeleteRAppProductFilterValuesByProductCodeAsync(string productCode);
    
    Task SaveChangesAsync();
    
    /// <summary>
    /// Delete RApp filters and their values that are not associated with any products.
    /// </summary>
    /// <returns></returns>
    Task DeleteUnusedRAppFiltersAndValuesAsync();
    
    /// <summary>
    /// Clear all RApp related tables: rAppFilter, rAppFilterValue & rAppProductFilterValue.
    /// </summary>
    /// <returns></returns>
    void ResetRAppTables();
}