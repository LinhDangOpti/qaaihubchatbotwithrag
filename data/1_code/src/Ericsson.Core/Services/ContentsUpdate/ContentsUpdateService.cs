#nullable enable
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using EPiServer;
using EPiServer.Cms.Shell;
using EPiServer.Core;
using EPiServer.Data.Entity;
using EPiServer.DataAbstraction;
using EPiServer.DataAccess;
using EPiServer.Security;
using EPiServer.ServiceLocation;
using EPiServer.Validation;
using EPiServer.Web;
using EPiServer.Web.Routing;
using Ericsson.Core.Helpers;
using Ericsson.Core.Injection.Core.PropertyConverters;
using Ericsson.Core.Models.Pages.Abstractions;
using Ericsson.Core.Models.UpdateContentReferences;
using Ericsson.Core.Services.ContentLogger;
using Ericsson.Core.Services.ContentsUpdate.Models.Bases;
using Ericsson.Core.Services.ContentsUpdate.Models.UpdateResults;
using Ericsson.Core.Services.Interfaces.Logging;
using Ericsson.Website.Plugins.RelatedContentsAddon.Backend.Models;
using Microsoft.AspNetCore.Http;
using Newtonsoft.Json;

namespace Ericsson.Core.Services.ContentsUpdate;

[ServiceConfiguration(ServiceType = typeof(IUpdateContentsService), Lifecycle = ServiceInstanceScope.Scoped)]
public class ContentsUpdateService : IUpdateContentsService
{
    private readonly IContentRepository _contentRepository;
    private readonly IPropertyDefinitionRepository _propertyDefinitionRepository;
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly IWebsiteLogger _websiteLogger;
    private readonly IContentCacheRemover _contentCacheRemover;
    private readonly IContentLogService _contentLogService;

    public ContentsUpdateService(IContentRepository contentRepository,
        IPropertyDefinitionRepository propertyDefinitionRepository,
        IHttpContextAccessor httpContextAccessor, IWebsiteLogger websiteLogger,
        IContentCacheRemover contentCacheRemover, IContentLogService contentLogService)
    {
        _contentRepository = contentRepository;
        _propertyDefinitionRepository = propertyDefinitionRepository;
        _httpContextAccessor = httpContextAccessor;
        _websiteLogger = websiteLogger;
        _contentCacheRemover = contentCacheRemover;
        _contentLogService = contentLogService;
    }


    public List<UpdateContentInfo> UpdateContentsLinks(List<IUpdateInfo> updateInfos, bool forceUpdate = false,
        IList<string>? ignoreValidationErrorsIds = null, bool isTest = false)
    {
        using (new LazyLoadPropertyEditMode())
        {
            var updateInfoList = new List<UpdateContentInfo>();

            foreach (var updateInfo in updateInfos)
            {
                var currentResult = UpdateContentInternally(updateInfo, forceUpdate, ignoreValidationErrorsIds, isTest);
                updateInfoList.Add(currentResult);
            }

            return updateInfoList;
        }
    }

    public async Task<ContentReference?> SaveHistory(UpdateReferencesResults results, object model)
    {
        var updateRequestInfo = new UpdateRequestInfo();
        updateRequestInfo.SetData(model);

        var historyResult = new HistoryInfoModel
        {
            UpdateReferencesResults = results,
            UpdateRequestInfo = updateRequestInfo
        };
        var fileName = $"Log {DateTime.UtcNow:yyyy-MM-dd  hh-mm-ss}";

        var relatedContentFolder =
            ContentReference.GlobalBlockFolder.GetOrCreateChildNode<ContentAssetFolder>(RelatedContentConstants
                .RelatedContentsFolderName);
        var logId = await StoreChangeData(relatedContentFolder.ContentLink, fileName, historyResult);

        return logId;
    }

    private async Task<ContentReference?> StoreChangeData(ContentReference rootFolder, string fileName,
        HistoryInfoModel historyInfo)
    {
        var content = JsonConvert.SerializeObject(historyInfo);
        var jsonFolder = rootFolder.GetOrCreateChildNode<ContentAssetFolder>(
            RelatedContentConstants.HistoryFolderName);
        var jsonMediaId = await _contentLogService.WriteContentLog(jsonFolder.ContentLink,
            $"{fileName}.json", new StringBuilder(content));

        return jsonMediaId;
    }


