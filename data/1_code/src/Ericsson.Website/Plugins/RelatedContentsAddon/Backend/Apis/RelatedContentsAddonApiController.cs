using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using EPiServer;
using EPiServer.Cms.Shell.UI.Rest.Models;
using EPiServer.Core;
using EPiServer.DataAbstraction;
using EPiServer.Web;
using Ericsson.Core;
using Ericsson.Core.Helpers;
using Ericsson.Core.Injection.Shell;
using Ericsson.Core.Models;
using Ericsson.Core.Models.Dds;
using Ericsson.Core.Models.UpdateContentReferences;
using Ericsson.Core.Schedulers.ReplaceLinksJobs;
using Ericsson.Core.Services.ContentsUpdate;
using Ericsson.Core.Services.ContentsUpdate.Models.Bases;
using Ericsson.Core.Services.ContentsUpdate.Models.Externals;
using Ericsson.Core.Services.ContentsUpdate.Models.Internals;
using Ericsson.Core.Services.ContentsUpdate.Models.UpdateResults;
using Ericsson.Core.Services.Interfaces.Configuration;
using Ericsson.Core.Services.UpdateContentServices;
using Ericsson.Core.WebApi.Helpers;
using Ericsson.Website.Plugins.RelatedContentsAddon.Backend.Models;
using Ericsson.Website.WebApi.Controllers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using UpdateStatus = Ericsson.Core.Services.ContentsUpdate.Models.Bases.UpdateStatus;

namespace Ericsson.Website.Plugins.RelatedContentsAddon.Backend.Apis
{
    [Authorize(Roles = Global.CmsRole.AuthorizedAdmin)]
    [Route($"api/addons/{RelatedContentConstants.MainApiRoute}")]
    public class RelatedContentsAddonApiController : CommonApiController
    {
        private readonly CustomReferencedContentResolver _referencedContentResolver;
        private readonly IUpdateContentsService _updateContentsService;
        private readonly IContentRepository _contentRepository;
        private readonly ISettingRepository _settingRepository;
        private readonly IContentTypeRepository _contentTypeRepository;
        private readonly ILinkChangesStoreService _linkChangesStoreService;
        private readonly IScheduledJobRepository _scheduledJobRepository;
        private readonly ISiteDefinitionResolver _siteDefinitionResolver;

        public RelatedContentsAddonApiController(CustomReferencedContentResolver referencedContentResolver,
            IUpdateContentsService updateContentsService, IContentRepository contentRepository,
            ISettingRepository settingRepository, IContentTypeRepository contentTypeRepository,
            ILinkChangesStoreService linkChangesStoreService, IScheduledJobRepository scheduledJobRepository,
            ISiteDefinitionResolver siteDefinitionResolver)
        {
            _referencedContentResolver = referencedContentResolver;
            _updateContentsService = updateContentsService;
            _contentRepository = contentRepository;
            _settingRepository = settingRepository;
            _contentTypeRepository = contentTypeRepository;
            _linkChangesStoreService = linkChangesStoreService;
            _scheduledJobRepository = scheduledJobRepository;
            _siteDefinitionResolver = siteDefinitionResolver;
        }

        [HttpPost]
        [Route("query-internal-related-links")]
        public Task<JsonResult> QueryInternalRelatedContents(QueryInternalRelatedParams model)
        {
            if (model.ContentId.IsNullOrEmpty())
            {
                throw new Exception("Content reference is not null or empty");
            }

            var contentTypeList = _contentTypeRepository.List().ToList();
            var pagingData =
                _referencedContentResolver.GetReferences(model.ContentId, false, model.PageNumber, model.PageSize);
            var results = new PagingModel<RelatedInfoModel>
            {
                Items = pagingData.Items.Select(s => MapRelatedInfos(s, contentTypeList)),
                Total = pagingData.Total,
                PageNumber = pagingData.PageNumber,
                PageSize = pagingData.PageSize,
            };
            return AppResultHelper.FromSuccess(results);
        }

