namespace Ericsson.Website.Plugins.BulkTagging.Models
{
    public class BulkTaggingParseResult
    {
        public bool IsSuccess { get; set; }
        public string? ErrorMessage { get; set; }
        public int RowCount { get; set; }
    }
}