    /// <summary>
    /// Checking and replace all property of specific content that contains replace information
    /// </summary>
    /// <param name="updateInfo"></param>
    /// <param name="forceUpdate"></param>
    /// <param name="ignoreValidationErrorsIds"></param>
    /// <param name="isTest"></param>
    /// <returns></returns>
    /// <exception cref="Exception"></exception>
    private UpdateContentInfo UpdateContentInternally(IUpdateInfo updateInfo, bool forceUpdate = false,
        IList<string>? ignoreValidationErrorsIds = null, bool isTest = false)
    {
        var updateContentInfo = new UpdateContentInfo
        {
            ContentLink = updateInfo.ContentLink,
            Properties = [],
            Status = UpdateStatus.None
        };
        try
        {
            // make sure to get latest content from database not from cache
            _contentCacheRemover.Remove(updateInfo.ContentLink);
            var content = _contentRepository.Get<IContent>(updateInfo.ContentLink);
            if (content == null)
            {
                throw new Exception($"Replacement content not found - {updateInfo.ContentLink}");
            }

            var writableClone = ((content as IReadOnly)!.CreateWritableClone() as IContent)!;

            var basicProperties = UpdateBasicProperties(writableClone, updateInfo);
            updateContentInfo.Properties = basicProperties.Where(_ => _.Status is not UpdateStatus.None).ToList();

            var propertyListUpdateResults = UpdatePropertyList(writableClone, updateInfo);
            updateContentInfo.CustomProperties =
                propertyListUpdateResults.Where(_ => _.Status is not UpdateStatus.None).ToList();

            var hasError = false;
            var customPropertiesError = propertyListUpdateResults.Where(_ => _.Status is UpdateStatus.Failure).ToList();
            if (customPropertiesError.Count > 0)
            {
                hasError = true;
                updateContentInfo.CustomProperties = customPropertiesError;
            }

            var basicPropertiesError = basicProperties.Where(_ => _.Status is UpdateStatus.Failure).ToList();

            if (basicPropertiesError.Count > 0)
            {
                hasError = true;
                updateContentInfo.Properties = basicPropertiesError;
            }

            if (hasError)
            {
                updateContentInfo.Status = UpdateStatus.Failure;

                return updateContentInfo;
            }

            if (!forceUpdate)
            {
                var validationService = ServiceLocator.Current.GetInstance<IValidationService>();
                var validationErrors = validationService.Validate(writableClone)
                    .Where(_ => _.Severity == ValidationErrorSeverity.Error).ToList();
                var contentTypeList = ServiceLocator.Current.GetInstance<IContentTypeRepository>().List().ToList();
                var validationErrorExtends = validationErrors.Select(_ =>
                {
                    var error = new ValidationErrorExtend(_)
                    {
                        ContentTypeId = content.ContentTypeID,
                        ContentTypeName = contentTypeList.FirstOrDefault(_ => _.ID == content.ContentTypeID)
                            ?.LocalizedName,
                    };
                    error.IsSkipped = ignoreValidationErrorsIds?.Contains(error.Id) == true;
                    return error;
                }).ToList();

                if (validationErrorExtends.Any(_ => !_.IsSkipped))
                {
                    return new UpdateContentInfo
                    {
                        ContentLink = updateInfo.ContentLink,
                        Status = UpdateStatus.Failure,
                        ValidationErrors = validationErrorExtends,
                        Properties = [],
                        CustomProperties = [],
                    };
                }
            }

            if (isTest)
            {
                updateContentInfo.Status = UpdateStatus.Success;
                return updateContentInfo;
            }

            _contentRepository.Save(writableClone, SaveAction.Patch, AccessLevel.NoAccess);
            updateContentInfo.Status = UpdateStatus.Success;

            return updateContentInfo;
        }
        catch (Exception e)
        {
            _contentCacheRemover.Remove(updateInfo.ContentLink);
            _websiteLogger.Error(e, "An error occured while updating the related content information");
            return new UpdateContentInfo
            {
                ContentLink = updateInfo.ContentLink,
                Status = UpdateStatus.Failure,
                Properties = [],
                CustomProperties = [],
                ValidationErrors = [],
                Message = e.Message
            };
        }

        return updateContentInfo;
    }

    private string GetUniqueError(ValidationError error)
    {
        if (error.Source is IContent content)
        {
        }

        return string.Empty;
    }


    #region private

    private bool IsEricDefinedProperty(PropertyInfo property)
    {
        return property.DeclaringType?.Assembly == typeof(SitePageData).Assembly;
    }

