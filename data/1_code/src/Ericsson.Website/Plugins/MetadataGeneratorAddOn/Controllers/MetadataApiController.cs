using EPiServer.ServiceLocation;
using Ericsson.Website.Plugins.MetadataGeneratorAddOn.Models;
using Ericsson.Website.Plugins.MetadataGeneratorAddOn.Services.GstWordCloud;
using Ericsson.Website.Plugins.MetadataGeneratorAddOn.Services.Handler;
using Ericsson.Website.Plugins.MetadataGeneratorAddOn.Services.Metadata;
using Ericsson.Website.WebApi.Controllers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Ericsson.Core;
using Ericsson.Website.Plugins.MetadataGeneratorAddOn.Helpers;
using Ericsson.Website.Plugins.MetadataGeneratorAddOn.Models.Apis;
using Ericsson.Website.Plugins.MetadataGeneratorAddOn.Models.Apis.Response;
using Ericsson.Website.Plugins.MetadataGeneratorAddOn.Models.Apis.Request;

namespace Ericsson.Website.Plugins.MetadataGeneratorAddOn.Controllers
{
    [Authorize(Roles = Global.CmsRole.AuthorizedAdmin)]
    [Route("api/metadata-keyword")]
    public class MetadataApiController : BaseApiController
    {
        private readonly IGstWordCloudService _metadataGeneratorService;
        private readonly IMetadataService _metadataService;

        public MetadataApiController(IGstWordCloudService metadataGeneratorService, IMetadataService metadataService)
        {
            _metadataGeneratorService = metadataGeneratorService;
            _metadataService = metadataService;
            PopulateWordCloudHelper.CheckIfPluginState();
        }

        [Route("checkRefresh")]
        public JsonResult CheckRefresh(string modifyDateString)
        {
            if (!DateTime.TryParse(modifyDateString, out DateTime modifyDate))
            {
                return new JsonResult(new { needRefresh = false });
            }
            var latestModifyDate = _metadataService.GetModifiedDate();
            var needUpdate = latestModifyDate > modifyDate.AddSeconds(1);

            return new JsonResult(new { needRefresh = needUpdate });
        }

        [HttpPost]
        [Route("bulkUpdateQueuePage")]
        public JsonResult BulkUpdateQueuePage([FromBody] UpdateRequest modifiedData)
        {
            var dataResponse = HttpContext.RequestServices.GetInstance<IBaseHandler<UpdateQPageModel, UpdateItemResult>>()?.GetResult(modifiedData);
            return new JsonResult(dataResponse);
        }

        [HttpPost]
        [Route("bulkDeleteQueuePage")]
        public JsonResult BulkDeleteQueuePage([FromBody] DeleteRequest modifiedData)
        {
            var dataResponse = HttpContext.RequestServices.GetInstance<IBaseHandler<DeleteQPageModel, DeleteItemResult>>()?.GetResult(modifiedData);
            return new JsonResult(dataResponse);
        }

        [HttpPost]
        [Route("generate-metadata")]
        public async Task<JsonResult> GenerateMetadata(IList<WordCloudRequestDetail> request)
        {
            var data = await _metadataGeneratorService.GenerateWordCloud(request, CancellationToken.None);
            return new JsonResult(data);
        }

    }
}
