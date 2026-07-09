using System.Collections.Generic;
using System.Linq;
using System.Xml.Linq;
using Ericsson.Core.Business;

namespace Ericsson.Core.Schedulers.SiteMap.Helpers;

public class SitemapGeneratorInfo
{
    public IList<XDocument> Documents { get; set; }
            
    public SitemapType SitemapType { get; set; }

    public bool HasError => ErrorMessages?.Any(_=>!string.IsNullOrWhiteSpace(_)) == true;

    public List<string> ErrorMessages { get; set; } = new();

   public void AddNonEmptyError(string error)
    {
        if (string.IsNullOrWhiteSpace(error))
        {
            return;
        }
        ErrorMessages.Add(error);
    }

}