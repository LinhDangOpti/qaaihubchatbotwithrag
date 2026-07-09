using System.Collections.Generic;
using EPiServer.Shell.ObjectEditing;

namespace Ericsson.Core.Models.Properties.MediaPlacement
{
    public class MediaPlacementSelectionFactory : ISelectionFactory
    {
        public IEnumerable<ISelectItem> GetSelections(ExtendedMetadata metadata)
        {
            var items = new List<SelectItem>
            {
                new SelectItem {Value = "top", Text = "Top"},
                new SelectItem {Value = "left", Text = "Left"},
                new SelectItem {Value = "right", Text = "Right"}
            };

            return items;
        }
    }
}