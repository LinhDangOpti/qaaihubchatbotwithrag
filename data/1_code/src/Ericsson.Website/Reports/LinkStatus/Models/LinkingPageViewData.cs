using EPiServer.Core;
using System.Collections.Generic;

namespace Ericsson.Website.Reports.LinkStatus.Models
{
    public class LinkingPageViewData
    {
        public string PageName { get; set; }
        
        public string Language { get; set; }

        public string EditUrl { get; set; }

        public string ToolTip { get; set; }

        public ContentReference PageLink { get; set; }

        public string ClientId => "PageLink_" + this.PageLink.ToString();

        public IList<LinkViewData> BrokenLinks { get; set; }
    }
}
