using System.Collections.Generic;
using EPiServer.Shell.ObjectEditing;

namespace Ericsson.Core.Models.Properties.BackgroundColor
{
    public class BackgroundColorSelectionFactory : ISelectionFactory
    {
        public IEnumerable<ISelectItem> GetSelections(ExtendedMetadata metadata)
        {
            // Selection for dark light colors
            if (metadata.UIHint == BackgroundColorEditorDescriptor.UIHint.BackgroundColor_DarkLight)
            {
                return new List<SelectItem>
                {
                    new SelectItem {Value = "blue-bg", Text = "Blue"},
                    new SelectItem {Value = "dark-grey", Text = "Dark Gray"},
                };
            }

            // Default color set
            return new List<SelectItem>
            {
                new SelectItem {Value = "", Text = "No color"},
                new SelectItem {Value = "dark-grey", Text = "Dark Gray"}
            };
        }
    }
}