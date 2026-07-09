#nullable enable
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using EPiServer;
using EPiServer.Core;
using EPiServer.DataAbstraction;
using EPiServer.ServiceLocation;
using EPiServer.SpecializedProperties;
using Ericsson.Application.Contracts.DatabaseExecutor;
using Ericsson.Core.Models.Blocks;
using Ericsson.Core.Models.Pages.Abstractions;

namespace Ericsson.Core.Services.EriRelatedLinkServices;

public interface IEriRelatedLinkService
{
    /// <summary>
    /// Get all owners information of item satisfied under root and in list content types id
    /// </summary>
    /// <param name="root">Origin content must under root, null to query all</param>
    /// <param name="contentTypeIds">Origin content must be long to these types, null to query all types</param>
    /// <returns>List reference information (item, its owner item) of all contents satisfies condition</returns>
    public IList<ReferenceInformationExtend> GetReferToContentsInSoftLinks(ContentReference? root,
        IList<int>? contentTypeIds = null);

    /// <summary>
    /// Get content and its depend content information, but only check in property list
    /// </summary>
    /// <param name="root">Origin content must under root</param>
    /// <param name="contentTypeIds">Origin content must be long to these types, null to query all types</param>
    /// <returns>Information of contents and all items that contents refer to in any property list </returns>
    public List<PropertyRelatedInfo> GetRelatedContentsInPropertyLists(ContentReference root,
        IList<int>? contentTypeIds = null);

    /// <summary>
    /// Get all owner information in any property list of current content
    /// </summary>
    /// <param name="contentReference"></param>
    /// <returns></returns>
    public IEnumerable<PropertyRelatedInfo> GetReferencesInPropertiesList(ContentReference contentReference);

    /// <summary>
    /// Get short information (content type id, guid, content id) of all contents that satisfies
    /// under a root and must be types of input types
    /// </summary>
    /// <param name="root">Origin content must under root</param>
    /// <param name="contentTypeIds">Origin content must be long to these types, null to query all types</param>
    /// <param name="includeDeleteItem">include all deleted item, default is false</param>
    /// <returns></returns>
    public List<ContentSummaryInfo> GetDescendantShortInfo(ContentReference root, IList<int>? contentTypeIds = null,
        bool includeDeleteItem = false);
}

[ServiceConfiguration(typeof(IEriRelatedLinkService), Lifecycle = ServiceInstanceScope.Singleton)]
public class EriRelatedLinkService : IEriRelatedLinkService
{
    private readonly IPropertyDefinitionTypeRepository _propertyDefinitionTypeRepository;
    private readonly IContentTypeRepository _contentTypeRepository;
    private readonly IContentRepository _contentRepository;
    private readonly ILanguageBranchRepository _languageBranchRepository;
    private readonly IDatabaseExecutorService _databaseExecutorService;

    public EriRelatedLinkService(IContentRepository contentRepository,
        IPropertyDefinitionTypeRepository propertyDefinitionTypeRepository,
        IContentTypeRepository contentTypeRepository,
        IDatabaseExecutorService databaseExecutor,
        ILanguageBranchRepository languageBranchRepository)
    {
        _contentRepository = contentRepository;
        _propertyDefinitionTypeRepository = propertyDefinitionTypeRepository;
        _contentTypeRepository = contentTypeRepository;
        _databaseExecutorService = databaseExecutor;
        _languageBranchRepository = languageBranchRepository;
    }

    private static readonly List<PropertyDefinitionType> PropertiesTypeList = new();
    private static readonly List<PropertyDefinition> ValidPropertiesDefinition = new();
    private static bool _commonDataIsInitialized;

    private readonly IList<Type> _propertyHasReferences = new List<Type>()
    {
        typeof(ContentArea),
        typeof(ContentReference),
        typeof(Url),
        typeof(XhtmlString),
        typeof(IList<ContentReference>),
        typeof(LinkItem),
        typeof(LinkItemCollection)
    };

    public IList<ReferenceInformationExtend> GetReferToContentsInSoftLinks(ContentReference? root,
        IList<int>? contentTypeIds = null)
    {
        var contentTreeStructure = GetContentPath(root!);
        var rootPath = contentTreeStructure.Length > 0 ? string.Join(".", contentTreeStructure) : null;
        
        var referenceResults = _databaseExecutorService
            .GetReferencesToContentInSoftLinkForEriRelatedLinkService(rootPath, contentTypeIds);
       
        var relatedInfos = new List<ReferenceInformationExtend>();
        
        foreach (var item in referenceResults)
        {
            var referenceInformation = new ReferenceInformationExtend
            {
                OwnerID = new ContentReference(item.OwnerId),
                OwnerLanguage = item.OwnerLanguageId != null
                    ? _languageBranchRepository.Load(item.OwnerLanguageId.Value).Culture
                    : null,
                ReferencedID = item.ReferenceId != null
                    ? new ContentReference(item.ReferenceId.Value)
                    : null,
                ReferencedLanguage = item.ReferencedLanguageId != null
                    ? _languageBranchRepository.Load(item.ReferencedLanguageId.Value).Culture
                    : null,
                OwnerName = item.OwnerName,
                ReferencedName = item.ReferencedName,
                ReferenceType = item.ReferenceType ?? 0,
                ReferencedGuid = item.ReferencedGuid != Guid.Empty
                    ? item.ReferencedGuid
                    : Guid.Empty
            };

            relatedInfos.Add(referenceInformation);
        }
        
        return relatedInfos;
    }


