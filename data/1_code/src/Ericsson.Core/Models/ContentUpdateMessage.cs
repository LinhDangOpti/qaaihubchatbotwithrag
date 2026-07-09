#nullable enable
using EnumsNET;
using Ericsson.Core.Models.ViewModels.Entities.RecentlyChangedContents;

namespace Ericsson.Core.Models
{
    public class ContentUpdateMessage
    {
        public override string ToString()
        {
            var message =$"{PageData} - {Status.AsString()}";
            if (!string.IsNullOrWhiteSpace(Message))
            {
                message += $" - {Message}";
            }
            return message;
        }

        public UpdateModifiedDateInfo PageData { get; set; } = null!;

        public UpdateStatus Status { get; set; }
        public string? Message { get; set; }

      

        public static ContentUpdateMessage FetchPageError(UpdateModifiedDateInfo page) => new()
        {
            Status = UpdateStatus.Fail,
            PageData = page,
            Message = MessageText.FetchPageHtmlError
        };

        public static ContentUpdateMessage TooLargeContentError(UpdateModifiedDateInfo page) => new()
        {
            Status = UpdateStatus.Fail,
            PageData = page,
            Message = MessageText.TooLargeTextContent
        };

        public static ContentUpdateMessage GstError(UpdateModifiedDateInfo page) => new()
        {
            Status = UpdateStatus.Fail,
            PageData = page,
            Message = MessageText.GstErrorMessage
        };

        public static ContentUpdateMessage CmsError(UpdateModifiedDateInfo page) => new()
        {
            Status = UpdateStatus.Fail,
            PageData = page,
            Message = MessageText.CmsErrorMessage
        };

        public static ContentUpdateMessage Error(UpdateModifiedDateInfo page, string? message = null) => new()
        {
            Status = UpdateStatus.Fail,
            PageData = page,
            Message = message
        };
        public static ContentUpdateMessage Ok(UpdateModifiedDateInfo page, string? message = null) => new()
        {
            Status = UpdateStatus.Success,
            PageData = page,
            Message = message
        };
        
        
        public static ContentUpdateMessage NoChanged(UpdateModifiedDateInfo page, string? message = null) => new()
        {
            Status = UpdateStatus.None,
            PageData = page,
            Message = message,
        };
        
        public static ContentUpdateMessage ShortcutPage(UpdateModifiedDateInfo page) => new()
        {
            Status = UpdateStatus.None,
            PageData = page,
            Message = MessageText.ShortcutUsed
        };
    }
    
    public enum UpdateStatus
    {
        None,
        Success,
        Fail,
    }
    public struct MessageText
    {
        public const string TooLargeTextContent = "Too large text content";
        public const string FetchPageHtmlError = "Get page html content error";
        public const string GstErrorMessage = "Api from gst return error";
        public const string CmsErrorMessage = "Cms throw error";
        public const string ShortcutUsed = "Shortcut Used";
    }
}
