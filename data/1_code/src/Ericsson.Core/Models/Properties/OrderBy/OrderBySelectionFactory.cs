using System.Collections.Generic;
using EPiServer.Shell.ObjectEditing;

namespace Ericsson.Core.Models.Properties.OrderBy
{
    public class OrderBySelectionFactory : ISelectionFactory
    {
        public IEnumerable<ISelectItem> GetSelections(ExtendedMetadata metadata)
        {
            return new List<SelectItem>
            {
                new SelectItem {Value = "", Text = "None"},
                new SelectItem {Value = "asc", Text = "ASC"},
                new SelectItem {Value = "desc", Text = "DESC"},
            };
        }
    }
}