        [HttpPost]
        [Route("query-external-related-links")]
        public JsonResult QueryExternalRelatedContents(QueryExternalRelatedParams model)
        {
            var contentTypeList = _contentTypeRepository.List().ToList();
            var pagingData =
                _referencedContentResolver.GetReferencesToExternalUrl(model.Url, model.ReplacementMode, model.RootId,
                    model.PageNumber, model.PageSize);
            var results = new PagingModel<RelatedInfoModel>
            {
                Items = pagingData.Items.Select(s => MapRelatedInfos(s, contentTypeList)),
                Total = pagingData.Total,
                PageNumber = pagingData.PageNumber,
                PageSize = pagingData.PageSize,
            };

            return AppResultHelper.Success(results);
        }

        private RelatedInfoModel MapRelatedInfos(ContentReferenceModel contentReferenceModel,
            List<ContentType> contentTypeList)
        {
            var content = _contentRepository.Get<IContent>(contentReferenceModel.ContentLink);

            var data = new RelatedInfoModel()
            {
                ContentLink = contentReferenceModel.ContentLink,
                Name = contentReferenceModel.Name,
                Language = contentReferenceModel.Language,
                Uri = contentReferenceModel.Uri,
                SiteName = _siteDefinitionResolver.GetByContent(content.ContentLink, true).Name,
                TreePath = contentReferenceModel.TreePath,
                TypeIdentifier = contentReferenceModel.TypeIdentifier,
                ContentTypeId = content.ContentTypeID,
                ContentTypeName = contentTypeList.FirstOrDefault(s => s.ID == content.ContentTypeID)
                    ?.LocalizedName
            };
            return data;
        }

        [Route("configuration")]
        [HttpGet]
        public JsonResult GetPageConfig()
        {
            var globalSetting = _settingRepository.GetGlobalSiteSettings();

            var configuration = new RelatedContentConfiguration()
            {
                MaxUpdateContents = globalSetting.MaxUpdateContents > 0 ? globalSetting.MaxUpdateContents : 50,
            };
            return AppResultHelper.Success(configuration);
        }


        [Route("replace-internal-links")]
        [HttpPost]
        public async Task<IActionResult> ReplaceInternalLinks([FromBody] ReplaceInternalLinkModel model)
        {
            ValidateRequest(model);
            var results = await ReplaceLinksInternally(model);
            return Success(results);
        }

        [Route("replace-external-links")]
        [HttpPost]
        public async Task<IActionResult> ReplaceExternalLinks([FromBody] ReplaceExternalLinkModel model)
        {
            ValidateRequest(model);
            var results = await ReplaceLinksInternally(model);
            return Success(results);
        }

        [Route("get-links-config")]
        [HttpGet]
        public IActionResult GetExternalLinksConfig()
        {
            var externalLinkConfig = _linkChangesStoreService.GetLinksConfig();
            return Success(new {data = externalLinkConfig});
        }


        [Route("save-external-links-config")]
        [HttpPost]
        public async Task<IActionResult> SaveExternalLinksConfig([FromBody] ReplaceExternalLinkTestModel model)
        {
            var results = await SaveConfigLinksInternally(model);
            return Success(results);
        }

        [Route("save-internal-links-config")]
        [HttpPost]
        public async Task<IActionResult> SaveInternalLinksConfig([FromBody] ReplaceInternalLinkTestModel model)
        {
            var results = await SaveConfigLinksInternally(model);
            return Success(results);
        }

        [Route("validate-external-links-config")]
        [HttpPost]
        public async Task<IActionResult> ValidateExternalLinks([FromBody] ReplaceExternalLinkTestModel model)
        {
            var results = await TestReplaceLinksInternally(model);
            return Success(results);
        }

