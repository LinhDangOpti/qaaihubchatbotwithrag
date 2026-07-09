using Ericsson.Application.Contracts.Dtos;
using Ericsson.Application.Contracts.rApp.Dto;

namespace Ericsson.Application.Contracts.rApp;

public interface IRAppService
{
    /// <summary>
    /// Insert or Update RApp Filters for a product
    /// </summary>
    /// <param name="productCode"></param>
    /// <param name="filters">Current rApp properties. ex: [{"Company", ["Company1", "Company2"]}, {"Category", ["Category1", "Category2"]}]</param>
    /// <returns></returns>
    Task UpsertProductRAppFiltersAsync(string productCode, List<KeyValuePair<string, List<string>>> filters);
    
    /// <summary>
    /// Get all rApp Filters including total count of products associated with each filter value
    /// </summary>
    /// <returns></returns>
    Task<ListResultDto<RAppFilterDto>> GetAllRAppFiltersAsync();

    /// <summary>
    /// Get all rApp Filters with product counts scoped to the products that match the provided
    /// selected filters (AND across filter groups, OR within each group).
    /// Falls back to unfiltered counts when <paramref name="filters"/> is null or empty.
    /// </summary>
    /// <param name="filters">Currently selected filters from the UI, e.g. [{"Company", ["Ericsson"]}, {"Category", ["NwDep"]}]</param>
    Task<ListResultDto<RAppFilterDto>> GetFilteredRAppFiltersAsync(List<KeyValuePair<string, List<string>>> filters);
    
    /// <summary>
    /// Update order and display name of an rApp filter
    /// </summary>
    /// <param name="updateRAppFilterDto"></param>
    /// <returns></returns>
    Task<RAppFilterDto> UpdateRAppFilterAsync(UpdateRAppFilterDto updateRAppFilterDto);
    
    /// <summary>
    /// Delete RApp filters and their values that are not associated with any products.
    /// </summary>
    /// <returns></returns>
    Task DeleteUnusedRAppFiltersAndValuesAsync();
    
    /// <summary>
    /// Clear all rApp related tables to force a full re-import of rApp products and filters on next import run. This is needed when there are breaking changes to the rApp filter structure or when the data is corrupted and needs to be re-imported from scratch.
    /// </summary>
    void ResetRAppProductsImport();
}