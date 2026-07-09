using EPiServer;
using EPiServer.ServiceLocation;
using EPiServer.Shell.ObjectEditing;
using Ericsson.Core.Services.Interfaces.Search;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Ericsson.Core.Factories
{
    /// <summary>
    /// Provide collection of search provider (GST or Epi Find) which is used in search page
    /// </summary>
    public class SearchProviderFactory : ISelectionFactory
    {
        public IEnumerable<ISelectItem> GetSelections(ExtendedMetadata metadata)
        {
            var providers = new List<Type>();

            providers.AddRange(ServiceLocator.Current.GetAllInstances<IGstSearchProvider>().Select(t => t.GetOriginalType()));
            providers.AddRange(ServiceLocator.Current.GetAllInstances<IWebsiteSearchProvider>()
                .Select(t => t.GetOriginalType()));
            return providers.Where(p => !p.IsAbstract).Select(
                t => new SelectItem
                {
                    Text = t.Name,
                    Value = t.FullName
                });
        }
    }
}