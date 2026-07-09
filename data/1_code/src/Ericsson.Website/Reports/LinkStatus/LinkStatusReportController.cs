using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Net;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Web;
using EPiServer;
using EPiServer.Cms.Shell.UI.Rest;
using EPiServer.Cms.Shell.UI.Rest.Models;
using EPiServer.Core;
using EPiServer.DataAbstraction;
using EPiServer.DataAccess;
using EPiServer.Editor;
using EPiServer.Formatters;
using EPiServer.Framework.Blobs;
using EPiServer.Framework.Localization;
using EPiServer.LinkAnalyzer;
using EPiServer.Security;
using EPiServer.ServiceLocation;
using EPiServer.Shell.Web.Mvc.Html;
using EPiServer.Web;
using EPiServer.Web.Routing;
using Ericsson.Core.Helpers;
using Ericsson.Core.Models.Media;
using Ericsson.Core.Services.Interfaces.Logging;
using Ericsson.Website.Reports.LinkStatus.Helpers;
using Ericsson.Website.Reports.LinkStatus.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Extensions.Configuration;

namespace Ericsson.Website.Reports.LinkStatus
{
    /// <summary>
    /// Controller class for custom Link status report with CSV Export feature.
    /// </summary>
    /// <seealso cref="Microsoft.AspNetCore.Mvc.Controller" />
    [Authorize(Roles = "Administrators, WebAdmins, CmsAdmins, agency-hub-web, Agency-Hub-Web")]
    [Route("[controller]")]
    public class LinkStatusReportController : Controller
    {
        private static readonly object SyncRoot = new();

        private static readonly Dictionary<string, IContentLinkValidator> RunningJobs = new();
        private const string FolderName = "Replace Broken Links";

        internal Func<IContent, string> GetEditPath;
        private readonly IPermanentLinkMapper _permanentLinkMapper;
        private readonly IContentLinkValidatorFactory _linkValidatorFactory;
        private readonly IContentStoreModelCreator _contentStoreModelCreator;
        private readonly SystemTextJsonSettingsOptions _jsonSettingsOptions;
        private readonly IContentChangeManager _contentChangeManager;
        private readonly IContentLanguageAccessor _contentLanguageAccessor;
        private readonly IWebsiteLogger _logger;
        private readonly UrlResolver _urlResolver;
        private readonly IConfiguration _configuration;
        private readonly IBlobFactory _blobFactory;

        protected IContentRepository ContentFactory { get; set; }

        protected IContentTypeRepository ContentTypeRepository { get; set; }

        protected LocalizationService LocalizationService { get; set; }

        protected IContentSoftLinkRepository SoftLinkRepository { get; }

        protected IContentSoftLinkStatusService SoftLinkStatusService { get; }

        protected CustomContentSoftLinkDb CustomContentSoftLinkDb { get; }

        public LinkStatusReportController(
            IContentRepository contentFactory,
            IContentTypeRepository contentTypeRepository,
            LocalizationService localizationService,
            IPermanentLinkMapper permanentLinkMapper,
            IContentSoftLinkRepository softLinkRepository,
            IContentSoftLinkStatusService softLinkStatusService,
            IContentLinkValidatorFactory linkValidatorFactory,
            CustomContentSoftLinkDb customContentSoftLinkDb,
            IContentStoreModelCreator contentStoreModelCreator,
            SystemTextJsonSettingsOptions jsonSettingsOptions,
            IContentChangeManager contentChangeManager,
            IContentLanguageAccessor contentLanguageAccessor,
            IWebsiteLogger logger,
            UrlResolver urlResolver,
            IConfiguration configuration,
            IBlobFactory blobFactory)
        {
            _permanentLinkMapper = permanentLinkMapper;
            ContentFactory = contentFactory;
            ContentTypeRepository = contentTypeRepository;
            LocalizationService = localizationService;
            SoftLinkRepository = softLinkRepository;
            SoftLinkStatusService = softLinkStatusService;
            _linkValidatorFactory = linkValidatorFactory;
            GetEditPath = content => PageEditing.GetEditUrl(content.ContentLink);
            CustomContentSoftLinkDb = customContentSoftLinkDb;
            _contentStoreModelCreator = contentStoreModelCreator;
            _jsonSettingsOptions = jsonSettingsOptions;
            _contentChangeManager = contentChangeManager;
            _contentLanguageAccessor = contentLanguageAccessor;
            _logger = logger;
            _urlResolver = urlResolver;
            _configuration = configuration;
            _blobFactory = blobFactory;
        }

