using EPiServer.Personalization.VisitorGroups;
using EPiServer.ServiceLocation;
using Ericsson.Core.Services.Interfaces.Globalization;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;

namespace Ericsson.Core.Factories
{
    /// <summary>
    /// Selection factory for Market dropdown list (used for visitor group criteria only)
    /// </summary>
    /// <seealso cref="EPiServer.Shell.ObjectEditing.ISelectionFactory" />
    public class MarketSelectionFactory : ISelectionFactory
	{
        private readonly IGlobalizationService _globalizationService =
            ServiceLocator.Current.GetService<IGlobalizationService>();

        public IEnumerable<SelectListItem> GetSelectListItems(Type propertyType)
        {
            return _globalizationService.GetAllMarkets();
        }
    }
}