using EPiServer.Core;
using Ericsson.Core.WebApi.Attributes;
using Ericsson.Website.WebAPI.Attributes;
using Ericsson.Website.WebAPI.Services.GenericContents;
using Microsoft.AspNetCore.Mvc;

namespace Ericsson.Website.WebAPI.Controllers;

[ConvertApiModel]
public class GenericContentsApiController : BaseListingApiController
{
    private readonly IGenericContentsSearchingService _genericContentsSearchingService;

    public GenericContentsApiController(IGenericContentsSearchingService genericContentsSearchingService)
    {
        _genericContentsSearchingService = genericContentsSearchingService;
    }

    /// <summary>
    /// Gets the generic contents (public content pages). This API call is used by Automated Highlight Block.
    /// </summary>
    /// <param name="lang">The language.</param>
    /// <param name="blockId">The block identifier (content reference Id).</param>
    /// <param name="pageId"></param>
    /// <returns></returns>
    [Route("api/getGenericContents")]
    [HttpGet]
    [CacheHeadersFilter(ClientTimeSpan = 60)]
    public IActionResult GetGenericContentsAutomated([FromQuery] string lang, [FromQuery] ContentReference blockId,
        [FromQuery] ContentReference pageId)
    {
        var data = _genericContentsSearchingService.BuildApiModel(lang, blockId, pageId);
        return Ok(data);
    }
}