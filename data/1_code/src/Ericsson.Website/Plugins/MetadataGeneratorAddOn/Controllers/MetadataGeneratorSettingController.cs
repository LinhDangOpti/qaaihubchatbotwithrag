using System;
using EPiServer.DataAbstraction;
using Ericsson.Website.Plugins.MetadataGeneratorAddOn.Models;
using Ericsson.Website.Plugins.MetadataGeneratorAddOn.Services.MetadataSetting;
using Ericsson.Website.Plugins.MetadataGeneratorAddOn.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using EPiServer;
using EPiServer.Core;
using EPiServer.Find.Cms;
using EPiServer.ServiceLocation;
using Ericsson.Application.Contracts;
using Ericsson.Core;
using Ericsson.Core.Models.Pages.Abstractions;
using Ericsson.Core.Services.EriRelatedLinkServices;
using Ericsson.Website.Plugins.MetadataGeneratorAddOn.Helpers;
using Ericsson.Website.Plugins.MetadataGeneratorAddOn.Initialization.Jobs;
using Ericsson.Website.Plugins.MetadataGeneratorAddOn.Initialization.Jobs.PopulateWordCloud;

namespace Ericsson.Website.Plugins.MetadataGeneratorAddOn.Controllers
{
    [Authorize(Roles = Global.CmsRole.AuthorizedAdmin)]
    [Route("metadataConfiguration/[action]")]
    public class MetadataGeneratorSettingController : Controller
    {
        private readonly ILanguageBranchRepository _languageBranchRepository;
        private readonly IMetadataSettingService _metadataSettingService;
        private readonly IContentRepository _contentRepository;
        private readonly IContentTypeRepository _contentTypeRepository;
        private readonly IScheduledJobService _scheduledJobService;

        private readonly List<string> _relatedJobs = new()
        {
            MetadataPopulateWordCloudJob.JobId,
            MetadataCleanJob.JobId
        };

        public MetadataGeneratorSettingController(
            ILanguageBranchRepository languageBranchRepository, 
            IMetadataSettingService metadataSettingService, 
            IContentRepository contentRepository, 
            IContentTypeRepository contentTypeRepository, 
            IScheduledJobService scheduledJobService)
        {
            _languageBranchRepository = languageBranchRepository;
            _metadataSettingService = metadataSettingService;
            _contentRepository = contentRepository;
            _contentTypeRepository = contentTypeRepository;
            _scheduledJobService = scheduledJobService;
        }


        public ActionResult Index(string returnUrl = null)
        {
            var settings = _metadataSettingService.GetSettingModel(true);

            var model = new MetadataConfigViewModel()
            {
                ReturnUrl = returnUrl,
                Settings = settings,
            };
            var totalDescendants = CountDescendants(model.Settings);
            ViewBag.TotalDescendants = totalDescendants;
            ViewData["ScheduledJobs"] = _scheduledJobService.GetRelatedScheduledJobById(_relatedJobs);

            return View("~/Plugins/MetadataGeneratorAddOn/Views/MetadataSettings.cshtml", model);
        }

        [HttpPost]
        public ActionResult Index(MetadataConfigViewModel model)
        {
            var totalDescendants = CountDescendants(model.Settings);
            ViewBag.TotalDescendants = totalDescendants;
            if (!ModelState.IsValid)
            {
                return View("~/Plugins/MetadataGeneratorAddOn/Views/MetadataSettings.cshtml", model);
            }


            if (totalDescendants > 10000)
            {
                ModelState.AddModelError(nameof(model.Settings.OnlyGenerateNoWordCloudPage),
                    $"Root Id includes {totalDescendants} pages with current configuration, limitation per running is 1000 pages, please select smaller root folder");
                return View("~/Plugins/MetadataGeneratorAddOn/Views/MetadataSettings.cshtml", model);
            }

            var metadataGeneratorDdsSetting = _metadataSettingService.UpdateOrCreateSettings(model.Settings);
            if (metadataGeneratorDdsSetting != null)
            {
                ViewData["successfully"] = "OK";
                return !string.IsNullOrWhiteSpace(model.ReturnUrl)
                    ? Redirect(model.ReturnUrl)
                    : Index("");
            }

            ModelState.AddModelError("", "Save Error");
            return View("~/Plugins/MetadataGeneratorAddOn/Views/MetadataSettings.cshtml", model);
        }

        private long CountDescendants(MetadataSettingModel settings)
        {
            try
            {
                var rootId = new ContentReference(settings.RootIdForGeneratingJob);
                
                var eriRelatedLinkService = ServiceLocator.Current.GetInstance<IEriRelatedLinkService>();
                var generatingTypes = PopulateWordCloudHelper.GetGeneratingTypesFromSettings(settings);
           
                var ids = eriRelatedLinkService.GetDescendantShortInfo(rootId, generatingTypes);

                var contentLinks = ids.Select(_ => _.ContentLink).ToList();
                contentLinks.Add(rootId);
                var items = _contentRepository.GetItems(contentLinks, new CultureInfo("en"))
                    .OfType<PublicContentPage>()
                    .Where(p => p is { Status: VersionStatus.Published, StopPublish: null })
                    .Where(p => p.RolesWithReadAccess().Contains("Everyone"))
                    .Where(p => !p.PreventJobRegenerateWordCloud)
                    .Where(p => !settings.OnlyGenerateNoWordCloudPage ||
                                string.IsNullOrWhiteSpace(p.MetaKeywordWordCloud)).ToList();
                
                return items.Count;

            }
            catch (Exception e)
            {
                return 0;
            }

        }

    }

}