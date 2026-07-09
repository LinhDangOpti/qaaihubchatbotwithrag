using EPiServer;
using EPiServer.Core;
using EPiServer.DataAbstraction;
using EPiServer.DataAccess;
using EPiServer.PlugIn;
using EPiServer.Security;
using Ericsson.Application.Contracts.YoutubeData;
using Ericsson.Core.Helpers;
using Ericsson.Core.Models.Blocks;
using Ericsson.Core.Models.Interfaces;
using Ericsson.Core.Models.Pages;
using Ericsson.Core.Schedulers.Base;
using Ericsson.Core.Services.Interfaces.Logging;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace Ericsson.Core.Schedulers.YoutubeMetadataJob
{
    [ScheduledPlugIn(GUID = "341DC665-D2F1-4350-B80A-52B8BD001E28",
        DisplayName = "Youtube microdata creation job - customized",
        Description =
            "Fetching youtube api to save youtube microdata if changed into content")]
    public class YoutubeDataScheduleJob(
        IContentTypeRepository contentTypeRepository,
        IContentRepository contentRepository,
        IYoutubeDataService youtubeDataService,
        IWebsiteLogger logger)
        : EricssonBaseScheduleJobAsync
    {
        protected override async Task<string> ExecuteAsync()
        {
            OnMessageChanged("Starting Youtube Metadata Schedule Job...");

            OnMessageChanged("Start getting all youtube video blocks...");
            var videoContents = GetContentHasYoutubeData();
            var dict = new Dictionary<string, List<IHasYoutubeMicroData>>();

            foreach (var content in videoContents)
            {
                var id = content.GetYoutubeId();
                if (string.IsNullOrEmpty(id)) continue;
                if (dict.TryAdd(id, [content])) continue;
                dict.TryGetValue(id, out var list);
                list?.Add(content);
            }
            OnMessageChanged("Finish getting youtube video blocks...");

            OnMessageChanged("Start fetching youtube micro data ...");
            var fetchResult = await youtubeDataService.FetchVideoMetadataAsync(dict.Keys.ToList()).ConfigureAwait(false);
            if (fetchResult.FailedVideoIds.Count > 0)
            {
                OnMessageChanged($"{fetchResult.FailedVideoIds.Count} ids were failed when fetching data: {string.Join(", ", fetchResult.FailedVideoIds)}", shouldLog: true, addToSummary: true);
            }
            OnMessageChanged("Finish fetching youtube micro data ...");

            OnMessageChanged("Start updating youtube video blocks ...");
            var jobResult = UpdateYoutubeMetadata(fetchResult.SuccessfulResults, dict);
            OnMessageChanged("Finish updating youtube video blocks ...");

            if (jobResult.SuccessUpdatedContentIds.Count == 0 && jobResult.FailedUpdatedContentIds.Count == 0)
            {
                return "There is no block need to update.";
            }

            BuildSummaryMessage(jobResult);
            return GetSummary();
        }

        private List<IHasYoutubeMicroData> GetContentHasYoutubeData()
        {
            var result = new List<IHasYoutubeMicroData>();
            var youtubeContentTypes = contentTypeRepository.List()
                .Where(type => type.ModelType != null &&
                               type.ModelType.IsAssignableTo(typeof(IHasYoutubeMicroData))).ToList();
            var contentRefByLangs = ContentTypeHelpers.GetContentRefGroupByLang(youtubeContentTypes);
            foreach (var contentRefByLang in contentRefByLangs)
            {
                var contents = contentRepository
                    .GetItems(contentRefByLang.ContentReferences, new CultureInfo(contentRefByLang.Language))
                    .OfType<IHasYoutubeMicroData>().ToList();
                result.AddRange(contents);
            }
            return result;
        }

        private JobResult UpdateYoutubeMetadata(List<VideoResponse> videoResponses, Dictionary<string, List<IHasYoutubeMicroData>> dict)
        {
            var result = new JobResult();
            foreach (var videoResponse in videoResponses)
            {
                if (!dict.TryGetValue(videoResponse.Id, out var contents)) continue;
                foreach (var content in contents)
                {
                    var contentId = (content as IContent)?.ContentLink?.ID.ToString() ?? string.Empty;
                    try
                    {
                        if (content is not ContentData contentData) continue;
                        if (contentData.CreateWritableClone() is not IHasYoutubeMicroData clone) continue;
                        clone.Title = videoResponse.Snippet.Title;
                        clone.Description = videoResponse.Snippet.Description;
                        clone.Duration = videoResponse.ContentDetails.Duration;
                        clone.UploadDate = videoResponse.Snippet.PublishedAt;
                        clone.ThumbnailUrl = videoResponse.Snippet.Thumbnails.Default.Url;
                        contentRepository.Save(clone as IContent, SaveAction.Patch, AccessLevel.NoAccess);
                        
                        if (!string.IsNullOrEmpty(contentId))
                        {
                            result.SuccessUpdatedContentIds.Add(contentId);
                        }
                    }
                    catch (Exception e)
                    {
                        logger.Error(e, $"Something happened when updating content {contentId}");
                        if (!string.IsNullOrEmpty(contentId))
                        {
                            result.FailedUpdatedContentIds.Add(contentId);
                        }
                        
                    }
                }
            }
            return result;
        }

        private void BuildSummaryMessage(JobResult result)
        {
            var stringBuilder = new StringBuilder();
            stringBuilder.AppendLine($"Total success: {result.SuccessUpdatedContentIds.Count}");
            stringBuilder.AppendLine("Successfully updated block id:");
            foreach (var id in result.SuccessUpdatedContentIds)
            {
                stringBuilder.AppendLine(id);
            }

            stringBuilder.AppendLine($"Total failed: {result.FailedUpdatedContentIds.Count}");
            stringBuilder.AppendLine("Failed to update block id:");
            foreach (var id in result.FailedUpdatedContentIds)
            {
                stringBuilder.AppendLine(id);
            }
            OnMessageChanged(stringBuilder.ToString(), shouldLog: true, addToSummary: true);
        }
    }
}