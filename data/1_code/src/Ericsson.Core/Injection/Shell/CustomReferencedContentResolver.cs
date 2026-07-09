using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;
using EPiServer;
using EPiServer.Cms.Shell;
using EPiServer.Cms.Shell.UI.Rest;
using EPiServer.Cms.Shell.UI.Rest.Internal;
using EPiServer.Cms.Shell.UI.Rest.Models;
using EPiServer.Core;
using EPiServer.DataAbstraction;
using EPiServer.ServiceLocation;
using EPiServer.SpecializedProperties;
using EPiServer.Web;
using Ericsson.Application.Contracts.DatabaseExecutor;
using Ericsson.Application.Contracts.DatabaseExecutor.ReferencedContentResolver;
using Ericsson.Core.Models;
using Ericsson.Core.Models.Blocks;
using Ericsson.Core.Models.Pages.Abstractions;
using Ericsson.Core.PropertyDefinitions;
using Ericsson.Core.Services.ContentsUpdate.Models.Bases;
using Ericsson.Core.Services.Interfaces.Logging;
using Newtonsoft.Json;

namespace Ericsson.Core.Injection.Shell;

/// <summary>
/// due to origin cms service only find related item of a content through content area or content reference
/// need to intercept referenced content resolver of cms
/// to scan all property list that refer to specific content
/// </summary>
[ServiceConfiguration]
public class CustomReferencedContentResolver : ReferencedContentResolver
{
    private readonly IPropertyDefinitionTypeRepository _propertyDefinitionTypeRepository;
    private readonly IContentTypeRepository _contentTypeRepository;
    private readonly IContentRepository _contentRepository;
    private readonly IContentReferenceModelCreator _contentReferenceModelCreator;
    private readonly IPermanentLinkMapper _permanentLinkMapper;
    private readonly ILanguageBranchRepository _languageBranchRepository;
    private readonly IWebsiteLogger _websiteLogger;
    private readonly IDatabaseExecutorService _databaseExecutorService;

    public CustomReferencedContentResolver(IContentRepository contentRepository,
        IContentReferenceModelCreator contentReferenceModelCreator,
        IPropertyDefinitionTypeRepository propertyDefinitionTypeRepository,
        IContentTypeRepository contentTypeRepository,
        IPermanentLinkMapper permanentLinkMapper, 
        ILanguageBranchRepository languageBranchRepository, IWebsiteLogger websiteLogger, 
        IDatabaseExecutorService databaseExecutorService) : base(contentRepository,
        contentReferenceModelCreator)
    {
        _contentRepository = contentRepository;
        _contentReferenceModelCreator = contentReferenceModelCreator;
        _propertyDefinitionTypeRepository = propertyDefinitionTypeRepository;
        _contentTypeRepository = contentTypeRepository;
        _permanentLinkMapper = permanentLinkMapper;
        _languageBranchRepository = languageBranchRepository;
        _websiteLogger = websiteLogger;
        _databaseExecutorService = databaseExecutorService;
    }

    private static readonly List<PropertyDefinitionType> AllowExternalLinksProps = new();
    private static readonly List<PropertyDefinitionType> PropertiesTypeList = new();
    private static readonly List<PropertyDefinitionType> PropertiesTypeListAllowedExternal = new();
    private static readonly List<PropertyDefinition> ValidPropertiesDefinition = new();
    private static bool _commonDataIsInitialized;

    private readonly IList<Type> _propertyHasReferences = new List<Type>
    {
        typeof(ContentArea),
        typeof(ContentReference),
        typeof(Url),
        typeof(XhtmlString),
        typeof(IList<ContentReference>),
        typeof(LinkItemCollection),
        typeof(LinkItem),
    };

    private readonly IList<Type> _propertyHasExternalReferences = new List<Type>
    {
        typeof(Url),
        typeof(XhtmlString),
        typeof(LinkItemCollection),
        typeof(LinkItem),
    };

    private readonly IList<Type> _allowedExternalLinkPropertyTypes = new List<Type>
    {
        typeof(PropertyLinkCollection),
        typeof(PropertyLinkItem),
        typeof(PropertyUrl),
        typeof(PropertyLongUrl),
        typeof(PropertyXhtmlString)
    };

