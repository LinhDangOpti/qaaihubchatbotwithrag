using EPiServer.Core;
using EPiServer.DataAbstraction;
using EPiServer.ServiceLocation;
using EPiServer.Web;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using EPiServer.Framework.Cache;
using EPiServer.SpecializedProperties;
using Ericsson.Application.Contracts.DatabaseExecutor;
using Ericsson.Application.Contracts.DatabaseExecutor.LinkStatus;
using Ericsson.Application.Contracts.Dtos;
using Ericsson.Core;
using Ericsson.Website.Reports.LinkStatus.Models;

namespace Ericsson.Website.Reports.LinkStatus.Helpers
{
    [ServiceConfiguration]
    public class CustomContentSoftLinkDb
    {
        private readonly IPermanentLinkMapper _permanentLinkMapper;
        private readonly ILanguageBranchRepository _languageBranchRepository;
        private readonly IPropertyDefinitionRepository _propertyDefinitionRepository;
        private readonly IContentTypeRepository _contentTypeRepository;
        private readonly IPropertyDefinitionTypeRepository _propertyDefinitionTypeRepository;
        private readonly ISynchronizedObjectInstanceCache _synchronizedObjectInstanceCache;
        private readonly IDatabaseExecutorService _databaseExecutorService;

        public CustomContentSoftLinkDb(
            IPermanentLinkMapper permanentLinkMapper,
            ILanguageBranchRepository languageBranchRepository,
            IPropertyDefinitionRepository propertyDefinitionRepository,
            IContentTypeRepository contentTypeRepository,
            IPropertyDefinitionTypeRepository propertyDefinitionTypeRepository,
            ISynchronizedObjectInstanceCache synchronizedObjectInstanceCache, 
            IDatabaseExecutorService databaseExecutorService)
        {
            _permanentLinkMapper = permanentLinkMapper;
            _languageBranchRepository = languageBranchRepository;
            _propertyDefinitionRepository = propertyDefinitionRepository;
            _contentTypeRepository = contentTypeRepository;
            _propertyDefinitionTypeRepository = propertyDefinitionTypeRepository;
            _synchronizedObjectInstanceCache = synchronizedObjectInstanceCache;
            _databaseExecutorService = databaseExecutorService;
        }
        /// <summary>
        /// </summary>
        /// <param name="skipCount"></param>
        /// <param name="maxResults"></param>
        /// <returns></returns>
        public LinkStatusPageResult GetRecycleBrokenLinks(int skipCount, int maxResults)
        {
            var pagedResult = _databaseExecutorService.GetRecycleBrokenLinks(GetExcludedPropertyIds(), skipCount, maxResults);

            var data = ReadSoftLinks(pagedResult, _permanentLinkMapper, _languageBranchRepository);
            
            data.Offset = skipCount;
            data.Limit = maxResults;
            return data;
        }

        /// <summary>
        /// Provide custom query to tblContentSoftLinks with column filters.
        /// </summary>
        /// <param name="root"></param>
        /// <param name="searchText"></param>
        /// <param name="httpStatusCode"></param>
        /// <param name="brokenSinceStartDate"></param>
        /// <param name="brokenSinceEndDate"></param>
        /// <param name="lastCheckedStartDate"></param>
        /// <param name="lastCheckedEndDate"></param>
        /// <param name="skipCount"></param>
        /// <param name="maxResults"></param>
        /// <returns></returns>
        public LinkStatusPageResult GetBrokenLinks(
            ContentReference root,
            string searchText,
            string httpStatusCode,
            DateTime? brokenSinceStartDate, DateTime? brokenSinceEndDate,
            DateTime? lastCheckedStartDate, DateTime? lastCheckedEndDate,
            int skipCount,
            int maxResults)
        {

            //var excludeIdsCondition = ExcludeIdsClause();

            var filterDto = new BrokenLinkListFilterDto()
            {
                RootPageId = root.ID,
                SearchText = searchText,
                HttpStatusCode = httpStatusCode,
                BrokenSinceStartDate = brokenSinceStartDate,
                BrokenSinceEndDate = brokenSinceEndDate,
                LastCheckedStartDate = lastCheckedStartDate,
                LastCheckedEndDate = lastCheckedEndDate,
                ExcludedPropertyIds = GetExcludedPropertyIds(),
                SkipCount = skipCount,
                MaxResultCount = maxResults,
            };
            
            var pagedResult = _databaseExecutorService.GetBrokenLinks(filterDto);
            
            var data = ReadSoftLinks(pagedResult, _permanentLinkMapper, _languageBranchRepository);
            
           data.Offset = skipCount;
           data.Limit = maxResults;
           return data;
        }

