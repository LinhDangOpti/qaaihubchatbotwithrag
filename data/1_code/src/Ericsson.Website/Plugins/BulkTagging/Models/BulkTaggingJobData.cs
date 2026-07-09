using System;
using System.Collections.Generic;

namespace Ericsson.Website.Plugins.BulkTagging.Models
{
    /// <summary>
    /// Serialised payload written to the CMS media asset "Scheduled jobs / Bulk tagging".
    /// The BulkTagging scheduled job reads this file and applies the tag changes.
    /// </summary>
    public class BulkTaggingJobData
    {
        /// <summary>Parsed and validated rows ready for processing.</summary>
        public List<BulkTaggingRowDto> Rows { get; set; } = [];

        /// <summary>Number of data rows successfully parsed (equals <see cref="Rows"/>.Count).</summary>
        public int TotalRows { get; set; }

        /// <summary>Number of rows skipped due to missing or blank URL.</summary>
        public int SkippedCount { get; set; }

        /// <summary>UTC timestamp when the file was parsed and stored.</summary>
        public DateTime CreatedAt { get; set; }
    }
}
