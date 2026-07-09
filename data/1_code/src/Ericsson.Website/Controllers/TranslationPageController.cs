using EPiServer;
using EPiServer.Core;
using EPiServer.Web;
using Ericsson.Core.Business.Rendering;
using Ericsson.Core.Models.Pages.Abstractions;
using Ericsson.Core.Models.Translation;
using Ericsson.Core.Services.Interfaces.Translation;
using Microsoft.AspNetCore.Mvc;

namespace Ericsson.Website.Controllers;

[Route("translation")]
public class TranslationPageController : Controller
{
    private readonly IContentLoader _contentLoader;
    private readonly ITranslationPropertyService _translationPropertyService;
    
    public TranslationPageController(IContentLoader contentLoader, 
        ITranslationPropertyService translationPropertyService)
    {
        _contentLoader = contentLoader;
        _translationPropertyService = translationPropertyService;
    }

    [HttpGet("{id}")]
    public IActionResult Index(ContentReference id)
    {
        if (!IsEditHost())
        {
            return Forbid();
        }
        
        if (!_contentLoader.TryGet<PublicContentPage>(id, out var content))
        {
            return NotFound();
        }
        
        // If current content is not in master language, load the master language version
        if (!Equals(content.MasterLanguage, content.Language))
        {
            content = _contentLoader.Get<PublicContentPage>(id, content.MasterLanguage);
        }

        var props = _translationPropertyService.ExtractProperties(content);
        var contentTranslation = new ContentDisplay()
        {
            ContentName = content.Name,
            ContentId = content.ContentLink.ID,
            Properties = props
        };
        return View($"{TemplateCoordinator.PagesFolder}Translation.cshtml", contentTranslation);
    }
    
    /// <summary>
    /// Prevent user from accessing translation page on live site by checking if current host is edit host
    /// </summary>
    /// <returns>boolean</returns>
    private bool IsEditHost()
    {
        var hostDefinition = SiteDefinition.Current.GetHost(HttpContext.Request.Host.Value, false);
        return hostDefinition.Type == HostDefinitionType.Edit;
    }
}