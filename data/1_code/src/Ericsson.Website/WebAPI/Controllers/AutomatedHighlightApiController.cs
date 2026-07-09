using EPiServer.Core;
using Ericsson.Core.WebApi.Attributes;
using Ericsson.Website.WebAPI.Attributes;
using Ericsson.Website.WebAPI.Services.AutomatedContents;
using Microsoft.AspNetCore.Mvc;

namespace Ericsson.Website.WebAPI.Controllers;

[ConvertApiModel]
public class AutomatedHighlightApiController : BaseListingApiController
{
    private readonly IAutomatedHighlightSearchingService _automatedHighlightSearchingService;

    public AutomatedHighlightApiController(IAutomatedHighlightSearchingService automatedHighlightSearchingService)
    {
        _automatedHighlightSearchingService = automatedHighlightSearchingService;
    }

    /// <summary>
    /// Gets the generic contents (public content pages). This API call is used by Automated Highlight Block.
    /// </summary>
    /// <param name="lang">The language.</param>
    /// <param name="blockId">The block identifier (content reference Id).</param>
    /// <param name="pageId"></param>
    /// <returns></returns>
    [Route("api/getGenericContentsAutomated")]
    [HttpGet]
    [CacheHeadersFilter(ClientTimeSpan = 60)]
    public IActionResult GetGenericContentsAutomated([FromQuery] string lang, [FromQuery] ContentReference blockId,
        [FromQuery] ContentReference pageId)
    {
        var data = _automatedHighlightSearchingService.BuildApiModel(lang, blockId, pageId);
        return Ok(data);
    }
}