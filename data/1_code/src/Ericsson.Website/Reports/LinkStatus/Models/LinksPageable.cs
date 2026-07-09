using EPiServer.Shell.Web.Mvc.Html;
using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;

namespace Ericsson.Website.Reports.LinkStatus.Models
{
    public class LinksPageable: Pageable<LinkingPageViewData>
    {
        public int RootPageId { get; set; }

        public List<SelectListItem> HttpStatusCodes { get; set; }

        public string HttpStatusCodeFilter { get; set; }

        public DateTime? BrokenSinceFilterFrom { get; set; }

        public DateTime? BrokenSinceFilterTo { get; set; }

        public DateTime? LastCheckedFilterFrom { get; set; }

        public DateTime? LastCheckedFilterTo { get; set; }
        
        public string SearchText { get; set; }
        
        public bool IsRecycleBin { get; set; }
    }
}