    /// <summary>
    /// Get all contents that has any reference in any property list to current content
    /// </summary>
    /// <param name="contentReference"></param>
    /// <returns></returns>
    public IEnumerable<PropertyRelatedInfo> GetReferencesInPropertiesList(ContentReference contentReference)
    {
        InitializeDataIfNeeded();

        using var scope = new ContentCacheScope();
        scope.SlidingExpiration = TimeSpan.Zero;

        var results = new List<PropertyRelatedInfo>();
        var content = _contentRepository.Get<IContent>(contentReference, LanguageSelector.MasterLanguage());
        if (content == null)
        {
            return results;
        }

        if (!ValidPropertiesDefinition.Any())
        {
            return results;
        }

        var referencesInPropertiesList = _databaseExecutorService.GetReferencesInPropertyListsForEriRelatedLinkService(
            contentReference.ID, 
            ValidPropertiesDefinition.Select(_ => _.ID).ToList());

        foreach (var item in referencesInPropertiesList)
        {
            results.Add(new PropertyRelatedInfo
            {
                RawFieldValue = item.LongString
            });
        }
        return results;
    }

    /// <summary>
    /// Get all contents that are refer in a property list field
    /// </summary>
    /// <returns></returns>
    public List<PropertyRelatedInfo> GetRelatedContentsInPropertyLists(ContentReference root,
        IList<int>? contentTypeIds = null)
    {
        var propertyList = GetPropertiesListDefinitionIncludeReferenceFields();
        if (!propertyList.Any())
        {
            return new List<PropertyRelatedInfo>();
        }

        var contentPath = GetContentPath(root);
        
        var contentTreeStructure = !contentPath.Any() ? null : string.Join(".", contentPath);
        
        var relatedInfoResults = _databaseExecutorService.GetRelatedContentsInPropertyListsForEriRelatedLinkService(contentTreeStructure,
          contentTypeIds, 
          propertyList.Select(d => d.ID).ToList());

        var propertyInfos = new List<PropertyRelatedInfo>();
        
        foreach (var item in relatedInfoResults)
        {
            propertyInfos.Add(new PropertyRelatedInfo
            {
                OwnerContentReference = new ContentReference($"{item.ContentId}_{item.WorkId}"),
                RawFieldValue = item.LongString,
                PropertyDefinitionId = item.PropertyDefinitionId
            });
        }
        
        return propertyInfos;
    }

    public List<ContentSummaryInfo> GetDescendantShortInfo(ContentReference root, IList<int>? contentTypeIds = null,
        bool includeDeleteItem = false)
    {
        var results = new List<ContentSummaryInfo>();

        var contentTreeStructure = GetContentPath(root);
        var rootPath = contentTreeStructure.Length > 0 ? string.Join(".", contentTreeStructure) : null;
        
        var descendantShortInfoResults = _databaseExecutorService
            .GetDescendantShortInfoForEriRelatedLinkService(rootPath, contentTypeIds);

        foreach (var item in descendantShortInfoResults)
        {
            results.Add(new ContentSummaryInfo
            {
                ContentLink = new ContentReference(item.ContentId),
                ContentGuid = item.ContentGuid,
                ContentTypeId = item.ContentTypeId
            });
        }
        return results;
    }

    /// <summary>
    /// Get all properties list in database that potentially has a reference field
    /// </summary>
    /// <returns></returns>
    private IList<PropertyDefinition> GetPropertiesListDefinitionIncludeReferenceFields()
    {
        InitializeDataIfNeeded();
        return ValidPropertiesDefinition;
    }

