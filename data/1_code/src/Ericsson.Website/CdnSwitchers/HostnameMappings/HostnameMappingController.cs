using AutoMapper;
using Ericsson.Core.Services.Interfaces.CdnSwitchers;
using Ericsson.Website.Plugins;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace Ericsson.Website.CdnSwitchers.HostnameMappings
{
    /// <summary>
    /// Api used to handle mapping old host name to new host name 
    /// </summary>
    [Authorize(Roles = "Administrators, WebAdmins, CmsAdmins")]
    [Route("[controller]/[action]")]
    [ApiController]
    public class HostnameMappingController : Controller
    {
        private readonly IHostnameMappingReadService _hostnameMappingReadService;
        private readonly IHostnameMappingWriteService _hostnameMappingWriteService;
        private readonly IMapper _mapper;

        public HostnameMappingController(
            IMapper mapper,
            IHostnameMappingReadService hostnameMappingReadService,
            IHostnameMappingWriteService hostnameMappingWriteService)
        {
            _mapper = mapper;
            _hostnameMappingReadService = hostnameMappingReadService;
            _hostnameMappingWriteService = hostnameMappingWriteService;
        }

        [HttpGet]
        public IActionResult Index()
        {
            return View("~/CdnSwitchers/HostnameMappings/Views/Index.cshtml");
        }

        [HttpGet]
        public async Task<JsonResult> Get()
        {
            return Json(new GenericResponseModel<object>(await _hostnameMappingReadService.GetAllMappingAsync()));
        }

        [HttpGet]
        [Route("{id}")]
        public async Task<JsonResult> Get(int id)
        {
            return Json(new GenericResponseModel<object>(await _hostnameMappingReadService.GetMappingAsync(id)));
        }

        [HttpPost]
        public async Task<JsonResult> Post([FromBody] HostnameMappingAddModel model)
        {
            int outId = await _hostnameMappingWriteService.AddAsync(_mapper.Map(model, new HostnameMappingAddInput
            {
                LastModifiedBy = User.Identity.Name,
            }));

            return Json(new GenericResponseModel<object>
            {
                IsSuccess = outId > 0,
                Message = outId > 0 ? string.Empty : $"Some errors occurred. Could not add a new hostname mapping.",
                Data = outId,
            });
        }

        [HttpPut]
        public async Task<JsonResult> Put([FromBody] HostnameMappingUpdateModel model)
        {
            bool result = await _hostnameMappingWriteService.UpdateAsync(_mapper.Map(model, new HostnameMappingUpdateInput
            {
                LastModifiedBy = User.Identity.Name,
            }));

            return Json(new GenericResponseModel<object>
            {
                IsSuccess = result,
                Message = result ? string.Empty : $"Some errors occurred. Could not update record with id = '{model.Id}.'"
            });
        }

        [HttpDelete]
        [Route("{id}")]
        public async Task<JsonResult> Delete(int id)
        {
            bool result = await _hostnameMappingWriteService.DeleteAsync(id);
            return Json(new GenericResponseModel<object>
            {
                IsSuccess = result,
                Message = result ? string.Empty : $"Some errors occurred. Could not delete record with id = '{id}'."
            });
        }
    }
}
