using EPiServer.Core;
using Ericsson.Website.WebApi.Models;
using Ericsson.Website.WebApi.Models.Entities;

namespace Ericsson.Website.WebAPI.Services.AutomatedContents;

public interface IAutomatedHighlightSearchingService
{
    public ListWithPagingModel<PublicContentModel> BuildApiModel(string lang, ContentReference blockId,
        ContentReference pageId);
}