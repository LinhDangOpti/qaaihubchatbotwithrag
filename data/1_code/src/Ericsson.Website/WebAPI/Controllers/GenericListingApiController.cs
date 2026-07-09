using EPiServer;
using EPiServer.Core;
using EPiServer.Framework.Localization;
using Ericsson.Core.Models.Pages;
using Ericsson.Core.WebApi.Attributes;
using Ericsson.Core.WebApi.Models.GenericList;
using Ericsson.Website.WebApi.Models;
using Ericsson.Website.WebApi.Models.Entities;
using Ericsson.Website.WebAPI.Services.GenericList;
using Microsoft.AspNetCore.Mvc;

namespace Ericsson.Website.WebAPI.Controllers
{
    public class GenericListingApiController : BaseListingApiController
    {
        private readonly IGenericListingService _genericListingService;
        private readonly IContentRepository _contentRepository;

        public GenericListingApiController(IGenericListingService genericListingService, IContentRepository contentRepository)
        {
            _genericListingService = genericListingService;
            _contentRepository = contentRepository;
        }

        /// <summary>
        /// Gets the generic pages (public content pages). This API call is used by Generic List Page.
        /// </summary>
        /// <param name="genericListingRequest"></param>
        /// <returns></returns>
        [Route("api/getGenericPagesExtend")]
        [HttpGet]
        [CacheHeadersFilter(ClientTimeSpan = 60)]
        public IActionResult GetGenericPagesExtend([FromQuery] GenericListingRequest genericListingRequest)
        {
            if (!_contentRepository.TryGet<GenericListPage>(new ContentReference(genericListingRequest.PageId),
                    out var genericListPage))
            {
                var model = ListWithPagingModel<PublicContentModel>.ErrorResult(string.Format(
                    LocalizationService.Current.GetString("/apimessages/genericlistpagefailed"),
                    genericListingRequest.PageId));

                return Ok(model);
            }

            var result = _genericListingService.BuildApiModel(genericListingRequest, genericListPage);

            return Ok(result);
        }
    }
}