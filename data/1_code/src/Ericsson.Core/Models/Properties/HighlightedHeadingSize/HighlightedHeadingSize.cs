using EPiServer.Shell.ObjectEditing;
using System.Collections.Generic;

namespace Ericsson.Core.Models.Properties.HighlightedHeadingSize
{
    /// <summary>
    /// Default heading size selection factory.
    /// </summary>
    /// <seealso cref="EPiServer.Shell.ObjectEditing.ISelectionFactory" />
    public class HighlightedHeadingSize : ISelectionFactory
    {
        public IEnumerable<ISelectItem> GetSelections(ExtendedMetadata metadata)
        {
            return new List<SelectItem>
            {
                new SelectItem {Value = Global.HeadingSize.H1, Text = "H1"},
                new SelectItem {Value = Global.HeadingSize.H2, Text = "H2"},
                new SelectItem {Value = Global.HeadingSize.H3, Text = "H3"},
            };
        }
    }
}