    public override IEnumerable<ContentReferenceModel> GetReferenceList(ContentReference contentReference)
    {
        var results = new List<ContentReferenceModel>();
        var baseResults = base.GetReferenceList(contentReference);
        results.AddRange(baseResults);

        var referencesPropertyList = GetReferencesInPropertiesList(contentReference);
        results.AddRange(referencesPropertyList);

        return SortResults(results);
    }

    public virtual PagingModel<ContentReferenceModel> GetReferences(ContentReference contentReference,
        bool includeDescendants = false, int pageNumber = 1, int pageSize = 20)
    {
        var list = _contentRepository.GetReferencesToContent(contentReference, includeDescendants).ToList();
        var listReferenceInformation = new List<ReferenceInformation>();
        listReferenceInformation.AddRange(list);

        var referencesPropertyList = GetRelatedInformationInPropertyList(contentReference);
        listReferenceInformation.AddRange(referencesPropertyList);
        var distinctReferenceInformationList = listReferenceInformation
            .DistinctBy(s => $"{s.OwnerID.ID}_{s.OwnerLanguage?.Name}")
            .OrderBy(s => s.OwnerName).ThenBy(s => s.OwnerLanguage.Name).ToList();

        var items = distinctReferenceInformationList.Skip((pageNumber - 1) * pageSize).Take(pageSize).ToList();
        var results = new PagingModel<ContentReferenceModel>()
        {
            Items = items
                .Select(s => _contentReferenceModelCreator.Create(s)).ToList(),
            Total = distinctReferenceInformationList.Count,
            PageNumber = pageNumber,
            PageSize = pageSize
        };
        return results;
    }

//TODO: Convert raw sql to use database executor service
//     private List<(ContentReference Id, int languageId)> GetWorkIdForContents(
//         List<(ContentReference Id, int LanguageId)> contents)
//     {
//         if (!contents.Any())
//         {
//             return [];
//         }
//
//         var results = new List<(ContentReference Id, int languageId)>();
//         using var connection = CreateConnection();
//         connection.Open();
//         using var commandText = connection.CreateCommand();
//
//         var queryInSoftLinks = $@"
//                                 CREATE TABLE #TempContentReferences (
//                                     ContentId INT,
//                                     LanguageId INT
//                                 );
//                                 insert into #TempContentReferences (contentId, languageId) 
//                                         values ({string.Join(",", contents.Select(info => $"({info.Id}, {info.LanguageId})"))})
//                                 select WC.fkContentID as ContentId, WC.pkID as WorkId, WC.fkLanguageBranchID as LanguageId 
//                                 from tblWorkContent WC
//                                          inner join #TempContentReferences TCR
//                                          on TCR.ContentId = WC.fkContentId and TCR.LanguageId = WC.fkLanguageBranchId
//                                 where status = 4 or (status = 2 and startPublish is null);
//                                 DROP TABLE #TempContentReferences;
//
//                                 ";
//         commandText.CommandText = queryInSoftLinks;
//         commandText.CommandType = CommandType.Text;
//
//         using var reader = commandText.ExecuteReader();
//         while (reader.Read())
//         {
//             var contentId = (int) reader["ContentId"];
//             var languageId = (int) reader["LanguageId"];
//             var workId = (int) reader["WorkId"];
//             results.Add((Id: new ContentReference(contentId, workId), languageId));
//         }
//
//         connection.Close();
//
//         return results;
//     }

    public virtual PagingModel<ContentReferenceModel> GetReferencesToExternalUrl(string externalUrl,
        ReplacementMode replacementMode, ContentReference rootId = null, int pageNumber = 1, int pageSize = 20)
    {
        var stopwatch = Stopwatch.StartNew();
        var list = QueryReferencesToExternalUrl(externalUrl, replacementMode, rootId);

        var pagingData = list.Skip((pageNumber - 1) * pageSize)
            .Take(pageSize).ToList();
        stopwatch.Stop();

        _websiteLogger.Error($"Elapsed time for GetReferencesToExternalUrl: {stopwatch.ElapsedMilliseconds} ms");
        var contents = new List<IContent>();
        contents.AddRange(_contentRepository.GetItems(pagingData.Select(r => r.ContentLink),
            CultureInfo.InvariantCulture));

        var items = contents.Select(s => new ContentReferenceModel
        {
            ContentLink = s.ContentLink,
            Name = s.Name,
            Language = (s as ILocalizable)!.Language.Name,
            TreePath = _contentRepository.GetAncestors(s.ContentLink).Reverse().Select(a => a.Name),
            Uri = s.GetUri()
        });
        var results = new PagingModel<ContentReferenceModel>()
        {
            Items = items,
            Total = list.Count,
            PageNumber = pageNumber,
            PageSize = pageSize
        };
        return results;
    }