        [Route("[action]")]
        public ActionResult Index([Bind] Pager paging, [Bind] int? rootPageId, [Bind] string searchreport,
            [Bind] string httpStatusCode, [Bind] DateTime? brokenSinceStartDate, [Bind] DateTime? brokenSinceEndDate,
            [Bind] DateTime? lastCheckedStartDate, [Bind] DateTime? lastCheckedEndDate, [Bind] bool isRecycleBin)
        {
            ContentReference root = ContentReference.StartPage;
            if (rootPageId.HasValue)
                root = new ContentReference(rootPageId.Value);

            LinkStatusPageResult brokenLinksData;

            if (!isRecycleBin)
            {
                brokenLinksData = this.CustomContentSoftLinkDb.GetBrokenLinks(root, searchreport, httpStatusCode,
                    brokenSinceStartDate, brokenSinceEndDate, lastCheckedStartDate, lastCheckedEndDate,
                    paging.SkipCount, paging.PageSize);
            }
            else
            {
                brokenLinksData = CustomContentSoftLinkDb.GetRecycleBrokenLinks(paging.SkipCount, paging.PageSize);
            }

            var brokenLinks = brokenLinksData.Links;
            var linksPageable = new LinksPageable { Pages = paging };
            linksPageable.Pages.TotalItemsCount = brokenLinksData.Total;

            linksPageable.Items = this.CreateLinkingPages(brokenLinks);
            linksPageable.RootPageId = root.ID;

            // Remove all statuses "Connection Error" from http status code filter (there are multiple "Connection Error" entries)
            var httpStatusCodes = CustomContentSoftLinkDb.GetBrokenLinkStatusCodes();
            linksPageable.HttpStatusCodes = httpStatusCodes.Select(t => new SelectListItem
            {
                Text = t.ToString(),
                Value = t.ToString()
            }).ToList();

            linksPageable.HttpStatusCodes = linksPageable.HttpStatusCodes.OrderBy(t => t.Text).ToList();

            // Re-add "NULL" into Http Status filter
            linksPageable.HttpStatusCodes.Insert(0, new SelectListItem
            {
                Text = "NULL",
                Value = "NULL"
            });

            linksPageable.HttpStatusCodes.Insert(0, new SelectListItem
            {
                Text = LocalizationService.GetString("/plugins/customlinkstatus/selectstatus"),
                Value = ""
            });

            linksPageable.HttpStatusCodeFilter = httpStatusCode;
            linksPageable.BrokenSinceFilterFrom = brokenSinceStartDate;
            linksPageable.BrokenSinceFilterTo = brokenSinceEndDate;
            linksPageable.LastCheckedFilterFrom = lastCheckedStartDate;
            linksPageable.LastCheckedFilterTo = lastCheckedEndDate;
            linksPageable.SearchText = searchreport;
            linksPageable.IsRecycleBin = isRecycleBin;

            ViewData["ContentFolder"] = FolderName;

            return View("~/Reports/LinkStatus/Views/Index.cshtml", linksPageable);
        }

        [HttpGet]
        [Route("[action]")]
        public FileResult ExportCsv(int? rootPageId, string searchreport,
            string httpStatusCode, DateTime? brokenSinceStartDate, DateTime? brokenSinceEndDate,
            DateTime? lastCheckedStartDate, DateTime? lastCheckedEndDate, bool isRecycleBin)
        {
            // Generate current protocol & host
            var linkPrefix = Request.GetAuthorityPart();

            ContentReference root = ContentReference.StartPage;
            if (rootPageId.HasValue)
                root = new ContentReference(rootPageId.Value);

            var brokenLinks = new List<SoftLink>();

            if (!isRecycleBin)
            {
                brokenLinks = CustomContentSoftLinkDb.GetBrokenLinks(root, searchreport, httpStatusCode,
                    brokenSinceStartDate,
                    brokenSinceEndDate, lastCheckedStartDate, lastCheckedEndDate, 0, int.MaxValue).Links.ToList();
            }
            else
            {
                brokenLinks = CustomContentSoftLinkDb.GetRecycleBrokenLinks(0, int.MaxValue).Links.ToList();
            }

            // Prepare Data table for csv export
            var exportTable = new DataTable();

            // Prepare Column
            exportTable.Columns.Add("Page name");
            exportTable.Columns.Add("Edit URL");
            exportTable.Columns.Add("Source URL");
            exportTable.Columns.Add("Broken URL");
            exportTable.Columns.Add("Field name");
            exportTable.Columns.Add("Language");
            exportTable.Columns.Add("Link status");
            exportTable.Columns.Add("Error type");
            exportTable.Columns.Add("Error since");
            exportTable.Columns.Add("Last checked");

            var linkingPageDataViews = CreateLinkingPages(brokenLinks).ToList();

            // Construct individual data row
            foreach (var linkingPageData in linkingPageDataViews)
            {
                var pageUrl = UrlResolver.Current.GetUrl(linkingPageData.PageLink);
                var sourceUrl = !string.IsNullOrWhiteSpace(pageUrl) ? pageUrl.ToExternalUrl() : pageUrl;
                foreach (var brokenLink in linkingPageData.BrokenLinks)
                {
                    var row = new object[]
                    {
                        linkingPageData.PageName, $"{linkPrefix}{brokenLink.EditLink}",
                        GetSourceUrl(new ContentReference(brokenLink.ContentId), brokenLink.OwnerLanguage),
                        brokenLink.ReferredUrl, brokenLink.PropertyName, brokenLink.OwnerLanguage,
                        brokenLink.StatusText, brokenLink.ErrorType,
                        brokenLink.BrokenSince?.ToString("d"), brokenLink.LastChecked?.ToString("d")
                    };
                    exportTable.Rows.Add(row);
                }
            }

            var memoryStreamToExportExcel = ExcelHelper.ExportDataTable(exportTable);
            return File(memoryStreamToExportExcel, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                "Link-Status-Report.xlsx");
        }

