#nullable enable
using System.Collections.Generic;
using System.Linq;
using System.Text;
using EnumsNET;
using Ericsson.Core.Models.Dds;
using Ericsson.Core.Models.Pages.Abstractions;

namespace Ericsson.Core.Schedulers.ContentMailOwnerJobs.Models
{
    /// <summary>
    /// Update mail owner result information
    /// </summary>
    public class UpdateMailOwnerResult
    {
        /// <summary>
        /// Update Job Setting 
        /// </summary>
        public BaseMailOwnerMapping MailOwnerMapping { get; set; } = null!;
        public StringBuilder SummaryMessage { get; set; } = new();
        
        /// <summary>
        /// List pages which job run update mail
        /// </summary>
        public List<UpdatePageResult> UpdatePageResults { get; set; } = new();

        public override string ToString()
        {
            var jobInfo = $"{MailOwnerMapping.RootId}";

            if (UpdatePageResults.Any())
            {
                var successCount = UpdatePageResults.Count(m => m.UpdateState == UpdateMailOwnerState.Success);
                var failCount = UpdatePageResults.Count(m => m.UpdateState == UpdateMailOwnerState.Error);
                var notChangeCount = UpdatePageResults.Count - successCount - failCount;
                SummaryMessage.AppendLine($" - Update detail results: success: {successCount}, fail: {failCount}, notChanged: {notChangeCount}");
                foreach (var pagesByState in UpdatePageResults.GroupBy(m => m.UpdateState).OrderByDescending(m => m.Key))
                {
                    SummaryMessage.AppendLine();
                    SummaryMessage.AppendLine($"  -  {pagesByState.Key.AsString()}");
                    foreach (var page in pagesByState)
                    {
                        SummaryMessage.AppendLine($"     -  {page}");
                    }
                    SummaryMessage.AppendLine();
                }
            }
            else
            {
                SummaryMessage.AppendLine("No items updated");
            }

            var message = new StringBuilder();
            message.AppendLine(MailOwnerMapping.ToString());
            message.AppendLine(SummaryMessage.ToString());

            return $"{message}";
        }

    }
    
    /// <summary>
    /// Update mail owner result
    /// </summary>
    public class UpdatePageResult
    {
        
        /// <summary>
        /// Update mail owner page
        /// </summary>
        public PublicContentPage UpdatePage { get; set; } = null!;
        
        public string? Message { get; set; }

        /// <summary>
        /// Update mail owner state
        /// </summary>
        public UpdateMailOwnerState UpdateState { get; set; }


        public string GetContentInfo()
        {
            return $"{UpdatePage.Name} ({UpdatePage.ContentLink.ID} - {UpdatePage.Language.Name})";
        }

        public override string ToString()
        {
            
            var contentInfo = GetContentInfo();
            var result = $"{contentInfo} - {UpdateState.AsString()}";
            
            if (string.IsNullOrWhiteSpace(Message))
            {
                return result;
            }

            return result + $": {Message}";
        }
    }

    /// <summary>
    /// Update mail owner state
    /// </summary>
    public enum UpdateMailOwnerState
    {
        /// <summary>
        /// Nothing change
        /// </summary>
        None,
        /// <summary>
        /// Page update successfully
        /// </summary>
        Success,
        /// <summary>
        /// Page update got error
        /// </summary>
        Error
    }
}