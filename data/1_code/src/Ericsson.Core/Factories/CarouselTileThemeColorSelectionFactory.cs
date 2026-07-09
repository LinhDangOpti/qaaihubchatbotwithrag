using EPiServer.Shell.ObjectEditing;
using System.Collections.Generic;

namespace Ericsson.Core.Factories
{
    /// <summary>
    /// Define options for theme dropdown control in Carousel block
    /// </summary>
    /// <seealso cref="ISelectionFactory" />
    public class CarouselTileThemeColorSelectionFactory : ISelectionFactory
    {
        public IEnumerable<ISelectItem> GetSelections(ExtendedMetadata metadata)
        {
            var defaultItem = new SelectItem {Value = Global.Theme.Blue, Text = "Blue"};
            metadata.InitialValue = defaultItem;

            return new List<SelectItem>
            {
                defaultItem,
                new SelectItem { Value = Global.Theme.Grey, Text = "Dark Gray" },
                new SelectItem { Value = Global.Theme.Purple, Text = "Purple" },
                new SelectItem { Value = Global.Theme.Yellow, Text = "Yellow" },
            };
        }
    }
}