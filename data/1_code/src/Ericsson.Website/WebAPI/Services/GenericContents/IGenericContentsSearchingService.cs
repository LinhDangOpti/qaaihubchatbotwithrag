using EPiServer.Core;
using Ericsson.Website.WebApi.Models;
using Ericsson.Website.WebApi.Models.Entities;

namespace Ericsson.Website.WebAPI.Services.GenericContents;

public interface IGenericContentsSearchingService
{
    public ListWithPagingModel<PublicContentModel> BuildApiModel(string lang, ContentReference blockId,
        ContentReference pageId);
}