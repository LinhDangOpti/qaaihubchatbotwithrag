using Microsoft.AspNetCore.Html;
using System.IO;
using System.Text.Encodings.Web;

namespace EPiBootstrapArea
{
    /// <summary>Custom string writer class that is capable of writing IHtmlContent.</summary>
    public class HtmlAwareStringWriter: StringWriter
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
