using EPiServer.Shell.ObjectEditing;
using System.Collections.Generic;
using static Ericsson.Core.Global;

namespace Ericsson.Core.Factories
{
	/// <summary>
	/// Show sitemap in site
	/// </summary>
    public class SitemapVisibilitySelectionFactory : ISelectionFactory
	{
		public IEnumerable<ISelectItem> GetSelections(ExtendedMetadata metadata)
		{
            var defaultItem = new SelectItem { Text = $"{ShowOnSitemap.Show} (default)", Value = ShowOnSitemap.Show };
            if (metadata != null)
                metadata.InitialValue = defaultItem;

            return new List<SelectItem>
			{
                defaultItem,
				new SelectItem {Text = ShowOnSitemap.Hide, Value = ShowOnSitemap.Hide}
			};
		}
	}
}