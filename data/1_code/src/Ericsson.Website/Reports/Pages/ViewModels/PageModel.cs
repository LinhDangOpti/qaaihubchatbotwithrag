namespace Ericsson.Website.Reports.Pages.ViewModels
{
    /// <summary>
    /// Response model for published page item.
    /// </summary>
    public class PageModel
    {
        public int PageId { get; set; }

        public string PageName { get; set; }

        public string PageLink { get; set; }

        public string SourceUrl { get; set; }

        public string PublicationDate { get; set; }

        public string PublicationStopped { get; set; }

        public string LastChanged { get; set; }

        public string ChangedBy { get; set; }

        public string Language { get; set; }

        public string PageType { get; set; }

        public string ContentOwnerEmail { get; set; }

        public string ContentType { get; set; }

        public string Category { get; set; }

        public string MarketTag { get; set; }

        public string InternalTag { get; set; }

        public string SearchEngineVisibility { get; set; }

        public string RedirectedUrl { get; set; }
    }
}