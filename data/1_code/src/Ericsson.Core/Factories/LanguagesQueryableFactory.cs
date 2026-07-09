using System;
using System.Collections.Generic;
using System.Linq;
using EPiServer.DataAbstraction;
using EPiServer.ServiceLocation;
using EPiServer.Shell.ObjectEditing;
using Ericsson.Core.Models;
using Microsoft.Extensions.Caching.Memory;

namespace Ericsson.Core.Factories
{
    /// <summary>
    /// A selection factory to return all enable languages for dropdown when using [AutoSuggestSelection] Attribute 
    /// </summary>
    [ServiceConfiguration(typeof(ISelectionQuery))]
    public class LanguagesQueryableFactory : ISelectionQuery
    {
        private readonly ILanguageBranchRepository _languageBranchRepository;
        private readonly IMemoryCache _memoryCache;
        private const string CacheKey = $"__{nameof(LanguagesQueryableFactory)}__cache_key__";

        public LanguagesQueryableFactory(ILanguageBranchRepository languageBranchRepository, IMemoryCache memoryCache)
        {
            _languageBranchRepository = languageBranchRepository;
            _memoryCache = memoryCache;
        }

        public ISelectItem GetItemByValue(string value)
        {
            return GetSelectItems().FirstOrDefault(x => x.ValueString == value);
        }

        public IEnumerable<ISelectItem> GetItems(string query)
        {
            return GetSelectItems().Where(x => x.Text.Contains(query, StringComparison.InvariantCultureIgnoreCase));
        }

        private List<SelectItemString> GetSelectItems()
        {
            if (_memoryCache.TryGetValue(CacheKey, out List<SelectItemString> selectItems))
            {
                return selectItems;
            }

            var list = _languageBranchRepository.ListEnabled()
                .OrderBy(s => s.Culture.Name)
                .Select(s => new SelectItemString
                {
                    Text = s.Name,
                    Value = s.Culture.Name, 
                    ValueString = s.Culture.Name.ToString()
                })
                .ToList();

            _memoryCache.Set(CacheKey, list, TimeSpan.FromMinutes(15));
            return list;
        }

    }
}