        [Route("validate-internal-links-config")]
        [HttpPost]
        public async Task<IActionResult> ValidateInternalLinks([FromBody] ReplaceInternalLinkTestModel model)
        {
            var results = await TestReplaceLinksInternally(model);
            return Success(results);
        }

        private async Task<UpdateReferencesResults> SaveConfigLinksInternally(UpdateRequestModel model)
        {
            var allConfigs = _linkChangesStoreService.GetLinksConfig();
            var testResults = await TestReplaceLinksInternally(model);
            var hasConflictError = false;
            foreach (var resultsUpdateInfo in testResults.UpdateInfos)
            {
                var matchConfig =
                    allConfigs.FirstOrDefault(s =>
                        s.RelatedContentReferences.Any(f => f.ID == resultsUpdateInfo.ContentLink.ID));
                if (matchConfig == null)
                {
                    continue;
                }

                hasConflictError = true;
                resultsUpdateInfo.Status = UpdateStatus.Failure;
                resultsUpdateInfo.Properties = [];
                resultsUpdateInfo.CustomProperties = [];
                var from = matchConfig.ReplaceFrom;
                var to = matchConfig.ReplaceTo;

                if (matchConfig is InternalLinkChangesConfiguration internalLinkChangesConfiguration)
                {
                    if (_contentRepository.TryGet(internalLinkChangesConfiguration.ReplaceFromGuid,
                            out IContent content))
                    {
                        from = $"{content.Name}-{content.ContentLink}";
                    }

                    if (_contentRepository.TryGet(internalLinkChangesConfiguration.ReplaceToGuid,
                            out content))
                    {
                        to = $"{content.Name}-{content.ContentLink}";
                    }
                }
                else
                {
                    var externalLinkChangesConfiguration = matchConfig as ExternalLinkChangesConfiguration;
                    from = externalLinkChangesConfiguration?.ReplaceFrom;
                    to = externalLinkChangesConfiguration?.ReplaceTo;
                }

                resultsUpdateInfo.Message = $"This item is already used in another job configuration " +
                                            $" -  by: {matchConfig.ChangedBy}," +
                                            $" at: {matchConfig.CreatedDate}," +
                                            $" from: {from}," +
                                            $" to: {to}";
            }

            if (hasConflictError)
            {
                testResults.Message = "There were conflicts job configuration with existing configurations.";
                testResults.IsSuccess = false;
            }

            var job = _scheduledJobRepository.Get(Guid.Parse(ReplaceLinksScheduleJob.JobGuid));
            testResults.NextScheduleJobRun = job.NextExecutionUTC;
            testResults.RunInScheduleJob = true;

            if (testResults.UpdateInfos.Any(s => s.Status == UpdateStatus.Failure))
            {
                testResults.IsSuccess = false;
                return testResults;
            }

            var config = CreateLinkStoreConfig(model);
            _linkChangesStoreService.AddChangesLinkConfig(config);

            return testResults;
        }

        private async Task<UpdateReferencesResults> TestReplaceLinksInternally(UpdateRequestModel model)
        {
            model.IsTest = true;
            ValidateRequest(model, model is IReplaceLinkTestBaseModel {RunInScheduleJob: true});
            var results = await ReplaceLinksInternally(model);
            return results;
        }

