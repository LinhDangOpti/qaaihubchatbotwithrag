using Ericsson.Application.Contracts.Dtos;
using Ericsson.Application.Contracts.rApp;
using Ericsson.Application.Contracts.rApp.Dto;
using Ericsson.Core.Models.Entities;
using Ericsson.Core.Services.Interfaces.Logging;
using Ericsson.Core.Services.Interfaces.Repository;
using Ericsson.Shared;

namespace Ericsson.Application.rApp;

public class RAppService : IRAppService
{
    private readonly IRAppRepository _rAppRepository;
    private readonly IWebsiteLogger _logger;

    public RAppService(IRAppRepository rAppRepository, IWebsiteLogger logger)
    {
        _rAppRepository = rAppRepository;
        _logger = logger;
    }

    public async Task UpsertProductRAppFiltersAsync(string productCode, List<KeyValuePair<string, List<string>>> filters)
    {
        if(string.IsNullOrEmpty(productCode))
            return;

        try
        {
            if(filters == null || !filters.Any())
            {
                await _rAppRepository.DeleteRAppProductFilterValuesByProductCodeAsync(productCode);
                return;
            }

            var existingFiltersInDatabase = await GetAllRAppFiltersIncludingValuesAndProductCount();
            var existingProductFilterValuesInDatabase = await _rAppRepository.GetRAppFilterValuesByProductCodeAsync(productCode);
        
            // Phase 1: Insert missing RAppFilters and RAppFilterValues (no product linking yet)
            foreach (var filter in filters)
            {
                // Check if filter exists, if not, insert new filter
                var existingFilter = existingFiltersInDatabase?.FirstOrDefault(i => i.Name.Equals(filter.Key, StringComparison.OrdinalIgnoreCase));
            
                if (existingFilter == null)
                {
                    existingFilter = new RAppFilter
                    {
                        Name = filter.Key,
                        RAppFilterValues = filter.Value.Select(v => new RAppFilterValue { Value = v }).ToList()
                    };

                    await _rAppRepository.InsertRAppFilterAsync(existingFilter);
                    existingFiltersInDatabase ??= [];
                    existingFiltersInDatabase.Add(existingFilter);
                }
                else
                {
                    foreach (var filterValue in filter.Value)
                    {
                        var existingFilterValue = existingFilter.RAppFilterValues
                            .FirstOrDefault(i => i.Value.Equals(filterValue, StringComparison.OrdinalIgnoreCase));

                        if (existingFilterValue == null)
                        {
                            var newFilterValue = new RAppFilterValue
                            {
                                RAppFilterId = existingFilter.Id,
                                Value = filterValue
                            };
                            
                            await _rAppRepository.InsertRAppFilterValueAsync(newFilterValue);
                            existingFilter.RAppFilterValues.Add(newFilterValue);
                        }
                    }
                }
            }
        
            // EF Core populates all generated IDs back into tracked entities
            await _rAppRepository.SaveChangesAsync();
            
            // Phase 2: Now all IDs are available, link filter values to product
            foreach (var filter in filters)
            {
                var existingFilter = existingFiltersInDatabase.First(i => i.Name.Equals(filter.Key, StringComparison.OrdinalIgnoreCase));
                
                foreach (var filterValue in filter.Value)
                {
                    var existingFilterValue = existingFilter.RAppFilterValues
                        .First(i => i.Value.Equals(filterValue, StringComparison.OrdinalIgnoreCase));

                    var alreadyLinked = existingProductFilterValuesInDatabase?
                        .Any(i => i.RAppFilterValue.Value.Equals(filterValue, StringComparison.OrdinalIgnoreCase));

                    if (alreadyLinked != true)
                    {
                        await _rAppRepository.InsertRAppProductFilterValueAsync(new RAppProductFilterValue
                        {
                            ProductCode = productCode,
                            RAppFilterValueId = existingFilterValue.Id
                        });
                    }
                }
            }
            
            // Commits all product filter value inserts
            await _rAppRepository.SaveChangesAsync();
            
            // Remove product filter values no longer in the current filters
            if (existingProductFilterValuesInDatabase != null && existingProductFilterValuesInDatabase.Any())
            {
                var productFilterValuesToRemove = existingProductFilterValuesInDatabase
                    .Where(i => !filters.Any(f => f.Value.Any(v => v.Equals(i.RAppFilterValue.Value, StringComparison.OrdinalIgnoreCase))))
                    .ToList();
            
                if (productFilterValuesToRemove.Any())
                {
                    await _rAppRepository.DeleteRAppProductFilterValuesByIdsAsync(productFilterValuesToRemove.Select(i => i.Id).ToList());
                }
            }
        }
        catch (Exception ex)
        {
            _logger.Error(ex, $"Unable to update rApp filters for product code: {productCode}");
        }
    }
    
    public async Task<ListResultDto<RAppFilterDto>> GetAllRAppFiltersAsync()
    {
        var filters = await GetAllRAppFiltersIncludingValuesAndProductCount();
        
        var filterDtos = filters.Select(i => new RAppFilterDto
        {
            Id = i.Id,
            Name = i.Name,
            Order = i.Order,
            DisplayName = i.DisplayName,
            Values = i.RAppFilterValues
                .Select(v => new KeyValuePair<string,int>(v.Value, v.TotalProduct))
                .ToList()
        })
        .OrderBy(i => i.Order)
        .ToList();
        
        SortFilterValuesWithEricssonFirst(filterDtos);
        
        return new ListResultDto<RAppFilterDto>(filterDtos);
    }