        [Route("[action]")]
        public ActionResult Recheck(string page)
        {
            if (ContentReference.TryParse(page, out var result))
            {
                var contentLinkValidator = _linkValidatorFactory.Create(param1 => { });
                lock (SyncRoot)
                {
                    if (!RunningJobs.ContainsKey(page))
                        RunningJobs.Add(page, contentLinkValidator);
                }

                contentLinkValidator.ValidateSoftLinks(result);
                lock (SyncRoot)
                {
                    if (RunningJobs.ContainsKey(page))
                        RunningJobs.Remove(page);
                }
            }

            var linkingPageViewData = CreateLinkingPageViewData(result);

            return PartialView("~/Reports/LinkStatus/Views/BrokenLinkRow.cshtml", linkingPageViewData);
        }

        [HttpGet]
        [Route("[action]")]
        public JsonResult GetRunningJobs()
        {
            return Json(RunningJobs.Keys);
        }

        [HttpPost]
        [Route("[action]")]
        public ActionResult ReplaceOne([FromBody] ReplaceLinkModel model)
        {
            try
            {
                if (!IsValidReplaceUrl(model.ReplaceLink))
                {
                    return BadRequest("The provided replace link is not valid.");
                }

                if (!ValidateBrokenLinkType(model))
                {
                    return BadRequest("Broken link and replace link must be same type");
                }

                var result = UpdateContentPropertiesAndSoftLinks(model.ContentId, model.OwnerLanguage.Name,
                    model.BrokenLink, model.ReplaceLink, model.PropertyId, out var message);

                CreateResultFile(new ReplaceBrokenLinkResult
                {
                    BrokenLink = model.BrokenLink,
                    ReplaceLink = model.ReplaceLink,
                    Contents =
                    [
                        new ContentModel
                        {
                            ContentId = model.ContentId,
                            ContentLanguage = model.OwnerLanguage.Name,
                            IsReplaced = result
                        }
                    ]
                });
                if (result)
                {
                    return RefreshBrokenLinkView(model.ContentId);
                }

                throw new Exception(message);
            }
            catch (Exception e)
            {
                return StatusCode(500, e.Message);
            }
        }

        [HttpPost]
        [Route("[action]")]
        public ActionResult ReplaceAll([FromBody] ReplaceLinkModel model)
        {
            try
            {
                if (!IsValidReplaceUrl(model.ReplaceLink))
                {
                    return BadRequest("The provided replace link is not valid.");
                }

                var rootPageId = model.RootPageId;
                if (ContentReference.IsNullOrEmpty(rootPageId))
                {
                    rootPageId = ContentReference.StartPage;
                }

                var contentModels =
                    CustomContentSoftLinkDb.GetContentRefForBrokenLink(model.BrokenLink, rootPageId.ID.ToString());
                if (!contentModels.Any())
                {
                    return BadRequest("There is no selected broken link under selected root.");
                }

                int.TryParse(_configuration.GetSection("ReplaceAllLimitation")?.Value, out var replaceAllLimitation);

                if (replaceAllLimitation == 0)
                {
                    return StatusCode(500, "Please update the replace all limitation configuration");
                }

                if (replaceAllLimitation < contentModels.Count)
                {
                    return BadRequest($"The request exceeds the limit of {replaceAllLimitation} broken links");
                }

                if (!ValidateBrokenLinkType(model))
                {
                    return BadRequest("Broken link and replace link must be same type");
                }

                foreach (var contentModel in contentModels)
                {
                    var updateResult = UpdateContentPropertiesAndSoftLinks(contentModel.ContentId,
                        contentModel.ContentLanguage, model.BrokenLink,
                        model.ReplaceLink, null, out var message);
                    contentModel.IsReplaced = updateResult;
                    contentModel.Message = message;
                }

                CreateResultFile(new ReplaceBrokenLinkResult()
                {
                    BrokenLink = model.BrokenLink,
                    ReplaceLink = model.ReplaceLink,
                    Contents = contentModels
                });

                return Ok();
            }
            catch (Exception e)
            {
                _logger.Error(e);
                return StatusCode(500, e.Message);
            }
        }

