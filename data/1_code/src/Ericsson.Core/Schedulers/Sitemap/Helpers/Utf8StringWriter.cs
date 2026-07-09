using System.IO;
using System.Text;

namespace Ericsson.Core.Schedulers.SiteMap.Helpers
{
    /// <summary>
    /// This class overwritten StringWriter to force it to use UTF8 encoding (sitemap.xml uses UTF8).
    /// </summary>
    /// <seealso cref="System.IO.StringWriter" />
    public class Utf8StringWriter : StringWriter
    {
        public override Encoding Encoding { get { return Encoding.UTF8; } }
    }
}