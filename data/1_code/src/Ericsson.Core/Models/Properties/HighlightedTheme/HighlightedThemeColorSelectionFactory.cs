using EPiServer.Shell.ObjectEditing;
using System.Collections.Generic;

namespace Ericsson.Core.Models.Properties.HighlightedTheme
{
    /// <summary>
    /// Default theme selection factory (Link blue).
    /// </summary>
    /// <seealso cref="ISelectionFactory" />
    public class HighlightedThemeColorSelectionFactory : ISelectionFactory
    {
        public IEnumerable<ISelectItem> GetSelections(ExtendedMetadata metadata)
        {
            return new List<SelectItem>
            {
                new SelectItem {Value = Global.Theme.Blue, Text = " Blue"},
                new SelectItem {Value = Global.Theme.Grey, Text = "Dark Gray"},
                new SelectItem {Value = Global.Theme.Purple, Text = "Purple"},
                new SelectItem {Value = Global.Theme.White, Text = "White"},
                new SelectItem {Value = Global.Theme.Yellow, Text = "Yellow"},
            };
        }
    }
}