    private IList<PropertyInfo> GetUserDefinedProperties(object content)
    {
        var properties = content.GetOriginalType().GetProperties().Where(_ => _.CanWrite).ToList();
        return properties;
    }

    private string GetPropertyDisplayName(PropertyInfo property)
    {
        var displayName = property.Name;

        var displayAttribute = property.GetCustomAttribute<DisplayAttribute>();
        if (!string.IsNullOrWhiteSpace(displayAttribute?.Name))
        {
            displayName = displayAttribute.Name;
        }

        return displayName;
    }


    /// <summary>
    /// execute update references for an object
    /// </summary>
    /// <param name="content"></param>
    /// <param name="updateInfo"></param>
    /// <returns></returns>
    private List<UpdatePropInfo> UpdatePropertiesOfObject(object content, IUpdateInfo updateInfo)
    {
        var result = new List<UpdatePropInfo>();
        var properties = GetUserDefinedProperties(content);
        var isExternal = updateInfo is IExternalInfo;
        foreach (var property in properties)
        {
            var updatePropResult = new UpdatePropInfo
            {
                PropertyName = GetPropertyDisplayName(property),
                Status = UpdateStatus.None,
            };
            try
            {
                result.Add(updatePropResult);
                var propValue = property.GetValue(content);
                if (propValue == null)
                {
                    continue;
                }

                var service = PropertyReferenceServicesResolver.CreateService(propValue, isExternal);
                if (service == null)
                {
                    continue;
                }

                var updateProperty = service.UpdateReference(propValue, updateInfo, out var totalChanges);
                if (totalChanges <= 0)
                {
                    continue;
                }

                property.SetValue(content, updateProperty);
                updatePropResult.TotalChanges = totalChanges;
                updatePropResult.Status = UpdateStatus.Success;
            }
            catch (Exception e)
            {
                _websiteLogger.Error(e, $"Update property failed - {property.Name}");
                updatePropResult.Status = UpdateStatus.Failure;
                updatePropResult.Message = e.Message;
            }
        }

        return result;
    }

    /// <summary>
    /// Update built-in properties of content that can include references
    /// Properties like: ContentArea, ContentReference, IList<ContentReference>,
    /// XhtmlString, LinkItem, LinkItemCollection, Url
    /// </summary>
    /// <param name="writableClone"></param>
    /// <param name="updateInfo"></param>
    /// <returns></returns>
    private List<UpdatePropInfo> UpdateBasicProperties(IContent writableClone, IUpdateInfo updateInfo)
    {
        ThrowIfContentIsReadOnly(writableClone);

        var props = GetUpdateablePropertiesOfContent(writableClone!);

        var updatePropsInfo = new List<UpdatePropInfo>();
        var isExternal = updateInfo is IExternalInfo;
        foreach (var property in props)
        {
            var updatePropResult = new UpdatePropInfo
            {
                PropertyName = property.TranslateDisplayName(),
                TotalChanges = 0,
                OriginalContent = writableClone,
                Status = UpdateStatus.None
            };
            updatePropsInfo.Add(updatePropResult);
            try
            {
                var propertyValue = property.Value;
                if (propertyValue == null)
                {
                    continue;
                }

                // Get update handler for specific type, each reference type has different handler
                var service = PropertyReferenceServicesResolver.CreateService(propertyValue, isExternal);
                if (service == null)
                {
                    // mean this property type doesn't support to update reference
                    continue;
                }

                var updateProperty = service.UpdateReference(propertyValue, updateInfo, out var totalChanges);

                if (totalChanges <= 0)
                {
                    continue;
                }

                writableClone.SetPropertyValue(property.Name, updateProperty);
                updatePropResult.TotalChanges = totalChanges;
                updatePropResult.Status = UpdateStatus.Success;
            }
            catch (Exception e)
            {
                updatePropResult.Status = UpdateStatus.Failure;
                updatePropResult.Message = e.Message;
                _websiteLogger.Error(e,
                    $"Validate property {property.Name}-{property.PropertyDefinitionID} of content {writableClone.Name}-{writableClone.ContentLink} error");
            }
        }

        return updatePropsInfo;
    }

    private void ThrowIfContentIsReadOnly(IContent content)
    {
        if (content is not IReadOnly writableClone || writableClone.IsReadOnly)
        {
            throw new Exception("Cannot update list properties when writable clone is read only");
        }
    }

