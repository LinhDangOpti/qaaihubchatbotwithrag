using System;
using System.Collections.Generic;

namespace Ericsson.Core.Models.ViewModels
{
    /// <summary>
    /// This object used to contain all meta data for a page.
    /// It can be populated differently depending of the PageType. 
    /// </summary>
    public class MetaDataModel
    {
        /// <summary>
        /// Gets or sets a value indicating whether " - Ericsson" will be appended to the browser title.
        /// </summary>
        /// <value>
        ///   <c>true</c> if  - Ericsson" will be appended to the browser title; otherwise, <c>false</c>.
        /// </value>
        public bool AppendBrowserTitleSuffix { get; set; }

        /// <summary>
        /// The meta dcterms.title
        /// </summary>
        public string Title { get; set; }

        /// <summary>
        /// The meta description
        /// </summary>
        public string Description { get; set; }

        /// <summary>
        /// The meta keywords
        /// </summary>
        public string Keywords { get; set; }

        /// <summary>
        /// The meta keywords
        /// </summary>
        public string WordCloudKeywords { get; set; }

        /// <summary>
        /// The meta geo.region
        /// </summary>
        public string Location { get; set; }

        /// <summary>
        /// The meta buildversion (version of the binaries)
        /// </summary>
        public string BuildVersion { get; set; }

        /// <summary>
        /// The meta disqusshortname
        /// </summary>
        public string DisqusShortname { get; set; }

        /* OpenGraph meta data (Facebook, Twitter etc) */
        public string FacebookAppId { get; set; }
        public string OpenGraphType { get; set; }
        public string OpenGraphTitle { get; set; }
        public string OpenGraphDescription { get; set; }
        public string OpenGraphImage { get; set; }
        public string OpenGraphImageAlt { get; set; }
        public string OpenGraphUrl { get; set; }
        public string OpenGraphSiteName { get; set; }

        /// <summary>
        /// The meta pageid
        /// </summary>
        public int PageId { get; set; }

        /// <summary>
        /// The name of the specific page.
        /// </summary>
        public string PageName { get; set; }
        public string PageSegment { get; set; }

        /// <summary>
        /// The meta dcterms.created
        /// </summary>
        public DateTime Created { get; set; }

        /// <summary>
        /// the meta dcterms.issued
        /// </summary>
        public DateTime Issued { get; set; }

        /// <summary>
        /// The meta dcterms.modified
        /// </summary>
        public DateTime Changed { get; set; }
        public string ContentOwner { get; set; }

        /// <summary>
        /// The meta dcterms.type
        /// </summary>
        public string ContentType { get; set; }

        /// <summary>
        /// The meta link rel="canonical"
        /// </summary>
        public string CanonicalUrl { get; set; }

        /// <summary>
        /// The meta dcterms.rights
        /// </summary>
        public string LegalPageUrl { get; set; }

        /// <summary>
        /// The meta languagecode (first two letters)
        /// </summary>
        public string LanguageCode { get; set; }

        /// <summary>
        /// Gets or sets the list of href lang & url.
        /// </summary>
        /// <value>
        /// The href langs.
        /// </value>
        public List<Tuple<string, string>> HrefLangs { get; set; }

        /// <summary>
        /// The meta robots
        /// </summary>
        public string RobotsTag { get; set; }

        /// <summary>
        /// The Content Tags assciated for current page
        /// </summary>
        public string PageCategoryTags { get; set; }

        /// <summary>
        /// The Hashtags assciated for current page
        /// </summary>
        public string PageHashTags { get; set; }

        /// <summary>
        /// The topic Tags assciated for current page
        /// </summary>
        public string PageTopicTags { get; set; }

        /// <summary>
        /// The e.internaltags for GA
        /// </summary>
        public string InternalTags { get; set; }

        /// <summary>
        /// The e.contributor for GA
        /// </summary>
        public string Contributors { get; set; }

        /// <summary>
        /// The e.contenttype for GA
        /// </summary>
        public string ContentTypeTag { get; set; }

        /// <summary>
        /// Use to flag if a page is boosted in gst and find search. See #8419.
        /// </summary>
        public bool IsPrioritizedLandingPage { get; set; }
    }
}