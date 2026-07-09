using System.Web;

namespace Ericsson.Core.Helpers
{
    /// <summary>
    /// Represents an img tag in html. The img tag which is rendered from this class will be lazy loaded.
    /// </summary>
    public class LazyResponsiveImgTag : ResponsiveImgTag
    {
        public override string ToHtmlString()
        {
            string idAttribute = string.IsNullOrEmpty(Id) ? string.Empty : $"id='{Id}'";
            string altAttribute = $"alt=\"{(string.IsNullOrEmpty(Alt) ? string.Empty : HttpUtility.HtmlAttributeEncode(Alt))}\"";
            string titleAttribute = string.IsNullOrEmpty(Title) ? string.Empty : $"title=\"{HttpUtility.HtmlAttributeEncode(Title)}\"";
            string itemPropAttribute = string.IsNullOrEmpty(ItemProp) ? string.Empty : $" itemprop=\"{ItemProp}\"";
            string dataSrcsetAttribute = string.IsNullOrEmpty(SrcSet) ? string.Empty : $"data-srcset=\"{SrcSet}\"";
            string sizesAttribute = string.IsNullOrEmpty(SrcSet) ? string.Empty : $"sizes=\"{Sizes}\"";
            string gifImageAttribute = $"data-gif-image=\"{IsAnimated}\"";
            string ariaDescribedbyAttribute = string.IsNullOrEmpty(AriaDescribedBy) ? string.Empty : $"aria-describedby=\"{AriaDescribedBy}\"";

            return $"<img {idAttribute} " +
                   $"class='lazyload {CssClass} {GetImageClasses()}' " +
                   $"data-src='{Src}' " +
                   $"{dataSrcsetAttribute} " +
                   $"{sizesAttribute} " +
                   $"{altAttribute} " +
                   $"{titleAttribute} " +
                   $"{itemPropAttribute} " +
                   $"{GetImageTypeAttribute()} " +
                   $"{CreateAiGeneratedAttribute()} " +
                   $"{gifImageAttribute} " +
                   $"src=\"{string.Format(Global.ResponsiveImage.SvgPlaceHolder, NaturalWidth, NaturalHeight)}\" " +
                   $"width='{NaturalWidth}' " +
                   $"height='{NaturalHeight}' " +
                   $"{ariaDescribedbyAttribute} />";
        }
    }
}