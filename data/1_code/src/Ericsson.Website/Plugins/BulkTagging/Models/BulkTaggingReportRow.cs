#nullable enable
namespace Ericsson.Website.Plugins.BulkTagging.Models
{
    /// <summary>
    /// Represents a single row in the bulk-tagging job CSV report.
    /// </summary>
    public class BulkTaggingReportRow
    {
        public string Url { get; set; } = string.Empty;

        /// <summary>Action applied to market tags (Add/Replace/Remove/Clear), or empty if not targeted.</summary>
        public string MarketTagAction { get; set; } = string.Empty;

        /// <summary>Comma-separated tag names involved in the market tag change.</summary>
        public string MarketTagDetails { get; set; } = string.Empty;

        /// <summary>Action applied to the content-type tag, or empty if not targeted.</summary>
        public string ContentTypeTagAction { get; set; } = string.Empty;

        public string ContentTypeTagDetails { get; set; } = string.Empty;

        /// <summary>Action applied to category tags, or empty if not targeted.</summary>
        public string CategoryTagAction { get; set; } = string.Empty;

        public string CategoryTagDetails { get; set; } = string.Empty;

        /// <summary>Action applied to internal tags, or empty if not targeted.</summary>
        public string InternalTagAction { get; set; } = string.Empty;

        public string InternalTagDetails { get; set; } = string.Empty;

        /// <summary>Overall outcome: Success, Skipped, or Error.</summary>
        public BulkTaggingReportRowStatus Status { get; set; } = BulkTaggingReportRowStatus.Error;

        /// <summary>Error or skip reason when <see cref="Status"/> is not Success.</summary>
        public string ErrorMessage { get; set; } = string.Empty;
    }

    public enum BulkTaggingReportRowStatus
    {
        Success,
        SuccessWithWarnings,
        Error,
        Skipped,
    }
}

