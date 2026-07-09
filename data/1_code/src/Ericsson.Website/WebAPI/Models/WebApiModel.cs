using Ericsson.Core.Models;

namespace Ericsson.Website.WebApi.Models
{
    /// <summary>
    /// Base class for all web api model. This base class provides common properties such as Result & Error message.
    /// </summary>
    public abstract class WebApiModel
    {
        /// <summary>
        /// Gets or sets the error message.
        /// </summary>
        /// <value>
        /// The error message.
        /// </value>
        public string ErrorMessage { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this request is successful.
        /// </summary>
        /// <value>
        ///   <c>true</c> if the request is successful; otherwise, <c>false</c>.
        /// </value>
        public bool Result { get; set; }
        
        public long TotalMilliseconds { get; set; }

        public QuerySourceType QuerySourceType { get; set; }

    }
}