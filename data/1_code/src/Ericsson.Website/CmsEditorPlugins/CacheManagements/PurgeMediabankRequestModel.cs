using System;
using System.Collections.Generic;

namespace Ericsson.Website.CmsEditorPlugins.CacheManagements
{
    /// <summary>
    /// Model used to send a purged Qbank media request to Cloudflare
    /// </summary>
    public class PurgeMediabankRequestModel
    {
        [MediabankUrlCollectionValidation()]
        public ISet<Uri> AbsoluteUrls { get; set; } = new HashSet<Uri>();
    }
}