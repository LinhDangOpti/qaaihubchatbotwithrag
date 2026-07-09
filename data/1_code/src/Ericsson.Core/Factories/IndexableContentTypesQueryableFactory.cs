using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using EPiServer.Construction;
using EPiServer.Core;
using EPiServer.DataAbstraction;
using EPiServer.Framework.Localization;
using EPiServer.ServiceLocation;
using EPiServer.Shell.ObjectEditing;
using Ericsson.Core.Models;
using Ericsson.Core.Models.Blocks;
using Ericsson.Core.Models.Interfaces;
using Ericsson.Core.Models.Pages.Abstractions;
using Ericsson.Core.Services.Interfaces.Logging;
using Microsoft.Extensions.Caching.Memory;
using Qbank.Connector.EpiCore.Extend.Models;

namespace Ericsson.Core.Factories
{
    /// <summary>
    /// A selection to return all the indexable content type in site
    /// through should index convention
    /// </summary>
    [ServiceConfiguration(typeof(ISelectionQuery))]
    public class IndexableContentTypesQueryableFactory : ISelectionQuery
    {
        private readonly IContentTypeRepository _contentTypeRepository;
        private readonly IMemoryCache _memoryCache;
        private readonly IWebsiteLogger _websiteLogger;
        private readonly LocalizationService _localizationService;
        private readonly IContentFactory _contentFactory;
        private const string CacheKey = $"__{nameof(IndexableContentTypesQueryableFactory)}__cache_key__";

        public IndexableContentTypesQueryableFactory(IContentTypeRepository contentTypeRepository,
            IMemoryCache memoryCache, IWebsiteLogger websiteLogger, LocalizationService localizationService,
            IContentFactory contentFactory)
        {
            _contentTypeRepository = contentTypeRepository;
            _memoryCache = memoryCache;
            _websiteLogger = websiteLogger;
            _localizationService = localizationService;
            _contentFactory = contentFactory;
        }

        public virtual ISelectItem GetItemByValue(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                return null;
            }

            return GetSelectItems().FirstOrDefault(x => x.ValueString == HttpUtility.UrlDecode(value));
        }

        public virtual IEnumerable<ISelectItem> GetItems(string query)
        {
            return GetSelectItems().Where(x => x.Text.Contains(query, StringComparison.InvariantCultureIgnoreCase));
        }

        protected List<SelectItemString> GetSelectItems()
        {
            if (_memoryCache.TryGetValue(CacheKey, out List<SelectItemString> selectItems))
            {
                return selectItems;
            }

            var allowedBaseTypes = new List<Type>
            {
                typeof(SiteBlockData),
                typeof(MediaData),
                typeof(SitePageData)
            };

            var disallowedTypes = new List<Type>()
            {
                typeof(ImageData),
                typeof(QBankMedia)
            };
            var contentTypes = _contentTypeRepository.List()
                .Where(s => s.ModelType != null)
                .Where(s => allowedBaseTypes.Any(allowedType => s.ModelType.IsAssignableTo(allowedType)))
                .Where(s => disallowedTypes.All(ignoreType => !s.ModelType.IsAssignableTo(ignoreType)))
                .Where(s =>
                {
                    try
                    {
                        var tempContent = _contentFactory.CreateContent(s);
                        if (tempContent is not ContentData contentData)
                        {
                            return false;
                        }

                        contentData.SetDefaultValues(s);
                        return (contentData as IIndexingDisable)?.IndexingDisabled != true;
                    }
                    catch (Exception e)
                    {
                        _websiteLogger.Error(e, $"Content type {s.ModelType.Name} has error");
                        return false;
                    }
                }).ToList();
            var list = new List<SelectItemString>();
            var baseTypesDictionary = new Dictionary<Type, List<ContentType>>();
            foreach (var contentType in contentTypes)
            {
                var localizeName = _localizationService.GetString($"/contenttypes/{contentType.Name}/name");
                var typeValue = GetTypeValue(contentType.ModelType);
                list.Add(new IndexTypeModel()
                {
                    Value = typeValue,
                    ValueString = typeValue,
                    Text = string.IsNullOrEmpty(localizeName) ? contentType.ModelType.Name : localizeName
                });

                var baseTypes = GetAllBaseTypesAndInterfaces(contentType.ModelType).ToList();
                foreach (var baseType in baseTypes)
                {
                    if (baseTypesDictionary.TryGetValue(baseType, out var types))
                    {
                        types.Add(contentType);
                    }
                    else
                    {
                        baseTypesDictionary[baseType] = [contentType];
                    }
                }
            }

            foreach (var baseType in baseTypesDictionary.Keys.OrderBy(s => s.FullName)
                         .Where(s => s.FullName!.Contains(Global.CompanyName)))
            {
                var inheritedContentTypes = baseTypesDictionary[baseType].OrderBy(s => s.LocalizedName).ToList();
                var inheritedContentTypesString = inheritedContentTypes.Select(s => s.LocalizedName).ToList();
                var limit = 5;
                var name =
                    $"~BaseType - {baseType.Name} (applied to {inheritedContentTypes.Count} type(s)) - {string.Join(", ", inheritedContentTypesString.Take(limit))} {(inheritedContentTypesString.Count > limit ? "..." : string.Empty)}";
                var typeValue = GetTypeValue(baseType);
                list.Add(new IndexTypeModel()
                {
                    Value = typeValue,
                    ValueString = typeValue,
                    Text = name,
                    InheritedContentTypes = inheritedContentTypes
                });
            }

            _memoryCache.Set(CacheKey, list, TimeSpan.FromMinutes(15));
            return list;
        }

        public class IndexTypeModel : SelectItemString
        {
            public bool IsBaseType { get; set; }

            public List<ContentType> InheritedContentTypes { get; set; } = [];
        }

        private string GetTypeValue(Type type)
        {
            return $"{type.FullName}, {type.Assembly.GetName().Name}";
        }

        private static IEnumerable<Type> GetAllBaseTypesAndInterfaces(Type type)
        {
            var result = new HashSet<Type>();

            var current = type.BaseType;
            while (current != null)
            {
                result.Add(current);
                current = current.BaseType;
            }

            foreach (var @interface in type.GetInterfaces())
            {
                result.Add(@interface);
            }

            return result;
        }
    }
}