    /// <summary>
    /// Update custom properties, like property list
    /// </summary>
    /// <param name="content"></param>
    /// <param name="updateInfo"></param>
    /// <returns></returns>
    private List<UpdatePropertyListInfo> UpdatePropertyList(IContent content, IUpdateInfo updateInfo)
    {
        ThrowIfContentIsReadOnly(content);

        var isExternal = updateInfo is IExternalInfo;
        var properties = GetUpdateablePropertiesOfContent(content);
        var propertiesDefinition = _propertyDefinitionRepository.List(content.ContentTypeID).ToList();
        var allowedAssembly = typeof(SitePageData).Assembly.GetName().Name;
        var updateResults = new List<UpdatePropertyListInfo>();
        foreach (var property in properties)
        {
            var updatePropResult = new UpdatePropertyListInfo
            {
                PropertyName = property.TranslateDisplayName(),
                TotalChanges = 0,
                OriginalContent = content,
                Status = UpdateStatus.None
            };
            try
            {
                var propertyValue = property.Value;
                if (property is not PropertyList || propertyValue is not IList propertyValueList)
                {
                    continue;
                }

                var propertyDefinition = propertiesDefinition.First(_ => _.ID == property.PropertyDefinitionID);
                if (propertyDefinition.Type.AssemblyName != allowedAssembly)
                {
                    continue;
                }

                updateResults.Add(updatePropResult);

                var propName = property.TranslateDisplayName();
                var propListUpdateResults = new List<UpdatePropInfo>();
                var index = 0;
                var totalChanges = 0;

                // each content in the attribute list has its own attributes such as:
                // XhtmlString, ContentReference.....
                // with each of these contents we perform the update similar to updating 1 cms content
                foreach (var item in propertyValueList)
                {
                    index++;
                    var updateDetails = UpdatePropertiesOfObject(item, updateInfo);
                    if (updateDetails.Count == 0)
                    {
                        continue;
                    }

                    foreach (var updateDetail in updateDetails.Where(_ => _.Status is not UpdateStatus.None))
                    {
                        updateDetail.PropertyName = $"{propName}[{index}].{updateDetail.PropertyName}";
                        updateDetail.OriginalContent = content;
                        totalChanges += updateDetail.TotalChanges;
                        propListUpdateResults.Add(updateDetail);
                    }
                }

                if (propListUpdateResults.Count <= 0)
                {
                    continue;
                }

                // if any item in property list fail to update => whole property consider as fail
                var failItems = propListUpdateResults.Where(_ => _.Status == UpdateStatus.Failure).ToList();
                if (failItems.Count > 0)
                {
                    updatePropResult.Status = UpdateStatus.Failure;
                    updatePropResult.Properties = failItems;
                    updatePropResult.Message = "Failed to update properties";
                    continue;
                }

                content.SetPropertyValue(property.Name, null);
                content.SetPropertyValue(property.Name, propertyValueList);
                updatePropResult.Status = UpdateStatus.Success;
                updatePropResult.TotalChanges = totalChanges;
                updatePropResult.Properties = propListUpdateResults;
            }
            catch (Exception e)
            {
                updatePropResult.Status = UpdateStatus.Failure;
                updatePropResult.Message = e.Message;
                _websiteLogger.Error(e, $"Update property list \"${property.Name}\" failed");
            }
        }

        return updateResults;
    }

    private IList<PropertyData> GetUpdateablePropertiesOfContent(IContent content)
    {
        var properties = GetUserDefinedProperties(content);
        return content.Property.Where(_ => properties.Any(s => s.Name == _.Name)).ToList();
    }

    private class EditModeContext : IDisposable
    {
        private readonly object? _contextMode;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public EditModeContext(IHttpContextAccessor httpContextAccessor)
        {
            if (httpContextAccessor.HttpContext == null)
            {
                throw new Exception("Must run in http context mode");
            }

            _httpContextAccessor = httpContextAccessor;
            _contextMode = httpContextAccessor.HttpContext.Items[RoutingConstants.ContextModeKey];
            httpContextAccessor.HttpContext.Items[RoutingConstants.ContextModeKey] = ContextMode.Edit;
        }

        public void Dispose()
        {
            _httpContextAccessor.HttpContext!.Items[RoutingConstants.ContextModeKey] = _contextMode;
        }
    }

    #endregion
}

public interface IUpdateContentsService
{
    List<UpdateContentInfo> UpdateContentsLinks(List<IUpdateInfo> updateInfos, bool forceUpdate = false,
        IList<string>? ignoreValidationErrorsIds = null, bool isTest = false);

    Task<ContentReference?> SaveHistory(UpdateReferencesResults results, object model);
}