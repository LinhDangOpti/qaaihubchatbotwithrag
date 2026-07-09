#nullable enable
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using EPiServer;
using EPiServer.Core;
using EPiServer.DataAccess;
using EPiServer.Framework.Blobs;
using EPiServer.PlugIn;
using EPiServer.Scheduler;
using EPiServer.Security;
using EPiServer.Web.Routing;
using Ericsson.Core.Helpers;
using Ericsson.Core.Models.Media;
using Ericsson.Core.Models.Pages;
using Ericsson.Core.Models.Pages.Abstractions;
using Ericsson.Core.Services.Interfaces.Configuration;
using Ericsson.Shared.Enums;
using Ericsson.Website.Plugins.BulkTagging.Controllers;
using Ericsson.Website.Plugins.BulkTagging.Models;
using Newtonsoft.Json;

namespace Ericsson.Website.Plugins.BulkTagging.ScheduledJobs
{
    [ScheduledPlugIn(
        GUID = JobId,
        DisplayName = JobName,
        Description = "Applies bulk tag changes from the file uploaded via the plugin. See /BulkTagging/Index for setup.",
        HelpFile = "/BulkTagging/Index")]
    public class BulkTaggingJob : ScheduledJobBase
    {
        public const string JobId = "E3F7A12B-4C89-4D56-B021-9A3C5E8F1D74";
        public const string JobName = "Bulk tagging content";

        private readonly IContentRepository _contentRepository;
        private readonly IContentVersionRepository _contentVersionRepository;
        private readonly ISettingRepository _settingRepository;
        private readonly IUrlResolver _urlResolver;
        private readonly IBlobFactory _blobFactory;

        private bool _stopSignaled;
        private GenericMedia? _jobDataMediaFile;

        public BulkTaggingJob(
            IContentRepository contentRepository,
            IContentVersionRepository contentVersionRepository,
            ISettingRepository settingRepository,
            IUrlResolver urlResolver,
            IBlobFactory blobFactory)
        {
            IsStoppable = true;
            _contentRepository = contentRepository;
            _contentVersionRepository = contentVersionRepository;
            _settingRepository = settingRepository;
            _urlResolver = urlResolver;
            _blobFactory = blobFactory;
        }

        public override void Stop()
        {
            _stopSignaled = true;
            OnStatusChanged("Stop requested. Finishing current page…");
        }