    private IOrderedEnumerable<ContentReferenceModel> SortResults(IEnumerable<ContentReferenceModel> results)
    {
        return results.DistinctBy(m => $"{m.ContentLink}_{m.Language}").OrderBy(m => m.TypeIdentifier)
            .ThenBy(s => s.ContentLink.ID)
            .ThenBy(s => s.Language)
            .ThenBy(s => s.Name);
    }

    /// <summary>
    /// Query all properties that includes external links
    /// from tblContentSoftLink for normal links XHTMLString, Url, LinkItem, LinkItemCollection
    /// For properties list, we need to crawl database for filtering all properties that can include current external url
    /// </summary>
    /// <param name="externalUrl"></param>
    /// <param name="replacementMode"></param>
    /// <param name="rootId"></param>
    /// <returns></returns>
    private List<InfoModel> QueryReferencesToExternalUrl(string externalUrl, ReplacementMode replacementMode,
        ContentReference rootId)
    {
        InitializeCommonData();

        var externalUrlLink = new UrlBuilder(externalUrl);
        var pattern = string.Empty;
        var leftPath = externalUrlLink.Uri.GetLeftPart(UriPartial.Path);
        var rightPath = externalUrlLink.ToString().Replace(leftPath, string.Empty);
        pattern = replacementMode switch
        {
            ReplacementMode.MatchUrlPathOnly => $@"{Regex.Escape(leftPath.TrimEnd('/'))}/?(?=\?|#|""|$)",
            ReplacementMode.FullMatch => $@"{Regex.Escape(leftPath.TrimEnd('/'))}/?{Regex.Escape(rightPath)}(?=""|$)",
            _ => $@"{pattern}"
        };

        var results = new List<InfoModel>();
        var queryUrl = leftPath.TrimEnd('/');

        var queryStopwatch = Stopwatch.StartNew();

        var resultsInSoftLink =
            _databaseExecutorService.GetReferencesInContentSoftLinkByExternalUrl(queryUrl,
                ContentReference.IsNullOrEmpty(rootId) ? null : rootId.ID);
        
        results.AddRange(CreateInfoModels(resultsInSoftLink, replacementMode, pattern));
        
        queryStopwatch.Stop();
        var totalResultInSoftLink = results.Count;
        _websiteLogger.Error(
            $"Query in content soft link take: {queryStopwatch.Elapsed} - total items: {results.Count}");

        queryStopwatch.Restart();
        // we need to narrow down area that we scan database base on property list that its model can include property like : XhtmlString, Url, LinkItem, LinkItemCollection

        var resultsInContentProperty = _databaseExecutorService.GetReferencesInContentPropertyByExternalUrl(queryUrl,
            ContentReference.IsNullOrEmpty(rootId) ? null : rootId.ID,
            PropertiesTypeListAllowedExternal.Select(t => t.ID).ToList());
        
        results.AddRange(CreateInfoModels(resultsInContentProperty, replacementMode, pattern));
        
        queryStopwatch.Stop();
        _websiteLogger.Error(
            $"Query in property list take: {queryStopwatch.Elapsed} - total items: {results.Count - totalResultInSoftLink}");

        return results.DistinctBy(s => s.ContentLink).OrderBy(s => s.ContentLink).ToList();
    }