        private IEnumerable<LinkingPageViewData> CreateLinkingPages(
            IEnumerable<SoftLink> brokenLinks)
        {
            var linkingPageViewDataList = new List<LinkingPageViewData>();
            var linkingPageViewData = (LinkingPageViewData)null;
            foreach (var brokenLink in brokenLinks)
            {
                if (!ContentFactory.TryGet<IContent>(brokenLink.OwnerContentLink, brokenLink.OwnerLanguage,
                        out var content)) continue;

                if (!(content is ISecurable securable) ||
                    securable.GetSecurityDescriptor().HasAccess(User, AccessLevel.Read))
                {
                    if (linkingPageViewData == null || linkingPageViewData.PageLink != content.ContentLink)
                    {
                        linkingPageViewData = CreateContent(content);
                        linkingPageViewDataList.Add(linkingPageViewData);
                    }

                    var link = CreateLink(brokenLink);
                    linkingPageViewData.BrokenLinks.Add(link);
                }
            }

            return linkingPageViewDataList;
        }

        private LinkingPageViewData CreateLinkingPageViewData(ContentReference contentReference)
        {
            var content = CreateContent(ContentFactory.Get<IContent>(contentReference));
            var brokenLinks = SoftLinkRepository.Load(contentReference, false);
            var excludePropertyIds = CustomContentSoftLinkDb.GetExcludedPropertyIds();

            // Get broken links which are visible to visitors not in content area or internal tags
            var visibleBrokenLinks =
                brokenLinks.Where(link => !excludePropertyIds.Contains(link.OwnerPropertyDefinition.ID));

            // Add broken links to view data
            foreach (var brokenLink in visibleBrokenLinks)
            {
                if (!(brokenLink.LinkStatus.GetValueOrDefault() == WebExceptionStatus.Success &
                      brokenLink.LinkStatus.HasValue))
                {
                    if (brokenLink.LinkStatus.HasValue)
                    {
                        content.BrokenLinks.Add(CreateLink(brokenLink));
                    }
                }
            }

            return content;
        }

        private LinkingPageViewData CreateContent(IContent content)
        {
            var contentType = ContentTypeRepository.Load(content.ContentTypeID);
            return new LinkingPageViewData
            {
                PageLink = content.ContentLink,
                Language = (content as ILocalizable)?.Language.Name,
                PageName = content.Name,
                EditUrl = PageEditing.GetEditUrlForLanguage(content.ContentLink,
                    (content as ILocalizable).Language.Name),
                ToolTip = string.Format(LocalizationService.GetString("/shell/cms/brokenlinks/controller/tooltip"),
                    LocalizationService.GetString(string.Format("/contenttypes/{0}/name", contentType.Name),
                        contentType.Name), content.ContentLink),
                BrokenLinks = new List<LinkViewData>(),
            };
        }

        private string GetFriendlyBrokenLink(string brokenLink)
        {
            var targetContent = UrlResolver.Current.Route(new UrlBuilder(brokenLink));
            return targetContent != null ? '~' + targetContent.GetFriendlyUrl() : brokenLink;
        }

        private LinkViewData CreateLink(SoftLink brokenLink)
        {
            brokenLink.LinkMapper = new Injected<IPermanentLinkMapper>(_permanentLinkMapper);
            return new LinkViewData
            {
                ContentId = brokenLink.OwnerContentLink.ID,
                LastChecked = brokenLink.LastCheckedDate,
                BrokenSince = brokenLink.FirstDateBroken,
                ReferredUrl = GetFriendlyBrokenLink(brokenLink.Url),
                OriginSoftLink = brokenLink.Url,
                EditLink =
                    PageEditing.GetEditUrlForLanguage(brokenLink.OwnerContentLink, brokenLink.OwnerLanguage.Name),
                ErrorType = brokenLink.LinkStatus.ToString(),
                StatusText = brokenLink.HttpStatusCode != null ? ((int)brokenLink.HttpStatusCode).ToString() : "NULL",
                OwnerLanguage = brokenLink.OwnerLanguage.Name,
                BrokenLinkId = brokenLink.Id,
                PropertyId = brokenLink.OwnerPropertyDefinition?.ID ?? 0,
                PropertyName = brokenLink.OwnerPropertyDefinition?.TranslateDisplayName() ??
                               brokenLink.OwnerPropertyDefinition?.Name
            };
        }

        private bool IsValidReplaceUrl(string replaceLink)
        {
            if (string.IsNullOrWhiteSpace(replaceLink))
            {
                return false;
            }

            if (replaceLink.StartsWith("http"))
            {
                var result = Uri.TryCreate(replaceLink, UriKind.Absolute, out Uri uriResult)
                             && (uriResult.Scheme == Uri.UriSchemeHttp || uriResult.Scheme == Uri.UriSchemeHttps);
                return result;
            }

            try
            {
                var content = _urlResolver.Route(new UrlBuilder(replaceLink));
            }
            catch (Exception e)
            {
                _logger.Error(e);
                return false;
            }

            return true;
        }

