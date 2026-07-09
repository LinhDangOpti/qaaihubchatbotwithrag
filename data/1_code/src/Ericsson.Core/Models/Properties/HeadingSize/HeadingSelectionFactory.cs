using EPiServer.Shell.ObjectEditing;
using System.Collections.Generic;

namespace Ericsson.Core.Models.Properties.HeadingSize
{
    /// <summary>
    /// Default heading size selection factory (h3 & h4).
    /// </summary>
    /// <seealso cref="EPiServer.Shell.ObjectEditing.ISelectionFactory" />
    public class HeadingSelectionFactory : ISelectionFactory
    {
        public IEnumerable<ISelectItem> GetSelections(ExtendedMetadata metadata)
        {
            // Default to H3 & H4
            return new List<SelectItem>
            {
                new SelectItem {Value = Global.HeadingSize.H2, Text = "H2"},
                new SelectItem {Value = Global.HeadingSize.H3, Text = "H3"},
                new SelectItem {Value = Global.HeadingSize.H4, Text = "H4"}
            };
        }
    }
}