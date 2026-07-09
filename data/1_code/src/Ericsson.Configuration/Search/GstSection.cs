using Microsoft.Extensions.Configuration;

namespace Ericsson.Configuration.Search
{
    public class GstSection
    {
        private const string _sectionName = "gstSearch";

        public GstSection(IConfiguration configuration)
        {
            configuration.GetSection(_sectionName).Bind(this);
        }

        public string TokenUrl { get; set; }

        public string ClientId { get; set; }

        public string ClientSecret { get; set; }

        public string Scope { get; set; }

        public string SearchUrl { get; set; }

        /// <summary>
        /// Service Url handles autocomplete request
        /// </summary>
        public string AutocompleteUrl { get; set; }

        /// <summary>
        /// The backend Url handles click logs
        /// </summary>
        public string ClickBackendUrl { get; set; }

        /// <summary>
        /// Query access token. Must present in the request's query string before sending to GST.
        /// </summary>
        /// <value>
        /// The query token.
        /// </value>
        public string QueryToken { get; set; }

        /// <summary>
        /// Header access token (must present in the request header before sending to GST.
        /// </summary>
        /// <value>
        /// The header access token.
        /// </value>
        public string HeaderToken { get; set; }

        /// <summary>
        /// Gets or sets the referrer header for the request to GST search endpoint.
        /// </summary>
        /// <value>
        /// The referrer.
        /// </value>
        public string Referrer { get; set; }

        /// <summary>
        /// Gets or sets the CPI username (used to perform CPI request to get the actual CPI page redirect url).
        /// </summary>
        /// <value>
        /// The CPI username.
        /// </value>
        public string CpiUsername { get; set; }

        /// <summary>
        /// Gets or sets the CPI password (used to perform CPI request to get the actual CPI page redirect url).
        /// </summary>
        /// <value>
        /// The CPI password.
        /// </value>
        public string CpiPassword { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public bool UseAutocomplete { get; set; }
    }
}