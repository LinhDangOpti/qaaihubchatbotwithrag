using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ericsson.Core.Models.Pages.ProductPageComponents
{
    public class Tabs
    {
        public IList<CustomTab> CustomTabs { get; set; }
        public IList<Link> Links { get; set; }
    }
}
