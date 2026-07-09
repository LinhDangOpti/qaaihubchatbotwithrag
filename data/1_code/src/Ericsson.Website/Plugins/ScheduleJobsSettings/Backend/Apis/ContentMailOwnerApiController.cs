using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EPiServer.DataAbstraction;
using EPiServer.Find.Helpers;
using Ericsson.Core;
using Ericsson.Core.Models.Dds;
using Ericsson.Core.Models.Pages.Abstractions;
using Ericsson.Core.Services.Interfaces.Dds;
using Ericsson.Core.WebApi.Helpers;
using Ericsson.Website.Plugins.ScheduleJobsSettings.Backend.Models.ContentMailOwners;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using static Ericsson.Website.Plugins.ScheduleJobsSettings.Backend.Models.ContentMailOwners.ContentMailSettingResponse;

namespace Ericsson.Website.Plugins.ScheduleJobsSettings.Backend.Apis
{
    [ApiController]
    [Authorize(Roles = Global.CmsRole.AuthorizedAdmin)]
    [Route($"api/{MainApiRoute}")]
    public class ContentMailOwnerApiController : Controller
    {

        public const string MainApiRoute = "content-mail-owner";
        private readonly IBaseDdsService<ContentOwnerMailDds> _contentMailDdsService;
        private readonly IContentTypeRepository _contentTypeRepository;
        private readonly ILanguageBranchRepository _languageBranchRepository;

        public ContentMailOwnerApiController(IBaseDdsService<ContentOwnerMailDds> contentMailDdsService,
         IContentTypeRepository contentTypeRepository, ILanguageBranchRepository languageBranchRepository)
        {
            _contentMailDdsService = contentMailDdsService;
            _contentTypeRepository = contentTypeRepository;
            _languageBranchRepository = languageBranchRepository;
        }

        [Route("")]
        public Task<JsonResult> GetContentOwnerMailSettings()
        {
            var settings = _contentMailDdsService.ListAll().FirstOrDefault();
            if (settings == null)
            {
                settings = ContentOwnerMailDds.Default();
            }

            var types = _contentTypeRepository.List()
            .Where(t => typeof(PublicContentPage).IsAssignableFrom(t.ModelType))
            .OrderBy(m => m.LocalizedName)
            .Select(t => new TypeInfo
            {
                Id = t.ID,
                Name = t.LocalizedName
            });
            var languages = _languageBranchRepository.ListEnabled().OrderBy(l => l.Name)
                .Select(l => new LanguageInfo()
                {
                    Id = l.LanguageID,
                    Name = l.Name
                });

            var response = new ContentMailSettingResponse()
            {

                Settings = settings,
                Config = new PageSettings()
                {
                    ContentTypes = types,
                    Languages = languages
                }
            };
            return AppResultHelper.FromSuccess(response);
        }

        [Route("save-add-mail-settings")]
        public Task<JsonResult> SaveAddContentOwnerMailSettings(AddMailOwner settings)
        {
            if (!ModelState.IsValid)
            {
                var message = new StringBuilder();

                var errorList = ModelState.Where(m =>
                    m.Value.ValidationState == Microsoft.AspNetCore.Mvc.ModelBinding.ModelValidationState.Invalid);
                errorList.ForEach(error =>
                {
                    var currentErrorList = error.Value.Errors.SelectMany(m => m.ErrorMessage);
                    message.AppendLine($"{error.Key} - {string.Join(",", currentErrorList)}");
                });
                return AppResultHelper.FromError(message.ToString());
            }

            var dbSettings = _contentMailDdsService.ListAll().FirstOrDefault() ?? new ContentOwnerMailDds();

            dbSettings.JobMode = JobMode.Add;
            dbSettings.AddMailOwnerConfig = settings;


            _contentMailDdsService.Save(dbSettings);
            return AppResultHelper.FromSuccess(new { });
        }

        [Route("save-switch-mail-settings")]
        public Task<JsonResult> SaveSwitchContentOwnerMailSettings(SwitchMailOwner settings)
        {
            if (!ModelState.IsValid)
            {
                var message = new StringBuilder();

                var errorList = ModelState.Where(m =>
                    m.Value.ValidationState == Microsoft.AspNetCore.Mvc.ModelBinding.ModelValidationState.Invalid);
                errorList.ForEach(error =>
                {
                    var currentErrorList = error.Value.Errors.SelectMany(m => m.ErrorMessage);
                    message.AppendLine($"{error.Key} - {string.Join(",", currentErrorList)}");
                });
                return AppResultHelper.FromError(message.ToString());
            }

            var dbSettings = _contentMailDdsService.ListAll().FirstOrDefault() ?? new ContentOwnerMailDds();

            dbSettings.JobMode = JobMode.Switch;
            dbSettings.SwitchMailOwnerConfig = settings;


            _contentMailDdsService.Save(dbSettings);
            return AppResultHelper.FromSuccess(new { });
        }

    }
}