        private UpdateResult UpdateContentProperties(ContentReference ownerContentReference, string ownerLanguage,
            string brokenLink, string replaceLink, int? propertyId)
        {
            using var scope = new ContentCacheScope()
            {
                SlidingExpiration = TimeSpan.Zero
            };

            var ownerContent = ContentFactory
                .Get<IContent>(ownerContentReference, new CultureInfo(ownerLanguage));

            if (ownerContent == null)
            {
                throw new Exception($"Can't find content {ownerContentReference}-{ownerLanguage} to update links");
            }

            var queryParameters = new DefaultQueryParameters
            {
                TypeIdentifiers = new List<string>(),
                AllParameters = [],
                AllLanguages = true
            };

            var contentSoftLinks = SoftLinkRepository.Load(ownerContentReference, false);
            var brokenSoftLinks =
                propertyId.HasValue
                    ? contentSoftLinks.Where(_ =>
                        _.OwnerPropertyDefinition.ID == propertyId
                        && _.OwnerLanguage.Name.Equals(ownerLanguage, StringComparison.InvariantCultureIgnoreCase)
                        && _.Url.Equals(brokenLink, StringComparison.InvariantCultureIgnoreCase)).ToList()
                    : contentSoftLinks
                        .Where(link => string.Equals(link.Url, brokenLink, StringComparison.CurrentCultureIgnoreCase))
                        .DistinctBy(_ => _.Url).ToList();

            if (brokenSoftLinks.Count <= 0)
            {
                throw new Exception(
                    $"The provided broken link {brokenLink} is not found in this content {ownerContent.Name}-{ownerLanguage}");
            }

            var dataStoreModel =
                _contentStoreModelCreator.CreateContentDataStoreModel<ContentDataStoreModel>(ownerContent,
                    queryParameters);
            var createUpdatedPropertyResults = new List<CreateUpdatedPropertyResult>();

            foreach (var brokenSoftLink in brokenSoftLinks)
            {
                if (brokenSoftLink == null)
                {
                    throw new Exception("Broken link is null. Please check again.");
                }

                var isInternalBrokenLink = IsInternalBrokenLink(brokenSoftLink);

                // Create updated properties to use with content change manager
                var updateData = isInternalBrokenLink
                    ? CreateUpdatedPropertyForInternalLink(dataStoreModel.Properties, brokenSoftLink,
                        replaceLink)
                    : CreateUpdatedPropertyForExternalLink(dataStoreModel.Properties, brokenSoftLink,
                        replaceLink);
                if (updateData != null)
                {
                    createUpdatedPropertyResults.Add(updateData);
                }
            }

            if (createUpdatedPropertyResults.Count == 0)
            {
                throw new Exception("There is no property contains this broken link");
            }

            var updateProps = createUpdatedPropertyResults
                .ToDictionary(prop => prop.PropertyKey,
                    prop => prop.NewValue);

            // Need to set the current culture to content's language to update the properties of correct language
            _contentLanguageAccessor.SetPreferredCulture(ownerLanguage);

            var propertiesUpdateResult = _contentChangeManager
                .UpdateContentProperties(ownerContent.ContentLink, updateProps, SaveAction.Patch);
            return new UpdateResult(propertiesUpdateResult)
            {
                CreateUpdatedPropertyResults = createUpdatedPropertyResults
            };
        }

        private void UpdateSoftLinks(
            ContentReference ownerContentReference,
            List<CreateUpdatedPropertyResult> createUpdatedPropertyResults,
            List<SoftLink> beforeReplaceSoftLinks,
            string ownerLanguage)
        {
            var linksInLanguage = beforeReplaceSoftLinks.Where(_ =>
                _.OwnerLanguage.Name.Equals(ownerLanguage, StringComparison.InvariantCultureIgnoreCase)).ToList();
            //Get new soft link after update 
            var newSoftLinks = SoftLinkRepository
                .Load(ownerContentReference, false)
                .Where(_ => _.OwnerLanguage.Name.Equals(ownerLanguage, StringComparison.InvariantCultureIgnoreCase))
                .Where(link => createUpdatedPropertyResults.Any(sl =>
                    sl.PropertyId == link.OwnerPropertyDefinition.ID
                    && sl.NewLink.Equals(link.Url, StringComparison.InvariantCultureIgnoreCase)))
                .ToList();

            var updateSoftLinks = linksInLanguage
                .Where(link => !createUpdatedPropertyResults.Any(sl =>
                    sl.PropertyId == link.OwnerPropertyDefinition.ID
                    && sl.OriginLink.Equals(link.Url, StringComparison.InvariantCultureIgnoreCase)))
                .ToList();

            updateSoftLinks.AddRange(newSoftLinks);

            //Clear old soft link and add new ones
            SoftLinkRepository.Delete(ownerContentReference, ownerLanguage);
            if (updateSoftLinks?.Any() == true)
            {
                SoftLinkRepository
                    .Save(ownerContentReference, new CultureInfo(ownerLanguage), updateSoftLinks,
                        false);
            }
        }

