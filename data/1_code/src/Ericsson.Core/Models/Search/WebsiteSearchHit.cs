using System;

namespace Ericsson.Core.Models.Search
{
    public class WebsiteSearchHit : IWebsiteSearchHit
    {
        public string BreadCrumb { get; set; }

        public string Date { get; set; }

        public bool IsPromoted { get; set; }

        public string Snippet { get; set; }

        public string Target { get; set; }

        public string Title { get; set; }

        public string Url { get; set; }

        public string CpiDisplayUrl { get; set; }

        public string TrackUrl { get; set; }

        public bool IsCpi { get; set; }

        public bool HasOtherLanguages { get; set; }

        public Tuple<string,string>[] OtherLanguages { get; set; }

        /// <summary>
        /// Gets or sets the library (CPI metadata).
        /// </summary>
        /// <value>
        /// The library.
        /// </value>
        public string Library { get; set; }

        /// <summary>
        /// Gets or sets the document number (CPI metadata).
        /// </summary>
        /// <value>
        /// The document number.
        /// </value>
        public string DocumentNumber { get; set; }

        /// <summary>
        /// Gets or sets the type of the document  (CPI metadata).
        /// </summary>
        /// <value>
        /// The type of the document.
        /// </value>
        public string DocumentType { get; set; }
    }
}