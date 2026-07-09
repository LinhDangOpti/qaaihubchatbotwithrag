using System.Linq;
using System.Threading.Tasks;
using EPiServer;
using EPiServer.Cms.Shell.UI.Rest;
using EPiServer.Core;
using Ericsson.Core.Models.Apis.Contents;
using Ericsson.Core.Services.ContextCacheBehaviors;
using Ericsson.Website.Extensions;
using Ericsson.Website.WebAPI.Attributes;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Ericsson.Website.WebAPI.Controllers;

[ApiController]
[JsonPascalCase]
// [JwtTokenAuthorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
[Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
[Route(ContentApiConstants.RouteBaseName)]
public class ContentController : ControllerBase
{

    private readonly IContentRepository _contentRepository;
    private readonly IContentChangeManager _contentChangeManager;

    public ContentController(IContentRepository contentRepository, IContentChangeManager contentChangeManager)
    {
        _contentRepository = contentRepository;
        _contentChangeManager = contentChangeManager;
    }

    [Route("")]
    public Task<ActionResult> Get(string contentId)
    {
        if (!_contentRepository.TryGet<IContent>(new ContentReference(contentId), out var content))
        {
            return Task.FromResult<ActionResult>(NotFound($"Content is not existed {contentId}"));
        }

        var responseData = new ContentDetailModel()
        {
            Name = content.Name,
            ContentId = content.ContentLink.ToString(),
            Properties = content.Property.ToDictionary(_=>_.Name, _=>_.Value?.ToString())
        };
        if (content is IChangeTrackable changeTrackable)
        {
            responseData.Saved = changeTrackable.Saved;
        }

        return Task.FromResult<ActionResult>(new JsonResult(responseData));
    }
    
    [Route("")]
    [HttpPatch]
    public Task<ActionResult> PatchContent([FromBody] PatchContentDetail contentDetail)
    {
        if (!_contentRepository.TryGet<IContent>(contentDetail.ContentId, out var content))
        {
            return Task.FromResult<ActionResult>(NotFound($"Content is not existed {contentDetail.ContentId}"));
        }


        using (new ContentCacheBehaviorScope(contentDetail.KeepModifiedDate))
        {
            var updateResult = _contentChangeManager.UpdateContentProperties(content.ContentLink, contentDetail.Properties, contentDetail.SaveAction);
            return Task.FromResult<ActionResult>(new JsonResult(updateResult));
        }
    }
}