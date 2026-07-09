using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using EPiServer;
using EPiServer.Core;
using EPiServer.DataAbstraction;
using Ericsson.Core;
using Ericsson.Core.Helpers;
using Ericsson.Core.Models.Dds;
using Ericsson.Core.Models.Media;
using Ericsson.Core.Models.UpdateContentReferences;
using Ericsson.Core.Schedulers.ReplaceLinksJobs;
using Ericsson.Core.Services.ContentsUpdate.Models.Externals;
using Ericsson.Core.Services.ContentsUpdate.Models.Internals;
using Ericsson.Core.Services.UpdateContentServices;
using Ericsson.Website.Plugins.RelatedContentsAddon.Backend.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace Ericsson.Website.Plugins.RelatedContentsAddon.Backend.Controllers
{
    [Route($"addons/{RelatedContentConstants.MainApiRoute}")]
    [Authorize(Roles = Global.CmsRole.AuthorizedAdmin)]
    public class RelatedContentAddonController : Controller
    {
        public const string MainRoute = "server-cache-control";
        private readonly IContentRepository _contentRepository;
        private readonly ILinkChangesStoreService _linkChangesStoreService;
        private readonly IScheduledJobRepository _scheduledJobRepository;

        public RelatedContentAddonController(IContentRepository contentRepository,
            ILinkChangesStoreService linkChangesStoreService, IScheduledJobRepository scheduledJobRepository)
        {
            _contentRepository = contentRepository;
            _linkChangesStoreService = linkChangesStoreService;
            _scheduledJobRepository = scheduledJobRepository;
        }

        [Route("")]
        public IActionResult Index()
        {
            return View("~/Plugins/RelatedContentsAddon/Views/Index.cshtml");
        }


        [Route("history")]
        public async Task<IActionResult> History(ContentReference logId)
        {
            var relatedContentFolder =
                ContentReference.GlobalBlockFolder.GetOrCreateChildNode<ContentAssetFolder>(RelatedContentConstants
                    .RelatedContentsFolderName);

            var jsonFolder = relatedContentFolder.ContentLink.GetOrCreateChildNode<ContentAssetFolder>(
                RelatedContentConstants.HistoryFolderName);
            var allChildren = _contentRepository.GetChildren<GenericMedia>(jsonFolder.ContentLink)
                .OrderByDescending(_ => _.Saved).ToList();
            var model = new HistoryViewModel()
            {
                LogIds = allChildren
                    .Select(_ => new LogLinkInfo()
                    {
                        Url = $"/addons/{RelatedContentConstants.MainApiRoute}/history?logId={_.ContentLink.ID}",
                        LogId = _.ContentLink,
                        Name = _.Name,
                    }).ToList()
            };

            var activeLogMedia = ContentReference.IsNullOrEmpty(logId)
                ? null
                : allChildren.FirstOrDefault(x => x.ContentLink.ID == logId.ID);
            if (activeLogMedia != null)
            {
                string logData;
                await using (var stream = activeLogMedia.BinaryData.OpenRead())
                {
                    using (var streamReader = new StreamReader(stream))
                    {
                        logData = await streamReader.ReadToEndAsync();
                    }
                }

                if (!string.IsNullOrWhiteSpace(logData))
                {
                    var activeLog = JsonConvert.DeserializeObject<HistoryInfoModel>(logData);
                    model.ActiveHistory = new HistoryDetailViewModel()
                    {
                        UpdateReferencesResults = activeLog.UpdateReferencesResults,
                        UpdateRequest = activeLog.UpdateRequestInfo?.GetData(),
                        UpdateRequestData = activeLog.UpdateRequestInfo?.JsonData
                    };
                }
            }

            return View("~/Plugins/RelatedContentsAddon/Views/History.cshtml", model);
        }


        [Route("schedule-job-queue-list")]
        public async Task<IActionResult> ScheduleJobQueueList()
        {
            var model = new ScheduleJobQueueViewModel();
            var links = _linkChangesStoreService.GetLinksConfig()
                .Select(s =>
                {
                    UpdateRequestModel requestModel;
                    switch (s)
                    {
                        case ExternalLinkChangesConfiguration externalLinkChangesConfiguration:
                            requestModel = new ScheduleJobQueueDetailExternalViewModel
                            {
                                ReplacementMode = externalLinkChangesConfiguration.ReplacementMode,
                                ForceUpdate = externalLinkChangesConfiguration.ForceUpdate,
                                IgnoreValidationErrorIds = externalLinkChangesConfiguration.IgnoreValidationErrorIds,
                                From = externalLinkChangesConfiguration.ReplaceFrom,
                                To = externalLinkChangesConfiguration.ReplaceTo,
                                ContentIds = externalLinkChangesConfiguration.RelatedContentReferences.ToArray(),
                                IsTest = false,
                                LinkType = externalLinkChangesConfiguration.LinkType,
                                CreatedBy = s.ChangedBy,
                                CreatedDate = s.CreatedDate,
                            };
                            break;
                        default:
                            var internalLinkChangesConfiguration = (InternalLinkChangesConfiguration) s;

                            requestModel = new ScheduleJobQueueDetailInternalViewModel
                            {
                                ForceUpdate = internalLinkChangesConfiguration.ForceUpdate,
                                IgnoreValidationErrorIds = internalLinkChangesConfiguration.IgnoreValidationErrorIds,
                                From = internalLinkChangesConfiguration.ReplaceFromGuid,
                                To = internalLinkChangesConfiguration.ReplaceToGuid,
                                ContentIds = internalLinkChangesConfiguration.RelatedContentReferences.ToArray(),
                                IsTest = false,
                                LinkType = internalLinkChangesConfiguration.LinkType,
                                CreatedBy = s.ChangedBy,
                                CreatedDate = s.CreatedDate,
                            };
                            break;
                    }

                    return requestModel;
                }).ToList();

            model.JobQueueDetailViewModels = links;
            var job = _scheduledJobRepository.Get(Guid.Parse(ReplaceLinksScheduleJob.JobGuid));
            model.NextRun = job.NextExecutionUTC;

            return View("~/Plugins/RelatedContentsAddon/Views/ScheduleJobQueue.cshtml", model);
        }
    }
}