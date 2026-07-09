using System.Collections.Generic;

namespace Ericsson.Core.WebApi.Models
{
    /// <summary>
    /// Base listing page query
    /// </summary>
    public class BaseListingQuery
    {
        /// <summary>
        /// page number
        /// </summary>
        public virtual int PageNum { get; set; } = 1;
        
        /// <summary>
        /// Page size
        /// </summary>
        public virtual int PageSize { get; set; } = 10;
        
        /// <summary>
        /// text query
        /// </summary>
        public virtual string Query { get; set; }
        
        /// <summary>
        /// query language
        /// </summary>
        public virtual string Lang { get; set; }
    }

    /// <summary>
    /// Location filter
    /// </summary>
    public interface ILocationFilter
    {
        /// <summary>
        /// disable auto detect location if locs is null or empty
        /// </summary>
        public bool DisableLocationDetect { get; set; }
        
        /// <summary>
        /// Specific user market
        /// </summary>
        public int? UserMarket { get; set; }

        
        /// <summary>
        /// location query
        /// </summary>
        public string Locs { get; set; }
        
        /// <summary>
        /// Location ids
        /// </summary>
        public IList<int> LocIds { get; set; }
    }
}
