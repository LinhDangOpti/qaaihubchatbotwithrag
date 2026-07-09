using EPiServer.Shell.ObjectEditing;
using System.Collections.Generic;

namespace Ericsson.Core.Models.Properties.HeadingPlacement
{
    /// <summary>
    /// Default theme selection factory (Link blue).
    /// </summary>
    /// <seealso cref="ISelectionFactory" />
    public class HeadingPlacementSelectionFactory : ISelectionFactory
    {
        public IEnumerable<ISelectItem> GetSelections(ExtendedMetadata metadata)
        {
            return new List<SelectItem>
            {
                new SelectItem {Value = "heading-left", Text = "Left"},
                new SelectItem {Value = "", Text = "Top"}
            };
        }
    }
}