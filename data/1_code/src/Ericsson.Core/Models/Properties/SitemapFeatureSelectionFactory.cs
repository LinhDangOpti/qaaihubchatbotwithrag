using EPiServer.Shell.ObjectEditing;
using System.Collections.Generic;
using static Ericsson.Core.Global;

namespace Ericsson.Core.Models.Properties
{
    /// <summary>
    /// Selection factory to turn on / off sitemap feature
    /// </summary>
    /// <seealso cref="EPiServer.Shell.ObjectEditing.ISelectionFactory" />
    public class SitemapFeatureSelectionFactory : ISelectionFactory
    {
        public IEnumerable<ISelectItem> GetSelections(ExtendedMetadata metadata)
        {
            return new List<SelectItem>
                {
                    new SelectItem {Text = Sitemaps.Enable, Value = Sitemaps.Enable},
                    new SelectItem {Text = Sitemaps.Disable, Value = Sitemaps.Disable}
                };
        }
    }
}
