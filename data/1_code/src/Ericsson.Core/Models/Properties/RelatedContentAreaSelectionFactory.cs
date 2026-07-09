using EPiServer.Shell.ObjectEditing;
using Ericsson.Core.Models.Pages;
using System.Collections.Generic;

namespace Ericsson.Core.Models.Properties
{
    public class RelatedContentAreaSelectionFactory : ISelectionFactory
    {
        public IEnumerable<ISelectItem> GetSelections(ExtendedMetadata metadata)
        {
            return new List<SelectItem>
            {
                new() {Value = nameof(NewsItemPage), Text = "News"},
                new() {Value = nameof(PressReleasePage), Text = "Press release"},
                new() {Value = nameof(BlogPostPage), Text = "Blog post"}
            };
        }
    }
}