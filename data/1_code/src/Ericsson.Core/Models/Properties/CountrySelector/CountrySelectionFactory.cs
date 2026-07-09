using System;
using System.Collections.Generic;
using System.Linq;
using EPiServer.ServiceLocation;
using EPiServer.Shell.ObjectEditing;
using Ericsson.Core.Helpers;

namespace Ericsson.Core.Models.Properties.CountrySelector
{
    public class CountrySelectionFactory : ISelectionFactory
    {
        public IEnumerable<ISelectItem> GetSelections(ExtendedMetadata metadata)
        {
            return DataHelpers.GetCountrySelectItems();
        }
    }

    [ServiceConfiguration(typeof(ISelectionQuery))]
    public class CountrySelectionQuery : ISelectionQuery
    {
        IList<SelectItem> _countries;

        public CountrySelectionQuery()
        {
            _countries = DataHelpers.GetCountrySelectItems();
        }

        public ISelectItem GetItemByValue(string value)
        {
            return _countries.FirstOrDefault(i => i.Value.Equals(value));
        }

        public IEnumerable<ISelectItem> GetItems(string query)
        {
            return _countries.Where(i => i.Text.StartsWith(query, StringComparison.OrdinalIgnoreCase));
        }
    }
}