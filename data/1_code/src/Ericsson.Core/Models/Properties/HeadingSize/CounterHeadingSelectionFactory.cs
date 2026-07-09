using System.Collections.Generic;
using EPiServer.Shell.ObjectEditing;
using static Ericsson.Core.Global;

namespace Ericsson.Core.Models.Properties.HeadingSize
{
    public class CounterHeadingSelectionFactory : ISelectionFactory
    {
        public IEnumerable<ISelectItem> GetSelections(ExtendedMetadata metadata)
        {
            // Default to H3 & H4
            return new List<SelectItem>
            {
                new() {Value = FontSizeByClass.Font40Px.Item2, Text = FontSizeByClass.Font40Px.Item1},
                new() {Value = FontSizeByClass.Font52Px.Item2, Text = FontSizeByClass.Font52Px.Item1},
                new() {Value = FontSizeByClass.Font88Px.Item2, Text = FontSizeByClass.Font88Px.Item1},
            };
        }
    }
   
}