    /// <summary>
    /// Initialize data, prepare all properties list in database that potentially has a reference field
    /// setup one time, this instance service should be singleton
    /// </summary>
    private void InitializeDataIfNeeded()
    {
        if (_commonDataIsInitialized)
        {
            return;
        }

        _commonDataIsInitialized = true;
        // get all property list that created by ericsson
        PropertiesTypeList.AddRange(_propertyDefinitionTypeRepository.List()
            .Where(IsValidPropertyList));
        var propertiesListTypeIds = PropertiesTypeList.Select(_ => _.ID).ToList();

        if (!PropertiesTypeList.Any())
        {
            return;
        }

        var contentTypes = _contentTypeRepository.List().Where(_ =>
            _?.ModelType != null && (
                _.ModelType.IsAssignableTo(typeof(PublicContentPage)) ||
                _.ModelType.IsAssignableTo(typeof(SiteBlockData)))).ToList();

        foreach (var contentType in contentTypes.OrderBy(_ => _.Name))
        {
            // with each content type, get all properties that has type is property list
            // and has any field that can refer to other contents (ContentReference, ContentArea, XHtmlString,...)
            foreach (var propertyDefinition in contentType.PropertyDefinitions.Where(p =>
                         propertiesListTypeIds.Contains(p.Type.ID)))
            {
                ValidPropertiesDefinition.Add(propertyDefinition);
            }
        }
    }

    /// <summary>
    /// Check if property type is property list and created by ericsson
    /// </summary>
    /// <param name="propertyDefinitionType"></param>
    /// <returns></returns>
    private bool IsValidPropertyList(PropertyDefinitionType propertyDefinitionType)
    {
        if (propertyDefinitionType.DataType == PropertyDataType.Json
            && propertyDefinitionType.DefinitionType.IsAssignableTo(typeof(PropertyList))
            && propertyDefinitionType.DefinitionType.FullName?.Contains("ericsson",
                StringComparison.InvariantCultureIgnoreCase) == true)
        {
            var basePropertyListType = propertyDefinitionType.DefinitionType;
            while (basePropertyListType.BaseType != null && basePropertyListType.BaseType != typeof(PropertyList))
            {
                basePropertyListType = basePropertyListType.BaseType;
            }

            var propertyModel = basePropertyListType?.GenericTypeArguments?.FirstOrDefault();
            return TypeHasReferences(propertyModel);
        }

        return false;
    }

    /// <summary>
    /// Check if current type model has any fields or properties that can link to other contents (ContentReference, ContentArea...)
    /// </summary>
    /// <param name="type"></param>
    /// <returns></returns>
    private bool TypeHasReferences(Type? type)
    {
        if (type == null)
        {
            return false;
        }

        return type.GetProperties()
            .Any(_ => _propertyHasReferences.Any(prop => _.PropertyType.IsAssignableTo(prop)));
    }

    #region Query helpers
    
    private string[] GetContentPath(ContentReference contentReference)
    {
        var ancestors = _contentRepository.GetAncestors(contentReference)
            .Select(_ => _.ContentLink.ID.ToString()).ToList();
        ancestors.Reverse();
        ancestors.Add(contentReference.ID.ToString());

        return ancestors.ToArray();
    }

    #endregion
}

public class PropertyRelatedInfo
{
    public ContentReference OwnerContentReference { get; set; } = null!;

    public int PropertyDefinitionId { get; set; }

    public PropertyDefinition PropertyDefinition => ServiceLocator.Current.GetInstance<IPropertyDefinitionRepository>()
        .Load(PropertyDefinitionId);


    public string? RawFieldValue { get; set; }

    public IList<Guid> GetRelatedGuids(bool forceRemoveRawValue = true)
    {
        if (_relatedGuids != null)
        {
            return _relatedGuids;
        }

        _relatedGuids = FindGuids(RawFieldValue);
        if (forceRemoveRawValue)
        {
            RawFieldValue = null;
        }

        return _relatedGuids;
    }

    private IList<Guid>? _relatedGuids;


    private static IList<Guid> FindGuids(string? stringContents)
    {
        if (string.IsNullOrWhiteSpace(stringContents))
        {
            return new List<Guid>();
        }
        
        // Regular expression to match GUIDs in "N" and "D" format
        var guidPattern =
            @"\b([0-9a-fA-F]{32}|[0-9a-fA-F]{8}-[0-9a-fA-F]{4}-[0-9a-fA-F]{4}-[0-9a-fA-F]{4}-[0-9a-fA-F]{12})\b";

        var matches = Regex.Matches(stringContents, guidPattern);

        var allGuidsInLongString = new List<Guid>();

        foreach (Match match in matches)
        {
            var matchGuid = Guid.Parse(match.Value);
            if (allGuidsInLongString.Contains(matchGuid))
            {
                continue;
            }

            allGuidsInLongString.Add(matchGuid);
        }

        return allGuidsInLongString.Distinct().ToList();
    }
}


public class ContentSummaryInfo
{
    public ContentReference ContentLink { get; set; } = null!;

    public Guid ContentGuid { get; set; }

    public int ContentTypeId { get; set; }
}

public class ReferenceInformationExtend : ReferenceInformation
{
    public Guid ReferencedGuid { get; set; }
}