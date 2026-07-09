using System;

namespace Ericsson.Core.Models.Search
{
	public interface IWebsiteSearchHit
	{
		/// <summary>
		/// The Url where we should send the user if click on the search result title.
		/// </summary>
		string Url { get; set; }

        /// <summary>
        /// Gets or sets the cpi display URL (CPI result has different display url).
        /// </summary>
        /// <value>
        /// The cpi display URL.
        /// </value>
        string CpiDisplayUrl { get; set; }

        /// <summary>
        /// The Url used for click tracking
        /// </summary>
	    string TrackUrl { get; set; }

        /// <summary>
        /// The search result title.
        /// </summary>
        string Title { get; set; }

		/// <summary>
		/// The target for the URL.
		/// </summary>
		string Target { get; set; }

		/// <summary>
		/// The short description text for the search result.
		/// </summary>
		string Snippet { get; set; }

		/// <summary>
		/// The breadcrumbs for the search result.
		/// </summary>
		string BreadCrumb { get; set; }

		/// <summary>
		/// The date for the search result.
		/// </summary>
		string Date { get; set; }

		/// <summary>
		/// True/False if this hit is promoted and should be highlighted in some way on the SERP.
		/// </summary>
		bool IsPromoted { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this is a result from CPI.
        /// CPI result display a different url instead of the default uri.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this is a cpi result; otherwise, <c>false</c>.
        /// </value>
        bool IsCpi { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this result has other languages.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this result has other languages; otherwise, <c>false</c>.
        /// </value>
        bool HasOtherLanguages { get; set; }

        /// <summary>
        /// Gets or sets the other languages links.
        /// </summary>
        /// <value>
        /// The other languages links.
        /// </value>
        Tuple<string, string>[] OtherLanguages { get; set; }

        /// <summary>
        /// Gets or sets the library (CPI metadata).
        /// </summary>
        /// <value>
        /// The library.
        /// </value>
        string Library { get; set; }

        /// <summary>
        /// Gets or sets the document number (CPI metadata).
        /// </summary>
        /// <value>
        /// The document number.
        /// </value>
        string DocumentNumber { get; set; }

        /// <summary>
        /// Gets or sets the type of the document  (CPI metadata).
        /// </summary>
        /// <value>
        /// The type of the document.
        /// </value>
        string DocumentType { get; set; }

    }
}