        private ActionResult RefreshBrokenLinkView(ContentReference contentId)
        {
            var linkingPageViewData = CreateLinkingPageViewData(contentId);

            return PartialView("~/Reports/LinkStatus/Views/BrokenLinkRow.cshtml", linkingPageViewData);
        }


        /// <summary>
        /// Update content properties and content soft links
        /// </summary>
        /// <param name="ownerContentReference"></param>
        /// <param name="ownerLanguage"></param>
        /// <param name="brokenLink"></param>
        /// <param name="replaceLink"></param>
        /// <returns></returns>
        private bool UpdateContentPropertiesAndSoftLinks(ContentReference ownerContentReference, string ownerLanguage,
            string brokenLink, string replaceLink, int? propertyId, out string message)
        {
            message = string.Empty;
            var currentContextMode = HttpContext.Items[RoutingConstants.ContextModeKey];
            try
            {
                HttpContext.Items[RoutingConstants.ContextModeKey] = ContextMode.Edit;
                // Get non update soft link with same language with broken link:
                // Because update content properties will remove old soft links and create new one so that we keep the current
                // non replace soft link and update it again to reduce verify step which take so much time
                var beforeReplaceSoftLinks = SoftLinkRepository.Load(ownerContentReference, false).ToList();

                //Update content properties
                var updatePropertyResult =
                    UpdateContentProperties(ownerContentReference, ownerLanguage, brokenLink, replaceLink, propertyId);
                if (updatePropertyResult.Successful)
                {
                    UpdateSoftLinks(ownerContentReference, updatePropertyResult.CreateUpdatedPropertyResults,
                        beforeReplaceSoftLinks, ownerLanguage);
                    return true;
                }

                throw new Exception(updatePropertyResult.ErrorMessage);
            }
            catch (Exception e)
            {
                _logger.Error(e);
                message = e.Message;
                return false;
            }
            finally
            {
                HttpContext.Items[RoutingConstants.ContextModeKey] = currentContextMode;
            }
        }

        private CreateUpdatedPropertyResult CreateUpdatedPropertyForInternalLink(
            PropertyDictionary propertyDictionary,
            SoftLink brokenSoftLink,
            string replaceLink)
        {
            var matchedProp = propertyDictionary
                .FirstOrDefault(x => x.Key == brokenSoftLink.OwnerPropertyDefinition.Name);
            if (matchedProp.Key == null)
            {
                throw new Exception(
                    $"Can not find link {brokenSoftLink.Url} in property {brokenSoftLink.OwnerPropertyDefinition.Name}");
            }


            var replaceContent = _urlResolver.Route(new UrlBuilder(replaceLink));
            var replaceContentGuid = replaceContent.ContentGuid.ToString("N").ToLower();
            var originContent = _urlResolver.Route(new UrlBuilder(brokenSoftLink.Url));


            var brokenContentGuid = GetBrokenContentGuid(brokenSoftLink.Url);
            var result = new CreateUpdatedPropertyResult
            {
                SoftLink = brokenSoftLink,
                PropertyKey = matchedProp.Key,
                NewLink = _permanentLinkMapper.Find(replaceContent.ContentLink).PermanentLinkUrl.ToString(),
                OriginLink = brokenSoftLink.Url,
                PropertyId = brokenSoftLink.OwnerPropertyDefinition.ID
            };

            var propIsChanged = false;
            var jsonValue = JsonSerializer.Serialize(matchedProp.Value,
                _jsonSettingsOptions.SerializerOptions.JsonSerializerOptions);
            switch (matchedProp.Value)
            {
                case IList<ContentReference> contentReferences:
                {
                    var cloneData = contentReferences.ToList();
                    if (cloneData.Contains(originContent?.ContentLink))
                    {
                        propIsChanged = true;
                        cloneData.Remove(originContent?.ContentLink);
                        cloneData.Add(replaceContent.ContentLink);
                    }
                    else
                    {
                        var unResolveContent = contentReferences.OfType<UnresolvedContentReference>().ToList();
                        foreach (var unresolvedContentReference in unResolveContent)
                        {
                            if (!brokenSoftLink.Url.Contains(unresolvedContentReference.ContentGuid.ToString("N")))
                            {
                                continue;
                            }

                            propIsChanged = true;
                            cloneData.Remove(unresolvedContentReference);
                            cloneData.Add(replaceContent.ContentLink);
                        }
                    }

                    if (propIsChanged)
                    {
                        propertyDictionary[matchedProp.Key] = cloneData;
                        jsonValue = JsonSerializer.Serialize(propertyDictionary[matchedProp.Key],
                            _jsonSettingsOptions.SerializerOptions.JsonSerializerOptions);
                    }

                    break;
                }
                // case broken link located in xhtml string
                case XhtmlString:
                {
                    var originUrl = originContent != null ? GetUrlInXhtml(originContent) : brokenSoftLink.Url;
                    if (!jsonValue.Contains(originUrl))
                    {
                        break;
                    }

                    var replaceLinkInXhtmlString = GetUrlInXhtml(replaceContent);
                    jsonValue = jsonValue
                        .Replace(originUrl, replaceLinkInXhtmlString);
                    propIsChanged = true;
                    break;
                }
                // Case broken link is link item
                default:
                {
                    if (jsonValue.Contains(brokenContentGuid))
                    {
                        jsonValue = jsonValue.Replace(brokenContentGuid, replaceContentGuid);
                        propIsChanged = true;
                    }

                    break;
                }
            }

            if (!propIsChanged)
            {
                return null;
            }

            result.NewValue = jsonValue;

            return result;
        }

