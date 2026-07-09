using System;
using System.Globalization;
using EPiServer;
using EPiServer.Core;
using EPiServer.DataAccess;
using EPiServer.Filters;
using EPiServer.Security;
using EPiServer.ServiceLocation;
using Ericsson.Core.Models.Pages.Abstractions;
using Ericsson.Website.Plugins.MetadataGeneratorAddOn.Constants;
using Ericsson.Website.Plugins.MetadataGeneratorAddOn.Models.Apis;
using Ericsson.Website.Plugins.MetadataGeneratorAddOn.Models.Apis.Response;
using Ericsson.Website.Plugins.MetadataGeneratorAddOn.Models.DynamicStore;

namespace Ericsson.Website.Plugins.MetadataGeneratorAddOn.Services.Handler
{
    [ServiceConfiguration(Lifecycle = ServiceInstanceScope.Transient, ServiceType = typeof(IBaseHandler<UpdateQPageModel, UpdateItemResult>))]
    public class UpdateItemHandler : BaseHandler<UpdateQPageModel, UpdateItemResult>
    {
        private readonly IContentRepository _contentRepository;

        public UpdateItemHandler(IContentRepository contentRepository)
        {
            _contentRepository = contentRepository;
        }

        public override UpdateItemResult ModifiedItem(UpdateQPageModel item, ref DateTime modifiedDate)
        {
            var result = new UpdateItemResult()
            {
                ContentIdentify = item.ContentIdentify,
                ContentLinkId = item.ContentLinkId,
                StatusEnum = Status.None
            };
            try
            {
                var language = new CultureInfo(item.Language);
                var contentItem = _contentRepository.Get<PublicContentPage>(new ContentReference(item.ContentLinkId), language);
                var deleteFromQueue = false;
                if (contentItem != null)
                {
                    if (!FilterAccess.QueryDistinctAccessEdit(contentItem, AccessLevel.Edit))
                    {
                        result.Message = $"You dont have permisson to modify item {item}!!!";
                        result.StatusEnum = Status.Error;
                        return result;
                    }
                    var updateItem = contentItem.CreateWritableClone() as PublicContentPage;
                    if (item.Metadata == updateItem[MetadataConfigConstants.MetadataFieldName]?.ToString())
                    {
                        result.StatusEnum = Status.Success;
                        result.Message = "Word cloud isn't changed, no need to update";
                        return result;
                    }
                    updateItem.SetValue(MetadataConfigConstants.MetadataFieldName, item.Metadata);
                    _contentRepository.Save(updateItem, MetadataSettingModel?.ForcePublish == true
                        ? SaveAction.SkipValidation | SaveAction.Publish
                        : SaveAction.Publish, AccessLevel.NoAccess);
                    deleteFromQueue = MetadataService.DeleteQueuePage(new MetadataModel()
                    {
                        Language = contentItem.Language.Name,
                        ContentLink = contentItem.ContentLink.ToReferenceWithoutVersion().ToString()
                    }, ref modifiedDate);

                    result.Message = $"Update success item {item}";
                    result.StatusEnum = Status.Success;

                    return result;
                }
                result.Message = "Item not found!!!";
            }
            catch (Exception e)
            {
                result.Message = $"Error on save {e.Message}";
            }

            result.StatusEnum = Status.Error;
            return result;

        }
    }
}