        public override string Execute()
        {
            // 1. Build tag name→ContentReference lookup dictionaries from SiteSettings.
            SiteSettingsPage siteSettings;
            try
            {
                siteSettings = _settingRepository.GetGlobalSiteSettings();
            }
            catch (Exception ex)
            {
                throw new ArgumentNullException($"Could not retrieve site settings: {ex.Message}");
            }
            
            OnStatusChanged("Reading job data…");
            
            // 2. Load the JSON job data stored by BulkTaggingParserService.
            var jobData = ReadJobData();
            
            if (jobData == null || jobData.Rows.Count == 0)
            {
                throw new ArgumentException("No job data found. Please upload an Excel file via /BulkTagging/Index and try again.");
            }

            OnStatusChanged($"Job data loaded. {jobData.Rows.Count} row(s) to process.");

            var marketLookup = BuildTagLookup(siteSettings.MarketTagContainer);
            var contentTypeLookup = BuildTagLookup(siteSettings.ContentTypeContainer);
            var categoryLookup = BuildTagLookup(siteSettings.CategoryTagContainer);
            var internalTagLookup = BuildTagLookup(siteSettings.InternalTagContainer);

            // 3. Process each row.
            int processed = 0, skipped = 0, errors = 0;
            var report = new List<BulkTaggingReportRow>();

            foreach (var row in jobData.Rows)
            {
                if (_stopSignaled)
                {
                    break;
                }

                var reportRow = new BulkTaggingReportRow { Url = row.Url };

                try
                {
                    var urlBuilder = new UrlBuilder(row.Url);

                    if (_urlResolver.Route(urlBuilder) is not PublicContentPage page)
                    {
                        OnStatusChanged($"Skipping '{row.Url}': could not be resolved to a page.");
                        reportRow.Status = BulkTaggingReportRowStatus.Skipped;
                        reportRow.ErrorMessage = "URL could not be resolved to a page.";
                        skipped++;
                        report.Add(reportRow);
                        continue;
                    }

                    // Check if a draft version exists
                    var draftVersionLink = GetLatestDraftVersionLink(page.ContentLink);
                    var isDraft = draftVersionLink != null;
                    var warnings = new List<string>();
                    var isMasterLanguage = page.MasterLanguage.Equals(page.Language);

                    // If draft exists, update both draft and published versions
                    // If no draft, update only the published version
                    List<PublicContentPage> versionsToUpdate = [];

                    if (isDraft)
                    {
                        // Save published version first, then draft — so draft remains the latest in the version panel.
                        var publishedPage = _contentRepository.Get<PublicContentPage>(
                            page.ContentLink,
                            new LoaderOptions { LanguageLoaderOption.FallbackWithMaster() });
                        if (publishedPage != null && publishedPage.Status == VersionStatus.Published)
                            versionsToUpdate.Add(publishedPage);

                        var draftPage = _contentRepository.Get<PublicContentPage>(draftVersionLink);
                        if (draftPage != null)
                            versionsToUpdate.Add(draftPage);
                    }
                    else
                    {
                        // No draft - just update the published version
                        versionsToUpdate.Add(page);
                    }

                    if (versionsToUpdate.Count == 0)
                    {
                        reportRow.Status = BulkTaggingReportRowStatus.Skipped;
                        reportRow.ErrorMessage = "No version available to update.";
                        skipped++;
                        report.Add(reportRow);
                        continue;
                    }

                    // Apply tag changes to each version
                    foreach (var pageVersion in versionsToUpdate)
                    {
                        if (pageVersion.CreateWritableClone() is not PublicContentPage writableClone)
                        {
                            continue;
                        }

                        // Apply market tags (required field — Clear is forbidden; Remove must leave at least one).
                        if (row.MarketTagAction.HasValue)
                        {
                            reportRow.MarketTagAction = row.MarketTagAction.Value.ToString();
                            reportRow.MarketTagDetails = string.Join("; ", row.MarketTagNames);

                            if (row.MarketTagAction.Value == BulkTaggingAction.Clear)
                            {
                                if (pageVersion == versionsToUpdate.First())
                                    warnings.Add("Market tags skipped: Clear action is not allowed because market tag is required.");
                            }
                            else if (row.MarketTagAction.Value == BulkTaggingAction.Remove)
                            {
                                var (marketMatched, marketUnmatched) = ResolveTagRefs(row.MarketTagNames, marketLookup, siteSettings.MarketTagContainer);
                                var afterRemove = ApplyListAction(writableClone.MarketVisible, marketMatched, BulkTaggingAction.Remove);
                                if (afterRemove.Count == 0)
                                {
                                    if (pageVersion == versionsToUpdate.First())
                                        warnings.Add("Market tags skipped: Remove action would leave the page with no market tags, which is not allowed.");
                                }
                                else
                                {
                                    writableClone.MarketVisible = afterRemove;
                                }
                                if (marketUnmatched.Count > 0 && pageVersion == versionsToUpdate.First())
                                    warnings.Add($"Market tags not found: {string.Join("; ", marketUnmatched)}");
                            }
                            else
                            {
                                var (marketMatched, marketUnmatched) = ResolveTagRefs(row.MarketTagNames, marketLookup, siteSettings.MarketTagContainer);
                                writableClone.MarketVisible = ApplyListAction(writableClone.MarketVisible, marketMatched, row.MarketTagAction.Value);
                                if (marketUnmatched.Count > 0 && pageVersion == versionsToUpdate.First())
                                    warnings.Add($"Market tags not found: {string.Join("; ", marketUnmatched)}");
                            }
                        }

                        // Apply content type tag (single value — master language only).
                        if (row.ContentTypeTagAction.HasValue)
                        {
                            reportRow.ContentTypeTagAction = row.ContentTypeTagAction.Value.ToString();
                            reportRow.ContentTypeTagDetails = row.ContentTypeTagName ?? string.Empty;
                            if (!isMasterLanguage)
                            {
                                if (pageVersion == versionsToUpdate.First())
                                    warnings.Add($"Content type tag skipped: only editable on the master language version (current: {page.Language.Name}, master: {page.MasterLanguage.Name}).");
                            }
                            else
                            {
                                var (contentTypeMatched, contentTypeUnmatched) = ResolveTagRefs([row.ContentTypeTagName ?? string.Empty], contentTypeLookup, siteSettings.ContentTypeContainer);
                                writableClone.ContentTypeTag = ApplySingleAction(
                                    writableClone.ContentTypeTag,
                                    contentTypeMatched.FirstOrDefault(),
                                    row.ContentTypeTagAction.Value) as PageReference;
                                if (contentTypeUnmatched.Count > 0 && pageVersion == versionsToUpdate.First())
                                    warnings.Add($"Content type tags not found: {string.Join("; ", contentTypeUnmatched)}");
                            }
                        }

                        // Apply category tags (master language only).
                        if (row.CategoryTagAction.HasValue)
                        {
                            reportRow.CategoryTagAction = row.CategoryTagAction.Value.ToString();
                            reportRow.CategoryTagDetails = string.Join("; ", row.CategoryTagNames);
                            if (!isMasterLanguage)
                            {
                                if (pageVersion == versionsToUpdate.First())
                                    warnings.Add($"Category tags skipped: only editable on the master language version (current: {page.Language.Name}, master: {page.MasterLanguage.Name}).");
                            }
                            else
                            {
                                var (categoryMatched, categoryUnmatched) = ResolveTagRefs(row.CategoryTagNames, categoryLookup, siteSettings.CategoryTagContainer);
                                if (row.CategoryTagAction.Value == BulkTaggingAction.Add)
                                {
                                    var existingCount = writableClone.ContentTags?.Count ?? 0;
                                    var newUniqueCount = categoryMatched
                                        .Count(i => writableClone.ContentTags == null ||
                                                    !writableClone.ContentTags.Any(e => e.CompareToIgnoreWorkID(i)));
                                    if (existingCount + newUniqueCount > 3)
                                    {
                                        if (pageVersion == versionsToUpdate.First())
                                            warnings.Add($"Category tags skipped: adding {newUniqueCount} tag(s) would exceed the maximum of 3 (current: {existingCount}).");
                                    }
                                    else
                                    {
                                        writableClone.ContentTags = ApplyListAction(writableClone.ContentTags, categoryMatched, row.CategoryTagAction.Value);
                                    }
                                }
                                else if (row.CategoryTagAction.Value == BulkTaggingAction.Replace)
                                {
                                    if (categoryMatched.Count > 3)
                                    {
                                        if (pageVersion == versionsToUpdate.First())
                                            warnings.Add(
                                                $"Category tags skipped: Replace action would exceed the maximum of 3 tags (attempting to set {categoryMatched.Count}).");
                                    }
                                    else
                                    {
                                        writableClone.ContentTags = ApplyListAction(writableClone.ContentTags, categoryMatched, row.CategoryTagAction.Value);
                                    }
                                }
                                else
                                {
                                    writableClone.ContentTags = ApplyListAction(writableClone.ContentTags, categoryMatched, row.CategoryTagAction.Value);
                                }
                                if (categoryUnmatched.Count > 0 && pageVersion == versionsToUpdate.First())
                                    warnings.Add($"Category tags not found: {string.Join("; ", categoryUnmatched)}");
                            }
                        }

                        // Apply internal tags.
                        if (row.InternalTagAction.HasValue)
                        {
                            var (internalMatched, internalUnmatched) = ResolveTagRefs(row.InternalTagNames, internalTagLookup, siteSettings.InternalTagContainer);
                            writableClone.InternalTags = ApplyListAction(writableClone.InternalTags, internalMatched, row.InternalTagAction.Value);
                            reportRow.InternalTagAction = row.InternalTagAction.Value.ToString();
                            reportRow.InternalTagDetails = string.Join("; ", row.InternalTagNames);
                            if (internalUnmatched.Count > 0 && pageVersion == versionsToUpdate.First())
                                warnings.Add($"Internal tags not found: {string.Join("; ", internalUnmatched)}");
                        }

                        _contentRepository.Save(writableClone, SaveAction.Patch, AccessLevel.NoAccess);

                        // Ensure the draft save gets a strictly later timestamp than the published save,
                        // so the version panel always shows draft above published.
                        if (pageVersion != versionsToUpdate.Last())
                            System.Threading.Thread.Sleep(1100);
                    }

                    if (isDraft)
                        warnings.Add("Page has draft version. Both draft and published versions have been updated.");

                    reportRow.Status = warnings.Count > 0
                        ? BulkTaggingReportRowStatus.SuccessWithWarnings
                        : BulkTaggingReportRowStatus.Success;

                    if (warnings.Count > 0)
                        reportRow.ErrorMessage = string.Join(" | ", warnings);
                    
                    processed++;

                    OnStatusChanged($"Processed {processed}/{jobData.Rows.Count}: '{row.Url}'");
                }
                catch (Exception ex)
                {
                    OnStatusChanged($"Error processing '{row.Url}': {ex.Message}");
                    reportRow.Status = BulkTaggingReportRowStatus.Error;
                    reportRow.ErrorMessage = ex.Message;
                    errors++;
                }

                report.Add(reportRow);
            }

            // 4. Rename the job data file to indicate completion and prevent re-processing on next job run.
            if (!_stopSignaled)
            {
                RenameJobDataFile();
            }

            // 5. Save CSV report and build download link.
            var reportFileName = $"bulk-tagging-report_{DateTime.UtcNow:yyyy-MM-dd_HH-mm-ss}.csv";
            var reportCsvBlob = SaveReportCsv(report, reportFileName);

            var stopNote = _stopSignaled ? " (job was stopped early)" : string.Empty;
            return $"Bulk tagging completed{stopNote}. Processed: {processed}, Skipped: {skipped}, Errors: {errors}. " +
                   $"<a href='{JobHelper.GetDownLoadUrl(reportCsvBlob, JobName.Replace(" ", "-"), FileExtension.Csv)}' target='_blank' rel='noopener'>Download report</a>.";
        }