        private CreateUpdatedPropertyResult? CreateUpdatedPropertyForExternalLink(
            PropertyDictionary propertyDictionary,
            SoftLink brokenSoftLink, string replaceLink)
        {
            var matchedPropJsonValue = string.Empty;
            var matchedProp = propertyDictionary
                .FirstOrDefault(x => x.Key == brokenSoftLink.OwnerPropertyDefinition?.Name);
            if (matchedProp.Key == null)
            {
                throw new Exception(
                    $"Can not find link {brokenSoftLink.Url} in property {brokenSoftLink.OwnerPropertyDefinition.Name}");
            }

            var result = new CreateUpdatedPropertyResult
            {
                SoftLink = brokenSoftLink,
                PropertyKey = matchedProp.Key,
                NewLink = replaceLink,
                OriginLink = brokenSoftLink.Url,
                PropertyId = brokenSoftLink.OwnerPropertyDefinition.ID
            };

            var isMatch = false;
            // Tiny mce properties have many kind of url saved in database
            if (matchedProp.Value is XhtmlString)
            {
                var value = matchedProp.Value.ToString();
                if (string.IsNullOrWhiteSpace(value))
                {
                    return null;
                }

                var brokenLinksInValue =
                    GetBrokenLinkValueFromTinyMce(brokenSoftLink.Url, value).Distinct().ToList();
                if (!brokenLinksInValue.Any())
                {
                    return null;
                }

                foreach (var brokenLink in brokenLinksInValue)
                {
                    value = value.Replace(brokenLink, replaceLink);
                }

                isMatch = true;
                result.NewValue = JsonSerializer.Serialize(value,
                    _jsonSettingsOptions.SerializerOptions.JsonSerializerOptions);
            }
            else
            {
                // create json value 
                if (string.IsNullOrEmpty(matchedPropJsonValue))
                {
                    matchedPropJsonValue = JsonSerializer.Serialize(matchedProp.Value,
                        _jsonSettingsOptions.SerializerOptions.JsonSerializerOptions);
                }

                if (matchedPropJsonValue.Contains(brokenSoftLink.Url, StringComparison.InvariantCultureIgnoreCase))
                {
                    isMatch = true;
                    result.NewValue = matchedPropJsonValue.Replace(brokenSoftLink.Url, replaceLink);
                }
            }

            return isMatch ? result : null;
        }

        private string GetUrlInXhtml(IContent content)
        {
            var url = new Uri(_urlResolver.GetUrl(content.ContentLink, (content as ILocalizable)!.Language.Name,
                new VirtualPathArguments() { ForceAbsolute = true }), UriKind.RelativeOrAbsolute).LocalPath;
            return url;
        }

        private string GetBrokenContentGuid(string brokenLink)
        {
            // Find the last index of '/'
            var lastSlashIndex = brokenLink.LastIndexOf('/');

            // Find the last index of '.'
            var lastDotIndex = brokenLink.LastIndexOf('.');

            // Extract the substring between the last '/' and the last '.'
            return brokenLink.Substring(lastSlashIndex + 1, lastDotIndex - lastSlashIndex - 1);
        }

        /// <summary>
        /// There are 3 kind of url saved in tiny mce
        /// </summary>
        /// <param name="brokenLink"></param>
        /// <param name="replaceLink"></param>
        /// <param name="propertyValue"></param>
        /// <returns></returns>
        private List<string> GetBrokenLinkValueFromTinyMce(string brokenLink, string propertyValue)
        {
            var result = new List<string>();
            // Regex pattern for external link
            var regex = new Regex(@"http[^""\s<>]+");

            // Find matches in the HTML string
            var matches = regex.Matches(propertyValue);

            foreach (var match in matches)
            {
                var url = match.ToString();
                var stringToCompare = Uri.UnescapeDataString(HttpUtility.HtmlDecode(url) ?? string.Empty);

                // Verify broken links
                if (stringToCompare.Equals(brokenLink, StringComparison.InvariantCulture))
                {
                    result.Add(url);
                }
            }

            return result;
        }

