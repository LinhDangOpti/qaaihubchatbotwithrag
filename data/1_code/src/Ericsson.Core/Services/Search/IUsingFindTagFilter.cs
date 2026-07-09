using EPiServer.Core;
using System.Collections.Generic;

namespace Ericsson.Core.Services.Search
{
    /// <summary>
    /// Find index list tag filters interface
    /// </summary>
    public interface IUsingFindTagFilter
    {
        /// <summary>
        /// Available content type tags ids
        /// </summary>
        public IList<ContentReference> ContentTypeTags { get; set; }
        
        /// <summary>
        /// Available category tags ids
        /// </summary>
        public IList<ContentReference> CategoryTags { get; set; }
        
        /// <summary>
        /// Available market tags ids
        /// </summary>
        public IList<ContentReference> MarketTags { get; set; }
        
        /// <summary>
        /// Available internal content tags ids
        /// </summary>
        public IList<ContentReference> InternalTags { get; set; }
    }
}
