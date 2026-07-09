using System;
using Ericsson.Core.Business;

namespace Ericsson.Core.Models.ViewModels.Layouts
{
    /// <summary>
    /// MVC view model for related contents section.
    /// </summary>
    public class RelatedContentsModel
    {
        /// <summary>
        /// Gets or sets the root node identifier.
        /// </summary>
        /// <value>
        /// The root node identifier.
        /// </value>
        public int RootNodeId { get; set; }

        /// <summary>
        /// Gets or sets the current content identifier.
        /// </summary>
        /// <value>
        /// The current content identifier.
        /// </value>
        public int CurrentContentId { get; set; }

        /// <summary>
        /// Gets or sets the current content type identifier.
        /// </summary>
        /// <value>
        /// The current content type identifier.
        /// </value>
        public int CurrentContentTypeId { get; set; }

        /// <summary>
        /// Gets or sets the abstract content type to inject to generic Find method (will override the ContentTypeId).
        /// This method is useful if we need to get all contents base on a generic abstract type (IE: listable page, news item base page ...)
        /// </summary>
        /// <value>
        /// The abstract type to override.
        /// </value>
        public Type OverrideAbstractType { get; set; }

        /// <summary>
        /// Gets or sets the size.
        /// </summary>
        /// <value>
        /// The size.
        /// </value>
        public int Size { get; set; }

        /// <summary>
        /// Get and set content data from Bright Edge's API
        /// </summary>
        public object BrightEdgeContent { get; set; }

        public RelatedContentSource? Source { get; set; }
    }
}
