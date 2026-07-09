using EPiServer.Data.Dynamic;
using Ericsson.Core.Models.Dds;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ericsson.Core.Schedulers.ProductCatalog.Models.Dds
{
    /// <inheritdoc />
    /// <summary>
    /// Product Catalog config model to store Site Settings page
    /// </summary>
    /// <seealso cref="T:Ericsson.Core.Models.Dds.BaseDynamicDataModel" />
    [EPiServerDataStore(AutomaticallyRemapStore = true)]
    public class ProductCatalogConfig : BaseDynamicDataModel
    {
        public int SiteSettingPageId { get; set; }
    }
}
