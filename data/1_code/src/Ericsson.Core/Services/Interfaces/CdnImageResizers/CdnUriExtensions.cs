using System;
using System.Collections.Generic;
using System.Linq;

namespace Ericsson.Core.Services.Interfaces.CdnImageResizers
{
    public static class CdnUriExtensions
    {
        public static CfUri ToCfUri(this Uri uri)
        {
            return new CfUri(uri.AbsoluteUri);
        }

        public static HashSet<CfUri> ToCfUriHashSet(this IEnumerable<Uri> uris)
        {
            return uris.Select(x => x.ToCfUri()).ToHashSet();
        }
    }
}
