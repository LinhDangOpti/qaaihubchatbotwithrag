using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using EPiServer.Data.Dynamic;
using Ericsson.Application.Contracts;
using Ericsson.Core;
using Ericsson.Core.Schedulers.Base;
using Ericsson.Core.Schedulers.CleanRecentlyPublishedItems;
using Ericsson.Core.Services.RecentlyChangedContents;
using Ericsson.Website.Plugins.MetadataGeneratorAddOn.Initialization.Jobs.ContentAnalysisWordCloud;
using Ericsson.Website.Plugins.RecentlyChangedContents.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Ericsson.Website.Plugins.RecentlyChangedContents
{
    [Authorize(Roles = Global.CmsRole.AuthorizedAdmin)]
    [Route("recently-changed-contents")]
    public class RecentlyChangedContentsController : Controller
    {
        private readonly IRecentlyChangedDdsService _recentlyChangedDdsService;
        private readonly IRecentlyChangedContentService _recentlyChangedContentService;
        private readonly IScheduledJobService _scheduledJobService;

        public RecentlyChangedContentsController(
            IRecentlyChangedDdsService recentlyChangedDdsService,
            IRecentlyChangedContentService recentlyChangedContentService, 
            IScheduledJobService scheduledJobService)
        {
            _recentlyChangedDdsService = recentlyChangedDdsService;
            _recentlyChangedContentService = recentlyChangedContentService;
            _scheduledJobService = scheduledJobService;
        }

        [Route("")]
        public ActionResult Index()
        {
            var model = CreateModel();
            ViewData["ScheduledJobs"] = _scheduledJobService.GetRelatedScheduledJobById(new List<string>()
            {
                CleanRecentlyChangedItemsJob.JobId,
                ContentAnalysisWordCloud.Guid
            });
            return View("~/Plugins/RecentlyChangedContents/Views/Index.cshtml", model);
        }

        [Route("")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Save(RecentlyChangedContentViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View("~/Plugins/RecentlyChangedContents/Views/Index.cshtml", model);
            }

            var settings = RecentlyChangeSettingsModel.CreateSettings(model.RecentlyChangeSettingsModel);
            _recentlyChangedDdsService.SaveSetting(settings);
            return RedirectToAction("Index");
        }

        [Route("update-job-status")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult UpdateJob(RecentlyChangedContentViewModel updateJobModels)
        {
            if (!ModelState.IsValid)
            {
                var model = CreateModel();
                return View("~/Plugins/RecentlyChangedContents/Views/Index.cshtml", model);
            }

            return RedirectToAction("Index");
        }

        [Route("reset-jobs-status")]
        public ActionResult ResetJobsStatus()
        {
            typeof(BaseJobExecutionInfoStore).GetStore().DeleteAll();
            return RedirectToAction("Index");
        }

        [Route("get-recently-data")]
        public async Task<ActionResult> GetRecentlyData()
        {
            var contents = await _recentlyChangedContentService.GetChangedContentsAsync(null, null);
            return Json(contents.OrderByDescending(_ => _.Id));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="typeName">full type name, including name space</param>
        /// <returns></returns>
        [Route("remove-dds-config")]
        public ActionResult RemoveDdsConfig(string typeName)
        {
            var store = DynamicDataStoreFactory.Instance.GetStore(typeName);
            store.DeleteAll();
            return Json(store.LoadAll());
        }
        
        /// <summary>
        /// 
        /// </summary>
        /// <param name="typeName">full type name, including name space</param>
        /// <returns></returns>
        [Route("get-dds-config")]
        public ActionResult GetDdsConfig(string typeName)
        {
            var store = DynamicDataStoreFactory.Instance.GetStore(typeName);
            return Json(store.LoadAll());
        }

        private RecentlyChangedContentViewModel CreateModel()
        {
            var settings = _recentlyChangedDdsService.GetOrCreateSetting();
            var model = new RecentlyChangedContentViewModel()
            {
                RecentlyChangeSettingsModel = RecentlyChangeSettingsModel.FromSettings(settings),
                JobRetryOnErrorStores = typeof(BaseJobExecutionInfoStore).GetStore()
                    .LoadAll<BaseJobExecutionInfoStore>().ToList(),
            };
            return model;
        }
    }
}