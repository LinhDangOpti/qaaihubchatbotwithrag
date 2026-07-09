using System.Net;
using EPiServer;
using EPiServer.Core;
using Ericsson.Core.Business.Extensions;
using Ericsson.Core.Exceptions;
using Ericsson.Core.Helpers;
using Ericsson.Core.Models.Apis.EditorGUIs;
using Ericsson.Core.Models.Media;
using Ericsson.Core.Services.Interfaces.Configuration;
using Ericsson.Core.WebApi.Attributes;
using Ericsson.Website.WebApi.Controllers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Qbank.Connector.EpiCore.Extend.Models;

namespace Ericsson.Website.WebAPI.Controllers;

/// <summary>
/// This API is used in EditorGUI to get, set some custom data which is not support by default CMS 
/// </summary>
[Authorize(Roles = "Authenticated")]
[Route("editor-gui")]
public class EditorGuiController : CommonBaseApiController
{
    private readonly IContentLoader _contentLoader;
    private readonly ISettingRepository  _settingRepository;

    public EditorGuiController(IContentLoader contentLoader, ISettingRepository settingRepository)
    {
        _contentLoader = contentLoader;
        _settingRepository = settingRepository;
    }

    /// <summary>
    /// Get QBankID from image itself. This will be used in EditorGUI to show QBankID above each image picker
    /// </summary>
    /// <param name="contentId"></param>
    /// <returns></returns>
    [Route("qbanks/{contentId}")]
    [HttpGet]
    [CacheHeadersFilter(ClientTimeSpan = 60)]
    public IActionResult GetQBankId([FromRoute]ContentReference contentId)
    {
        if (!_contentLoader.TryGet<QBankMedia>(contentId, out var qbankMedia))
        {
           throw new ApiException("Could not find content with id " + contentId, HttpStatusCode.NotFound);
        }  
        var result = new QBankExtraInformationResponse
        {
            HasAiTags = false,
            MediaId = 0
        };
        result.MediaId = qbankMedia.QBankMediaId;
        result.HasAiTags = (qbankMedia as MyQbankMedia).HasAiTags();
        result.WatermarkIconUrl = _settingRepository.SiteSettings.QBankWatermarkIcon?.GetFriendlyUrl();
        return Success(result);
    }
}