    public async Task<ListResultDto<RAppFilterDto>> GetFilteredRAppFiltersAsync(List<KeyValuePair<string, List<string>>> filters)
    {
        if (filters == null || !filters.Any())
            return await GetAllRAppFiltersAsync();

        // Load all rApp filter with their values
        var allFilters = await _rAppRepository.GetAllRAppFiltersAsync();

        // Load all rApp filter value with their products
        var allFilterValues = await _rAppRepository.GetAllRAppFilterValuesAsync();
        
        // Map string-based filter selections → filterId : [selected filterValueIds]
        var selectedValueIdsByFilterId = new Dictionary<int, List<int>>();
               
        foreach (var filter in filters)
        {
            var matchingFilter = allFilters.FirstOrDefault(f =>
                f.Name.Equals(filter.Key, StringComparison.OrdinalIgnoreCase));

            if (matchingFilter == null) continue;

            var selectedValueIds = matchingFilter.RAppFilterValues
                .Where(fv => filter.Value.Any(v => v.Equals(fv.Value, StringComparison.OrdinalIgnoreCase)))
                .Select(fv => fv.Id)
                .ToList();

            if (selectedValueIds.Any())
                selectedValueIdsByFilterId[matchingFilter.Id] = selectedValueIds;
        }
        
        // productCode → set of filterValueIds the product is tagged with
        var productToValueIds = allFilterValues
            .Where(fv => fv.RAppProductFilterValues != null)
            .SelectMany(fv => fv.RAppProductFilterValues.Select(pv => new { pv.ProductCode, FilterValueId = fv.Id }))
            .GroupBy(x => x.ProductCode)
            .ToDictionary(g => g.Key, g => g.Select(x => x.FilterValueId).ToHashSet());
        
        
        // filterValueId → set of productCodes that have this value
        var valueToProducts = allFilterValues.ToDictionary(
            fv => fv.Id,
            fv => fv.RAppProductFilterValues?.Select(pv => pv.ProductCode).ToHashSet() ?? []);
        
        
        // For each filter value V in group G:
        //   count products with V that also match at least one selected value
        //   from every OTHER selected group (AND across groups, OR within group)
        var filterDtos = allFilters.Select(f => new RAppFilterDto
        {
            Id = f.Id,
            Name = f.Name,
            Order = f.Order,
            DisplayName = f.DisplayName,
            Values = f.RAppFilterValues.Select(v =>
            {
                if (!valueToProducts.TryGetValue(v.Id, out var productsWithValue) || productsWithValue.Count == 0)
                    return new KeyValuePair<string, int>(v.Value, 0);

                IEnumerable<string> eligible = productsWithValue;

                foreach (var (filterId, selectedIds) in selectedValueIdsByFilterId)
                {
                    if (filterId == f.Id) continue; // OR within same group — skip own group

                    eligible = eligible.Where(p =>
                        productToValueIds.TryGetValue(p, out var pVals) &&
                        selectedIds.Any(id => pVals.Contains(id)));
                }

                return new KeyValuePair<string, int>(v.Value, eligible.Count());
            }).ToList()
        }).ToList();
        
        SortFilterValuesWithEricssonFirst(filterDtos);
        
        return new ListResultDto<RAppFilterDto>(filterDtos);
    }
    
    public async Task<RAppFilterDto> UpdateRAppFilterAsync(UpdateRAppFilterDto updateRAppFilterDto)
    {
        if (updateRAppFilterDto == null)
            return null;

        var result = await _rAppRepository.UpdateRAppFilterAsync(new RAppFilter
        {
            Id = updateRAppFilterDto.Id,
            Order = updateRAppFilterDto.Order,
            DisplayName = updateRAppFilterDto.DisplayName
        });

        await _rAppRepository.SaveChangesAsync();
        
        if (result == null)
            return null;
        
        return new RAppFilterDto 
        {
            Id = result.Id,
            Name = result.Name,
            Order = result.Order,
            DisplayName = result.DisplayName,
        };
    }
    
    public async Task DeleteUnusedRAppFiltersAndValuesAsync()
    {
        await _rAppRepository.DeleteUnusedRAppFiltersAndValuesAsync();
    }
    
    public void ResetRAppProductsImport()
    {
        _rAppRepository.ResetRAppTables();
    }

    #region Private Methods

    private async Task<List<RAppFilter>> GetAllRAppFiltersIncludingValuesAndProductCount()
    {
        var filters = await _rAppRepository.GetAllRAppFiltersAsync();
        var productCounts = await _rAppRepository.GetRAppFilterValueProductCountsAsync();
        
        foreach (var value in filters.SelectMany(f => f.RAppFilterValues))
        {
            if (productCounts.TryGetValue(value.Id, out var count))
                value.TotalProduct = count;
        }
        
        return filters;
    }

    /// <summary>
    /// Sort the filter values to have Ericsson appear first, then the rest in alphabetical order.
    /// </summary>
    /// <param name="filters"></param>
    private void SortFilterValuesWithEricssonFirst(List<RAppFilterDto> filters)
    {
        foreach (var rAppFilterDto in filters)
        {
            if (!rAppFilterDto.Values.Any(i =>
                    i.Key.Equals(Constants.EricssonCompanyName, StringComparison.OrdinalIgnoreCase))) continue;
        
            rAppFilterDto.Values = rAppFilterDto.Values
                .OrderByDescending(v => v.Key.Equals(Constants.EricssonCompanyName, StringComparison.OrdinalIgnoreCase))
                .ThenBy(v => v.Key, StringComparer.OrdinalIgnoreCase)
                .ToList();
        }
    }
    
    #endregion
}