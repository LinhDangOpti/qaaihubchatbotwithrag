using Microsoft.AspNetCore.Html;
using System.IO;
using System.Text.Encodings.Web;

namespace EPiBootstrapArea
{
    public class HtmlContentAwareStringWriter: StringWriter
    {
        public override void Write(object obj)
        {
            if (obj is IHtmlContent htmlContent)
                htmlContent.WriteTo(this, HtmlEncoder.Default);
            else
                base.Write(obj);
        }
    }
}