    private bool IsValidValue(string value, ReplacementMode replacementMode, string pattern)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return false;
        }

        if (replacementMode == ReplacementMode.StartsWith)
        {
            return true;
        }

        var matches = Regex.Matches(value, pattern);
        return matches.Count != 0;
    }

    private InfoModel CreateInfoModel(SqlDataReader reader)
    {
        var rowData = new InfoModel
        {
            ContentId = reader.GetInt32("ContentId"),
            WorkContentId = reader.GetInt32("WorkContentId"),
            LanguageBranchId = reader.GetInt32("LanguageBranchId"),
        };
        return rowData;
    }

    private class ReferenceComparer : EqualityComparer<ReferenceInformation>
    {
        public override bool Equals(ReferenceInformation x, ReferenceInformation y)
        {
            if (!x.OwnerID.Equals(y.OwnerID))
                return false;
            return x.OwnerLanguage?.Equals(y.OwnerLanguage) ?? y.OwnerLanguage == null;
        }

        public override int GetHashCode(ReferenceInformation obj) => obj.OwnerID.GetHashCode();
    }

    private IEnumerable<ReferenceInformation> GetRelatedInformationInPropertyList(ContentReference contentReference)
    {
        InitializeCommonData();

        var results = new List<ReferenceInformation>();
        var content = _contentRepository.Get<IContent>(contentReference, LanguageSelector.MasterLanguage());
        if (content == null)
        {
            return results;
        }

        var permanentLink = _permanentLinkMapper.Find(contentReference);
        if (!ValidPropertiesDefinition.Any())
        {
            return results;
        }

        var relatedInfoResult = _databaseExecutorService.GetRelatedInformationInPropertyList(permanentLink.Guid,
            ValidPropertiesDefinition.Select(d => d.ID).ToList());
        
        var searchProperties = relatedInfoResult
            .Select(item => new PropertySearchModel
            {
                ContentId = item.ContentId, 
                LanguageId = item.LanguageBranchId, 
                Name = item.Name
            })
            .ToList();

        if (!searchProperties.Any())
        {
            return results;
        }

        var languageList = _languageBranchRepository.ListEnabled();
        results.AddRange(searchProperties.Select(s =>
        {
            var languageBranch = languageList.FirstOrDefault(b => b.ID == s.LanguageId);
            return new ReferenceInformation
            {
                OwnerLanguage = languageBranch!.Culture,
                OwnerID = new ContentReference(s.ContentId),
                OwnerName = s.Name
            };
        }));
        return results;
    }

    private IEnumerable<ContentReferenceModel> GetReferencesInPropertiesList(ContentReference contentReference)
    {
        using (new ContentCacheScope
               {
                   SlidingExpiration = TimeSpan.Zero
               })
        {
            var results = new List<ContentReferenceModel>();
            var items = GetRelatedInformationInPropertyList(contentReference)
                .Select(item =>
                {
                    var referModel = _contentReferenceModelCreator.Create(item);
                    return referModel;
                }).ToList();

            results.AddRange(items);
            return results;
        }
    }


    /// <summary>
    /// Check if content has any links to refer content
    /// </summary>
    /// <param name="parentContent"></param>
    /// <param name="validLinkToContentValues">variants of links of refer content</param>
    /// <returns></returns>
    private bool ContentIncludeReference(IContentData parentContent, IList<string> validLinkToContentValues)
    {
        var validPropertiesDefinitionIds = ValidPropertiesDefinition.Select(d => d.ID).ToList();

        foreach (var property in parentContent.Property.Where(d =>
                     validPropertiesDefinitionIds.Contains(d.PropertyDefinitionID) && d.Value is not null))
        {
            // property list will store information as a json content, we need to check if any links variants exist in this json data
            var valueString = JsonConvert.SerializeObject(property.Value);
            if (string.IsNullOrWhiteSpace(valueString))
            {
                return false;
            }

            if (validLinkToContentValues.Any(s => valueString.Contains(s, StringComparison.InvariantCultureIgnoreCase)))
            {
                return true;
            }
        }

        return false;
    }

    /// <summary>
    /// Check if current type model has any fields or properties that can link to other contents (ContentReference, ContentArea...)
    /// </summary>
    /// <param name="type"></param>
    /// <param name="referencedTypes"></param>
    /// <returns></returns>
    private bool TypeHasReferences(Type type, IList<Type> referencedTypes)
    {
        return type.GetProperties()
            .Any(i => referencedTypes.Any(prop => i.PropertyType.IsAssignableTo(prop)));
    }

    /// <summary>
    /// Check if property type is property list and created by ericsson
    /// </summary>
    /// <param name="propertyDefinitionType"></param>
    /// <returns></returns>
    private bool IsValidPropertyList(PropertyDefinitionType propertyDefinitionType)
    {
        return propertyDefinitionType.DataType == PropertyDataType.Json
               && propertyDefinitionType.DefinitionType.IsAssignableTo(typeof(PropertyList))
               && propertyDefinitionType.DefinitionType.FullName?.Contains("ericsson",
                   StringComparison.InvariantCultureIgnoreCase) == true;
    }

    private bool IsPropertyListAllowedExternalLinks(PropertyDefinitionType propertyDefinitionType)
    {
        if (!IsValidPropertyList(propertyDefinitionType))
        {
            return false;
        }

        var genericType = propertyDefinitionType.DefinitionType.BaseType?.GetGenericArguments()?.FirstOrDefault();
        if (genericType == null)
        {
            return false;
        }

        return TypeHasReferences(genericType, _propertyHasExternalReferences);
    }

    private void InitializeCommonData()
    {
        try
        {
            if (_commonDataIsInitialized)
            {
                return;
            }

            _commonDataIsInitialized = true;
            var propsList = _propertyDefinitionTypeRepository.List().ToList();

            AllowExternalLinksProps.AddRange(propsList
                .Where(s => _allowedExternalLinkPropertyTypes.Contains(s.DefinitionType)));

            // get all property list that created by ericsson
            PropertiesTypeList.AddRange(propsList.Where(IsValidPropertyList));
            PropertiesTypeListAllowedExternal.AddRange(propsList.Where(IsPropertyListAllowedExternalLinks));
            var propertiesListTypeIds = PropertiesTypeList.Select(t => t.ID).ToList();

            if (!PropertiesTypeList.Any())
            {
                return;
            }

            var contentTypes = _contentTypeRepository.List().Where(t =>
                t?.ModelType != null && (
                    t.ModelType.IsAssignableTo(typeof(PublicContentPage)) ||
                    t.ModelType.IsAssignableTo(typeof(SiteBlockData)))).ToList();

            foreach (var contentType in contentTypes.OrderBy(t => t.Name))
            {
                // with each content type, get all properties that has type is property list
                // and has any field that can refer to other contents (ContentReference, ContentArea, XHtmlString,...)
                foreach (var propertyDefinition in contentType.PropertyDefinitions.Where(p =>
                             propertiesListTypeIds.Contains(p.Type.ID)))
                {
                    var originProperty = contentType.ModelType.GetProperty(propertyDefinition.Name);
                    var propertyListType = originProperty?.PropertyType.GenericTypeArguments.FirstOrDefault();
                    if (propertyListType == null)
                    {
                        continue;
                    }

                    // field that can refer to other contents (ContentReference, ContentArea, XHtmlString,...)
                    if (TypeHasReferences(propertyListType, _propertyHasReferences))
                    {
                        ValidPropertiesDefinition.Add(propertyDefinition);
                    }
                }
            }
        }
        catch (Exception e)
        {
            _commonDataIsInitialized = false;
            _websiteLogger.Error(e);
            throw;
        }
    }

    private List<InfoModel> CreateInfoModels(List<ContentSoftLinkDto> contentSoftLinkDtos, ReplacementMode replacementMode,
        string pattern)
    {
        var results = new List<InfoModel>();

        foreach (var item in contentSoftLinkDtos)
        {
            if (IsValidValue(item.LinkURL, replacementMode, pattern))
            {
                results.Add(new InfoModel
                {
                    ContentId = item.ContentId,
                    WorkContentId = item.WorkContentId,
                    LanguageBranchId = item.LanguageBranchId,
                });
            }
        }
        
        return results;
    }
    
    private class InfoModel
    {
        public long PkId { get; set; }
        public int ContentId { get; set; }

        public int WorkContentId { get; set; }

        public int LanguageBranchId { get; set; }

        public string LongString { get; set; }


        public string String { get; set; }

        public ContentReference ContentLink => new ContentReference(ContentId, WorkContentId);
    }

    private class PropertySearchModel
    {
        public int ContentId { get; set; }

        public int LanguageId { get; set; }

        public string Name { get; set; }
    }
}