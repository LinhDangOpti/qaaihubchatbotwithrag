using EPiServer.Shell.ObjectEditing;
using System.Collections.Generic;

namespace Ericsson.Core.Models.Properties.DisplayAutomated
{
    /// <summary>
    /// Default Display Automated selection factory.
    /// </summary>
    /// <seealso cref="ISelectionFactory" />
    public class DisplayAutomated : ISelectionFactory
    {
        public IEnumerable<ISelectItem> GetSelections(ExtendedMetadata metadata)
        {
            return new List<SelectItem>
            {
                new SelectItem {Value = Global.Columns.ThreeColumns, Text = "3x33%"},
                new SelectItem {Value = Global.Columns.TwoColumns, Text = "2x50%"}
            };
        }
    }
}