using System;

namespace Ericsson.Website.Reports.LinkStatus.Models
{
    public class LinkViewData
    {
        public int ContentId { get; set; }
        public DateTime? BrokenSince { get; set; }

        public DateTime? LastChecked { get; set; }

        public string ReferredUrl { get; set; }
        
        public string OriginSoftLink { get; set; }
        
        public string EditLink { get; set; }

        public string StatusText { get; set; }
        public string OwnerLanguage { get; set; }
        public string ErrorType { get; set; }
        
        public long BrokenLinkId { get; set; }
        
        public long PropertyId { get; set; }
        
        public string PropertyName { get; set; }
    }
}