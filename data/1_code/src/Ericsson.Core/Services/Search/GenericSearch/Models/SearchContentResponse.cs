using EPiServer.Find.Helpers.Text;
using System.Collections.Generic;

namespace Ericsson.Core.Services.Search.GenericSearch.Models
{
    /// <summary>
    /// Search content information 
    /// </summary>
    /// <typeparam name="T"></typeparam>
    public class SearchContentResponse<T> where T : class
    {
        /// <summary>
        /// Total query time by milliseconds
        /// </summary>
        public long QueryTime { get; set; }
        
        /// <summary>
        /// Total hits
        /// </summary>
        public int Total => Data?.Count ?? 0;
        
        /// <summary>
        /// page size
        /// </summary>
        public int PageSize { get; set; }
        
        /// <summary>
        /// page number
        /// </summary>
        public int PageNumber { get; set; }
        
        /// <summary>
        /// Request is success
        /// </summary>
        public bool IsSuccess => ErrorMessage.IsNullOrWhiteSpace();
        
        /// <summary>
        /// Error message
        /// </summary>
        public string ErrorMessage { get; set; }
        
        /// <summary>
        /// List search data items
        /// </summary>
        public List<T> Data { get; set; }

    }
}