        /// <summary>
        /// Reads and de-serializes the job data JSON stored in the CMS blob.
        /// </summary>
        private BulkTaggingJobData? ReadJobData()
        {
            try
            {
                var scheduledJobsFolder = ContentReference.GlobalBlockFolder
                    .GetOrCreateChildNode<ContentAssetFolder>(Shared.Constants.ScheduledJobsStorageFolderName);

                var bulkTaggingFolder = scheduledJobsFolder.ContentLink
                    .GetOrCreateChildNode<ContentAssetFolder>(BulkTaggingController.ScheduledJobStorageFolderName);

                var mediaFile = _contentRepository
                    .GetChildren<GenericMedia>(bulkTaggingFolder.ContentLink)
                    .FirstOrDefault(f => f.Name.Equals(BulkTaggingController.JobDataFileName, StringComparison.OrdinalIgnoreCase));

                if (mediaFile == null)
                {
                    return null;
                }

                _jobDataMediaFile = mediaFile;

                var blob = _blobFactory.GetBlob(mediaFile.BinaryData.ID);
                using var stream = blob.OpenRead();
                using var reader = new StreamReader(stream);
                var json = reader.ReadToEnd();

                return JsonConvert.DeserializeObject<BulkTaggingJobData>(json);
            }
            catch
            {
                return null;
            }
        }