        public List<ContentModel> GetContentRefForBrokenLink(string brokenLink, string rootPageId)
        {
            var languageDictionary = _languageBranchRepository
                .ListEnabled()
                .ToDictionary(lang => lang.ID, lang => lang.Culture.Name);

            var results = _databaseExecutorService.GetContentReferencesForBrokenLinks(brokenLink, int.Parse(rootPageId));

            var contentModels = results
                .Select(item => 
                    new ContentModel
                    {
                        ContentId = new ContentReference(item.OwnerContentId), 
                        ContentLanguage = languageDictionary[item.OwnerLanguageId]
                    }).ToList();

            return contentModels;
        }

        public List<int> GetExcludedPropertyIds()
        {
            const string cacheKey = "CustomContentSoftLinkDb_ExcludeProperties";

            // Check cache for exclude property list
            if (_synchronizedObjectInstanceCache.TryGet<List<int>>(cacheKey, ReadStrategy.Immediate,
                out var result))
            {
                return result;
            }
            var excludedPropertyIds = new List<int>();
            var contentTypes = _contentTypeRepository.List();
            var propertyDefinitionTypes = _propertyDefinitionTypeRepository.List();
            var excludedTypes = propertyDefinitionTypes
                .Where(x => x.DefinitionType.IsAssignableTo(typeof(PropertyContentArea)) ||
                            x.DefinitionType.IsAssignableTo(
                                typeof(PropertyContentReferenceList))).Select(x => x.ID).ToList();

            foreach (var contentType in contentTypes)
            {
                // Get all property definitions for this content type
                var propertyDefinitions = _propertyDefinitionRepository.List(contentType.ID);
                foreach (var propertyDefinition in propertyDefinitions)
                {
                    if (!excludedTypes.Contains(propertyDefinition.Type.ID)) continue;
                    // Check if list content ref is under Tags group
                    if (propertyDefinition.Type.DefinitionType.IsAssignableTo(typeof(PropertyContentReferenceList)))
                    {
                        if (propertyDefinition.Tab.Name == Global.TabGroupNames.Tags)
                        {
                            excludedPropertyIds.Add(propertyDefinition.ID);
                        }
                    }
                    else
                    {
                        // Content area property
                        excludedPropertyIds.Add(propertyDefinition.ID);
                    }
                }
            }

            // Add exclude property list into cache
            _synchronizedObjectInstanceCache.Insert(cacheKey, excludedPropertyIds,
                new CacheEvictionPolicy(TimeSpan.FromDays(30), CacheTimeoutType.Absolute));

            return excludedPropertyIds;
        }

        private LinkStatusPageResult ReadSoftLinks(
            PagedResultDto<SoftLinkDto> softLinkDtos,
            IPermanentLinkMapper permanentLinkMapper,
            ILanguageBranchRepository languageBranchRepository)
        {
            var result = new LinkStatusPageResult();
            var softLinkList = new List<SoftLink>();

            foreach (var item in softLinkDtos.Items)
            {
                softLinkList.Add(new SoftLink
                {
                    LinkMapper = new Injected<IPermanentLinkMapper>(permanentLinkMapper),
                    Id = item.Id,
                    OwnerContentLink = new ContentReference((int)item.OwnerContentId),
                    Url = item.LinkUrl,
                    SoftLinkType = (ReferenceType)item.LinkType,
                    OwnerLanguage = item.OwnerLanguageId == null ? null : languageBranchRepository.Load(item.OwnerLanguageId.Value).Culture,
                    ReferencedLanguage = item.ReferencedLanguageId == null ? null : languageBranchRepository.Load(item.ReferencedLanguageId.Value).Culture,
                    LastCheckedDate = item.LastCheckedDate,
                    FirstDateBroken = item.FirstDateBroken,
                    HttpStatusCode = item.HttpStatusCode,
                    LinkStatus = item.LinkStatus == null ? null : (WebExceptionStatus)item.LinkStatus,
                    OwnerPropertyDefinition = item.OwnerPropertyDefinitionId == null ? null : _propertyDefinitionRepository.Load(item.OwnerPropertyDefinitionId.Value),
                });
            }
            
            result.Links = softLinkList;
            result.Total = softLinkDtos.TotalCount;
            return result;
        }

        public IEnumerable<int> GetBrokenLinkStatusCodes()
        {
            var results = _databaseExecutorService.GetAllHttpStatusCode();
            
            return results;
        }
    }
}