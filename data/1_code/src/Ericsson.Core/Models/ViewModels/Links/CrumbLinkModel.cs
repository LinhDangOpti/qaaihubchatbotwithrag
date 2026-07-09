using EPiServer.Core;

namespace Ericsson.Core.Models.ViewModels.Links
{
    /// <summary>View model class for Breadcrumb menu item link</summary>
    public class CrumbLinkModel
    {
        /// <summary>Gets or sets the title.</summary>
        /// <value>The title.</value>
        public string Title { get; set; }

        /// <summary>Gets or sets the text.</summary>
        /// <value>The text.</value>
        public string Text { get; set; }

        /// <summary>Gets or sets the target content of the link.</summary>
        /// <value>The target content of the link.</value>
        public ContentReference TargetContent { get; set; }
    }
}