        /// <summary>
        /// Renames the job data file to a timestamped "done" filename so it is not re-processed
        /// on the next job run. The date prefix uses ISO 8601 format (yyyy-MM-dd_HH-mm-ss) so that
        /// files sort newest-first when the CMS file listing is ordered by name descending.
        /// </summary>
        private void RenameJobDataFile()
        {
            if (_jobDataMediaFile == null)
            {
                return;
            }

            try
            {
                var completedName = $"done_{DateTime.UtcNow:yyyy-MM-dd_HH-mm-ss}.json";
                var writableMedia = _jobDataMediaFile.CreateWritableClone() as GenericMedia;
                if (writableMedia == null)
                {
                    return;
                }

                writableMedia.Name = completedName;
                _contentRepository.Save(writableMedia, SaveAction.Patch, AccessLevel.NoAccess);
            }
            catch
            {
                // Non-critical — the job succeeded even if the rename fails.
            }
        }

        /// <summary>
        /// Returns the versioned <see cref="ContentReference"/> (including the version ID) of the
        /// most recent draft for the given content, or <c>null</c> if the latest version is not a draft.
        /// <para>
        /// <see cref="IUrlResolver"/> always routes to the published version, so we must consult
        /// <see cref="IContentVersionRepository"/> to find any pending draft and load it directly
        /// instead of branching a new version from the published page.
        /// </para>
        /// </summary>
        private ContentReference? GetLatestDraftVersionLink(ContentReference contentLink)
        {
            var latest = _contentVersionRepository
                .List(contentLink)
                .OrderByDescending(v => v.Saved)
                .FirstOrDefault();

            return latest?.Status == VersionStatus.CheckedOut ? latest.ContentLink : null;
        }

