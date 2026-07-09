using System.Collections.Generic;
using EPiServer.Shell.ObjectEditing;

namespace Ericsson.Core.Models.Properties.ChartHeightSelector
{
    public class ChartHeightSelectionFactory : ISelectionFactory
    {
        public IEnumerable<ISelectItem> GetSelections(ExtendedMetadata metadata)
        {
            return new List<SelectItem>
            {
                new SelectItem {Value = "", Text = "Small height"},
                new SelectItem {Value = "size-medium", Text = "Medium height"},
                new SelectItem {Value = "size-large", Text = "Large height"}
            };
        }
    }
}