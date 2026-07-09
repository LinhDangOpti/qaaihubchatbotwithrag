using Ericsson.Core.Models.ViewModels.Blocks.GenericSearch;
using Ericsson.Core.Services.Implementations.Caching;
using Ericsson.Core.Services.Search.GenericSearch;
using Ericsson.Core.WebApi.Attributes;
using Ericsson.Core.WebApi.Models;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using Global = Ericsson.Core.Global;

namespace Ericsson.Website.WebApi.Controllers
{
    /// <summary>
    /// API controller for generic contents via ajax calls.
    /// </summary>
    /// <seealso cref="Ericsson.Website.WebApi.Controllers.BaseApiController" />
    public class GenericBlockSearchController : BaseApiController
    {

        private readonly IGenericSearchService<GenericSearchItem> _genericSearchService;

        public GenericBlockSearchController(IGenericSearchService<GenericSearchItem> genericSearchService)
        {
            _genericSearchService = genericSearchService;
        }

        [Route("api/searchGenericContent")]
        [HttpGet]
        [CacheHeadersFilter(ClientTimeSpan = 60)]
        public async Task<IActionResult> SearchGenericContents(string blockId, string language, int pageNumber = 1, string searchText = "")
        {
            var searchContents = await _genericSearchService.Search(blockId, searchText, pageNumber, language);
            return new CamelJsonResult(searchContents);
        }
    }
}