        /// <summary>
        /// Create result file from replace broken link result
        /// </summary>
        /// <param name="replaceBrokenLinkResult"></param>
        private void CreateResultFile(ReplaceBrokenLinkResult replaceBrokenLinkResult)
        {
            var contentFolder = ContentFactory.GetChildren<ContentFolder>(SiteDefinition.Current.GlobalAssetsRoot)
                .FirstOrDefault(x => x.Name.Equals(FolderName, StringComparison.OrdinalIgnoreCase));
            ContentReference contentFolderRef;

            // If content folder is not found, method will create a new folder
            if (contentFolder == null)
            {
                var folderData = ContentFactory.GetDefault<ContentFolder>(SiteDefinition.Current.GlobalAssetsRoot);
                folderData.Name = FolderName;
                contentFolderRef = ContentFactory.Save(folderData, SaveAction.Publish);
            }
            else
            {
                contentFolderRef = contentFolder.ContentLink;
            }

            // Create result file and blob
            var resultFile = ContentFactory.GetDefault<OfficeFile>(contentFolderRef);
            var blob = _blobFactory.CreateBlob(resultFile.BinaryDataContainer, ".txt");

            // Convert the JSON string to a byte array
            var replaceBrokenLinkJson = JsonSerializer.Serialize(replaceBrokenLinkResult, new JsonSerializerOptions()
            {
                WriteIndented = true
            });
            var byteArray = Encoding.UTF8.GetBytes(replaceBrokenLinkJson);

            // Write the byte array to the blob
            using (var stream = blob.OpenWrite())
            {
                stream.Write(byteArray, 0, byteArray.Length);
            }

            resultFile.BinaryData = blob;

            var now = DateTime.UtcNow;
            
            // Reverse ticks: allow to sort the filename so the most recent file appears at the top
            var reverseTicks = DateTime.MaxValue.Ticks - now.Ticks;

            resultFile.Name = $"ReplaceBrokenLinkReport-{reverseTicks}-{now:yyMMdd-HHmmss}.txt";
            ContentFactory.Save(resultFile, SaveAction.Publish);
        }

        /// <summary>
        /// Verify the internal link. Episerver/Cms link mark as external link but it originally a internal link
        /// </summary>
        /// <param name="softLink"></param>
        /// <returns></returns>
        private bool IsInternalBrokenLink(SoftLink softLink)
        {
            if (softLink.Url.StartsWith("/episerver/cms", StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }

            return softLink.SoftLinkType == ReferenceType.PageLinkReference;
        }

        /// <summary>
        /// Replace link and broken link must be same type to process
        /// </summary>
        /// <param name="replaceLinkModel">Replace model</param>
        /// <returns>Boolean</returns>
        private bool ValidateBrokenLinkType(ReplaceLinkModel replaceLinkModel)
        {
            var contentSoftLinks = SoftLinkRepository.Load(replaceLinkModel.ContentId, false);
            var brokenSoftLink =
                replaceLinkModel.PropertyId != 0
                    ? contentSoftLinks.FirstOrDefault(softLink =>
                        softLink.OwnerPropertyDefinition.ID == replaceLinkModel.PropertyId
                        && softLink.OwnerLanguage.Name.Equals(replaceLinkModel.OwnerLanguage.Name,
                            StringComparison.InvariantCultureIgnoreCase)
                        && softLink.Url.Equals(replaceLinkModel.BrokenLink,
                            StringComparison.InvariantCultureIgnoreCase))
                    : contentSoftLinks
                        .Where(softLink => string.Equals(softLink.Url, replaceLinkModel.BrokenLink,
                            StringComparison.CurrentCultureIgnoreCase))
                        .DistinctBy(softLink => softLink.Url).FirstOrDefault();

            var isInternalReplaceLink = Url.IsLocalUrl(replaceLinkModel.ReplaceLink);
            var isInternalBrokenLink = IsInternalBrokenLink(brokenSoftLink);

            return isInternalBrokenLink == isInternalReplaceLink;
        }

        /// <summary>
        /// </summary>
        /// <param name="pageLink"></param>
        /// <param name="languageName"></param>
        /// <returns></returns>
        private static string GetSourceUrl(ContentReference pageLink, string languageName)
        {
            var pageUrl = UrlResolver.Current.GetUrl(pageLink, languageName);
            return !string.IsNullOrWhiteSpace(pageUrl) ? pageUrl.ToExternalUrl() : pageUrl;
        }
    }
}