        /// <summary>
        /// Builds a name→ContentReference lookup from all descendant pages of the tag container.
        /// </summary>
        private Dictionary<string, ContentReference> BuildTagLookup(PageReference? container)
        {
            var result = new Dictionary<string, ContentReference>(StringComparer.OrdinalIgnoreCase);

            if (ContentReference.IsNullOrEmpty(container))
            {
                return result;
            }

            foreach (var descendant in _contentRepository.GetDescendents(container))
            {
                if (_contentRepository.TryGet<PageData>(descendant, out var page) &&
                    !result.ContainsKey(page.Name))
                {
                    result[page.Name] = page.ContentLink;
                }
            }

            return result;
        }

        /// <summary>
        /// Maps a list of tag names to their resolved ContentReferences.
        /// Returns both matched <see cref="ContentReference"/> values and the names that could not be resolved.
        /// </summary>
        private (List<ContentReference> Matched, List<string> Unmatched) ResolveTagRefs(
            List<string> names,
            Dictionary<string, ContentReference> lookup,
            ContentReference? container)
        {
            var matched = new List<ContentReference>();
            var unmatched = new List<string>();

            foreach (var name in names)
            {
                if (string.IsNullOrWhiteSpace(name))
                    continue;

                var trimmedName = name.Trim();

                if (lookup.TryGetValue(trimmedName, out var contentRef))
                {
                    matched.Add(contentRef);
                }
                else
                {
                    unmatched.Add(trimmedName);
                }
            }

            return (matched, unmatched);
        }

        /// <summary>
        /// Applies the specified <see cref="BulkTaggingAction"/> to a multi-value tag list.
        /// </summary>
        private static IList<ContentReference> ApplyListAction(
            IList<ContentReference>? existing,
            List<ContentReference> incoming,
            BulkTaggingAction action)
        {
            var current = existing?.ToList() ?? [];

            return action switch
            {
                BulkTaggingAction.Add =>
                    current
                        .Union(incoming, ContentReferenceComparer.Default)
                        .ToList(),

                BulkTaggingAction.Replace when incoming.Count > 0 =>
                    incoming,

                BulkTaggingAction.Remove =>
                    current
                        .Where(r => !incoming.Any(i => i.CompareToIgnoreWorkID(r)))
                        .ToList(),

                BulkTaggingAction.Clear =>
                    [],

                _ => current
            };
        }