        private async Task<UpdateReferencesResults> ReplaceLinksInternally(UpdateRequestModel model)
        {
            var updateContentInfos = new List<UpdateContentInfo>();
            switch (model)
            {
                case ReplaceExternalLinkModel replaceExternalLinkModel:
                {
                    var updateData = model.ContentIds.Select(r => new ReplaceExternalInfo(r,
                            replaceExternalLinkModel.From,
                            replaceExternalLinkModel.To, replaceExternalLinkModel.ReplacementMode))
                        .OfType<IUpdateInfo>()
                        .ToList();
                    updateContentInfos.AddRange(_updateContentsService.UpdateContentsLinks(updateData,
                        model.ForceUpdate, model.IgnoreValidationErrorIds, model.IsTest));
                    break;
                }
                case ReplaceInternalLinkModel replaceInternalLinkModel:
                {
                    var updateData = model.ContentIds.Select(r => new ReplaceInternalInfo(r,
                        replaceInternalLinkModel.From,
                        replaceInternalLinkModel.To)).OfType<IUpdateInfo>().ToList();
                    updateContentInfos.AddRange(_updateContentsService.UpdateContentsLinks(updateData,
                        model.ForceUpdate, model.IgnoreValidationErrorIds, model.IsTest));
                    break;
                }
            }

            var results = CreateResult(updateContentInfos);
            if (model.IsTest)
            {
                return results;
            }

            var logId = await _updateContentsService.SaveHistory(results, model);

            results.DownloadUrl = GetDownloadLink(logId);

            return results;
        }

        private void ValidateRequest(UpdateRequestModel requestModel, bool ignoreLimitLinks = false)
        {
            if (requestModel is ReplaceExternalLinkModel externalLinkModel
                && externalLinkModel.From.Equals(externalLinkModel.To, StringComparison.InvariantCultureIgnoreCase))
            {
                throw new Exception("From and To are the same");
            }

            if (ignoreLimitLinks)
            {
                return;
            }

            var globalSetting = _settingRepository.GetGlobalSiteSettings();
            var maxUpdateContents = globalSetting.MaxUpdateContents > 0 ? globalSetting.MaxUpdateContents : 50;

            if (requestModel.ContentIds.Length > maxUpdateContents)
            {
                throw new Exception($"Maximum number {globalSetting.MaxUpdateContents} of updates reached");
            }
        }

        private string GetDownloadLink(ContentReference logId)
        {
            return $"/addons/{RelatedContentConstants.MainApiRoute}/history?logId={logId}";
        }

        private UpdateReferencesResults CreateResult(IList<UpdateContentInfo> updateContentInfos)
        {
            var results = new UpdateReferencesResults
            {
                UpdateInfos = updateContentInfos,
                ChangedBy = (User.Identity! as ClaimsIdentity).GetSignum(),
                ChangedOn = DateTime.UtcNow,
                IsSuccess = updateContentInfos.All(s => s.Status != UpdateStatus.Failure),
                ValidationGroups = updateContentInfos.SelectMany(i => i.ValidationErrors)
                    .GroupBy(e => e.ContentTypeId)
                    .Select(e => new ValidationGroup
                    {
                        Errors = e.DistinctBy(x => x.Id).OrderBy(x => x.PropertyName).ToList(),
                        ContentTypeId = e.Key,
                        ContentTypeName = e.First().ContentTypeName,
                    }).OrderBy(g => g.ContentTypeName).ToList()
            };

            return results;
        }

        private LinkChangesConfigurationBase CreateLinkStoreConfig(UpdateRequestModel requestModel)
        {
            LinkChangesConfigurationBase config = requestModel is ReplaceExternalLinkModel externalLinkModel
                ? new ExternalLinkChangesConfiguration
                {
                    ReplacementMode = externalLinkModel.ReplacementMode,
                    ReplaceFrom = externalLinkModel.From,
                    ReplaceTo = externalLinkModel.To,
                }
                : new InternalLinkChangesConfiguration
                {
                    ReplaceFromGuid = ((ReplaceInternalLinkModel) requestModel).From,
                    ReplaceToGuid = ((ReplaceInternalLinkModel) requestModel).To,
                };
            config.CreatedDate = DateTime.UtcNow;
            config.RelatedContentReferences = requestModel.ContentIds.ToList();
            config.ChangedBy = (User.Identity! as ClaimsIdentity).GetEmail() ??
                               (User.Identity! as ClaimsIdentity).GetSignum();
            config.IgnoreValidationErrorIds = requestModel.IgnoreValidationErrorIds;
            config.ForceUpdate = requestModel.ForceUpdate;

            return config;
        }
    }
}