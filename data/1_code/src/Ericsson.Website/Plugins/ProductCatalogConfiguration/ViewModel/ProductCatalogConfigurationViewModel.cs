using System;
using System.Collections.Generic;
using Ericsson.Core.Schedulers.ProductCatalog.Models.Dds;

namespace Ericsson.Website.Plugins.ProductCatalogConfiguration.ViewModel
{
    public class ProductCatalogConfigurationViewModel
    {
        public List<ProductCatalogConfig> Configs { get; set; }
        public Guid SelectedItemId { get; set; }
        public int SiteSettingPageId { get; set; }

    }
}