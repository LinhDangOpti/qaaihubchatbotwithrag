using System;
using System.Collections.Generic;
using EPiServer.Shell.ObjectEditing;

namespace Ericsson.Core.Models.Properties.CounterTheme
{
    public class CounterThemeSelectionFactory : ISelectionFactory
    {
        public IEnumerable<ISelectItem> GetSelections(ExtendedMetadata metadata)
        {
            return new List<SelectItem>
            {
                new SelectItem {Value = "bg-black", Text = "Dark Gray"},
                new SelectItem {Value = "bg-white", Text = "White"}
            };
        }
    }
}