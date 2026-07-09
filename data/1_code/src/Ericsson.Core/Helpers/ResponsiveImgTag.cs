using System.Linq;
using System.Web;
using Ericsson.Configuration.ResponsiveImages;
using Ericsson.Core.Models.ViewModels;

namespace Ericsson.Core.Helpers
{
    /// <summary>
    /// Represents an img tag in html. Use this class to normalize the way we build a responsive image's raw html.
    /// </summary>
    public class ResponsiveImgTag
    {
        public string Id { get; set; }
        public int NaturalWidth { get; set; }
        public int NaturalHeight { get; set; }
        public string Alt { get; set; }
        public string Sizes { get; set; }
        public string SrcSet { get; set; }
        public string Title { get; set; }
        public string ItemProp { get; set; }
        public string CssClass { get; set; }
        public string Src { get; set; }
        public bool IsAnimated { get; set; }
        
        public bool IsAiGenerated { get; set; }
        
        public string AriaDescribedBy { get; set; }
        
        public ImageTypeElement ImageTypeElement { get; set; }

        public string CreateAiGeneratedAttribute()
        {
            var aiGeneratedAttribute = IsAiGenerated ? $"data-ai-generated=\"true\"" : string.Empty;

            return aiGeneratedAttribute;
        }

        public string GetDataset(string name, string value = null)
        {
            return $" data-{name}='{value}' ";
        }

        public string GetImageTypeAttribute()
        {
            return GetDataset("image-type-name", ImageTypeElement?.Name);
        }
        
        public string GetImageClasses()
        {
            return ImageTypeElement?.Name == Global.ResponsiveImageTypes.BigHero ? "large" : string.Empty;
        }

        public string GetAiMarkerTag()
        {
            if (IsAiGenerated)
            {
                return $"<span {CreateAiGeneratedAttribute()}></span>";
            }
            
            return string.Empty;
        }

        public string WrapAiTag(string imageTag)
        {
            if (IsAiGenerated)
            {
                return $"<div data-ai-generated='true'>{imageTag}</div>";
            }

            return imageTag;
        }
        
        public virtual string ToHtmlString()
        {
            string idAttribute = string.IsNullOrEmpty(Id) ? string.Empty : $"id='{Id}'";
            string altAttribute = $"alt=\"{(string.IsNullOrEmpty(Alt) ? string.Empty : HttpUtility.HtmlAttributeEncode(Alt))}\"";
            string titleAttribute = string.IsNullOrEmpty(Title) ? string.Empty : $"title=\"{HttpUtility.HtmlAttributeEncode(Title)}\"";
            string itemPropAttribute = string.IsNullOrEmpty(ItemProp) ? string.Empty : $" itemprop=\"{ItemProp}\"";
            string srcsetAttribute = string.IsNullOrEmpty(SrcSet) ? string.Empty : $"srcset=\"{SrcSet}\"";
            string sizesAttribute = string.IsNullOrEmpty(SrcSet) ? string.Empty : $"sizes=\"{Sizes}\"";
            string gifImageAttribute = $"data-gif-image=\"{IsAnimated}\"";
            string ariaDescribedbyAttribute = string.IsNullOrEmpty(AriaDescribedBy) ? string.Empty : $"aria-describedby=\"{AriaDescribedBy}\"";

            return $"<img {idAttribute} " +
                   $"class='{CssClass} {GetImageClasses()}' " +
                   $"{srcsetAttribute} " +
                   $"{sizesAttribute} " +
                   $"{altAttribute} " +
                   $"{titleAttribute} " +
                   $"{itemPropAttribute} " +
                   $"{gifImageAttribute} " +
                   $"{GetImageTypeAttribute()}" +
                   $"{CreateAiGeneratedAttribute()}" +
                   $"src='{Src}' " +
                   $"width='{NaturalWidth}' " +
                   $"height='{NaturalHeight}' " +
                   $"{ariaDescribedbyAttribute} />";
        }
    }
}