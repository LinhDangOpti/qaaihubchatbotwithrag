using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Ericsson.Website.Plugins.BulkTagging.Models
{
    /// <summary>
    /// Represents a single parsed row from the bulk-tagging Excel file.
    /// Tag identifiers are stored as CMS content IDs resolved from the tag page names in the file.
    /// </summary>
    public class BulkTaggingRowDto
    {
        /// <summary>Page URL as read from the "URL" column.</summary>
        public string Url { get; set; } = string.Empty;

        /// <summary>Resolved CMS content IDs for the "Visible to market" column (multi-value).</summary>
        public List<string> MarketTagNames { get; set; } = [];
        
        [JsonConverter(typeof(JsonStringEnumConverter))]
        public BulkTaggingAction? MarketTagAction {get; set;}

        /// <summary>Resolved CMS content ID for the "Content type" column (single-value; null when absent).</summary>
        public string ContentTypeTagName { get; set; }

        [JsonConverter(typeof(JsonStringEnumConverter))]
        public BulkTaggingAction? ContentTypeTagAction {get; set;}
        
        /// <summary>Resolved CMS content IDs for the "Category" column (multi-value).</summary>
        public List<string> CategoryTagNames { get; set; } = [];

        [JsonConverter(typeof(JsonStringEnumConverter))]
        public BulkTaggingAction? CategoryTagAction {get; set;}
        
        /// <summary>Resolved CMS content IDs for the "Internal tags" column (multi-value).</summary>
        public List<string> InternalTagNames { get; set; } = [];
        
        [JsonConverter(typeof(JsonStringEnumConverter))]
        public BulkTaggingAction? InternalTagAction {get; set;}
    }
    
    public enum BulkTaggingAction
    {
        // Merge supplied tags into existing list
        Add,
        
        // Overwrite the tag property with only the supplied tags
        Replace,
        
        // Remove only the specified tags from the existing list
        Remove,
        
        // Remove all tags from the tag group on the page
        Clear
    }
}
