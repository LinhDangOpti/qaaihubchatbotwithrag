using EPiServer.Personalization.VisitorGroups;
using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;

namespace Ericsson.Core.Factories
{
    /// <summary>
    /// Selection factory for Market dropdown list (used for visitor group criteria only)
    /// </summary>
    /// <seealso cref="EPiServer.Shell.ObjectEditing.ISelectionFactory" />
    public class AccountSelectionFactory : ISelectionFactory
    {
        // TODO : Check if this class is required.
        public IEnumerable<SelectListItem> GetSelectListItems(Type propertyType)
        {
            return null;
        }
    }
}