        /// <summary>
        /// Applies the specified <see cref="BulkTaggingAction"/> to a single-value tag reference.
        /// </summary>
        private static ContentReference? ApplySingleAction(
            ContentReference? existing,
            ContentReference? incoming,
            BulkTaggingAction action)
        {
            return action switch
            {
                BulkTaggingAction.Add when ContentReference.IsNullOrEmpty(existing) => incoming,
                BulkTaggingAction.Replace when incoming != null => incoming,
                BulkTaggingAction.Remove when existing != null && incoming != null &&
                                              existing.CompareToIgnoreWorkID(incoming) => null,
                BulkTaggingAction.Clear => null,
                _ => existing
            };
        }

        /// <summary>
        /// Serialises <paramref name="rows"/> to CSV and stores the file as a <see cref="GenericMedia"/>
        /// blob inside the bulk-tagging scheduled jobs folder so it can be served by
        /// <see cref="BulkTaggingController.DownloadReport"/>.
        /// </summary>
        protected virtual Blob? SaveReportCsv(List<BulkTaggingReportRow> rows, string fileName)
        {
            try
            {
                var csv = BuildCsv(rows);
                var csvBytes = Encoding.UTF8.GetBytes(csv);

                var bulkTaggingFolder = ContentReference.GlobalBlockFolder
                    .GetOrCreateChildNode<ContentAssetFolder>(Shared.Constants.ScheduledJobsStorageFolderName)
                    .ContentLink
                    .GetOrCreateChildNode<ContentAssetFolder>(BulkTaggingController.ScheduledJobStorageFolderName);

                var mediaFile = _contentRepository.GetDefault<GenericMedia>(bulkTaggingFolder.ContentLink);
                mediaFile.Name = fileName;

                var blob = _blobFactory.CreateBlob(mediaFile.BinaryDataContainer, ".csv");
                using (var stream = blob.OpenWrite())
                {
                    stream.Write(csvBytes, 0, csvBytes.Length);
                }

                mediaFile.BinaryData = blob;
                _contentRepository.Save(mediaFile, SaveAction.Publish, AccessLevel.NoAccess);
                
                return blob;
            }
            catch
            {
                // Non-critical — report generation is best-effort.
            }

            return null;
        }

        /// <summary>
        /// Builds a RFC-4180 compliant CSV string from the report rows.
        /// </summary>
        protected virtual string BuildCsv(List<BulkTaggingReportRow> rows)
        {
            var sb = new StringBuilder();

            // Header
            sb.AppendLine("Url,MarketTagAction,MarketTagDetails,ContentTypeTagAction,ContentTypeTagDetails," +
                          "CategoryTagAction,CategoryTagDetails,InternalTagAction,InternalTagDetails,Status,ErrorMessage");

            foreach (var r in rows)
            {
                sb.AppendLine(string.Join(",",
                    CsvEscape(r.Url),
                    CsvEscape(r.MarketTagAction),
                    CsvEscape(r.MarketTagDetails),
                    CsvEscape(r.ContentTypeTagAction),
                    CsvEscape(r.ContentTypeTagDetails),
                    CsvEscape(r.CategoryTagAction),
                    CsvEscape(r.CategoryTagDetails),
                    CsvEscape(r.InternalTagAction),
                    CsvEscape(r.InternalTagDetails),
                    CsvEscape(r.Status.ToString()),
                    CsvEscape(r.ErrorMessage)));
            }

            return sb.ToString();
        }

        private static string CsvEscape(string? value)
        {
            if (string.IsNullOrEmpty(value))
            {
                return string.Empty;
            }

            if (value.Contains(',') || value.Contains('"') || value.Contains('\n') || value.Contains('\r'))
            {
                return $"\"{value.Replace("\"", "\"\"")}\"";
            }

            return value;
        }
    }
}
