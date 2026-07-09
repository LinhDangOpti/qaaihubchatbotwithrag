using EPiServer.ServiceLocation;
using System;
using Ericsson.Website.Plugins.MetadataGeneratorAddOn.Models.DynamicStore;
using Ericsson.Website.Plugins.MetadataGeneratorAddOn.Models.Apis;
using Ericsson.Website.Plugins.MetadataGeneratorAddOn.Models.Apis.Response;

namespace Ericsson.Website.Plugins.MetadataGeneratorAddOn.Services.Handler
{
    [ServiceConfiguration(Lifecycle = ServiceInstanceScope.Transient, ServiceType = typeof(IBaseHandler<DeleteQPageModel, DeleteItemResult>))]
    public class DeleteItemHandler : BaseHandler<DeleteQPageModel, DeleteItemResult>
    {
        public override DeleteItemResult ModifiedItem(DeleteQPageModel item, ref DateTime modifiedDate)
        {
            var deleted = MetadataService.DeleteQueuePage(new MetadataModel()
            {
                ContentLink = item.ContentLinkId,
                Language = item.Language
            }, ref modifiedDate);

            var result = new DeleteItemResult()
            {
                ContentIdentify = item.ContentIdentify,
                ContentLinkId = item.ContentLinkId,
                Message = deleted ? "" : "Fail",
                StatusEnum = deleted ? Status.Success : Status.Error
            };
            return result;
        }
    }
}
