using EPiServer.Core;
using EPiServer.Core.Html;
using EPiServer.DataAnnotations;
using EPiServer.SpecializedProperties;
using Newtonsoft.Json;
using System.ComponentModel.DataAnnotations;

namespace Ericsson.Core.Models.Pages.Abstractions
{
    /// <summary>
    /// Base class for press release page & news item page
    /// </summary>
    /// <seealso cref="Ericsson.Core.Models.Pages.Abstractions.ListablePage" />
    /// <seealso cref="Ericsson.Core.Models.Interfaces.IHasMainImage" />
    public abstract class NewsItemBasePage : ListablePage
    {
        [CultureSpecific]
        [Display(Name = "Preamble", Description = "Short introduction of the content, will display in listings.", Order = 200, GroupName = Global.TabGroupNames.Content)]
        public virtual XhtmlString PreambleHtml { get; set; }
        
        [CultureSpecific]
        [JsonIgnore]
        [Display(Name = "Related links headline", Order = 380, GroupName = Global.TabGroupNames.Content)]
        public virtual string RelatedLinksHeadline { get; set; }

        [CultureSpecific]
        [JsonIgnore]
        [Display(Name = "Related links", Order = 390, GroupName = Global.TabGroupNames.Content, Description = "Add links manually.")]
        public virtual LinkItemCollection RelatedLinks { get; set; }

        #region hidden properties

        // TODO: this must return content from above PreambleHTML - remove all the outer <p></p>???
        [ScaffoldColumn(false)]
        public override string Preamble
        {
            get
            {
                if (PreambleHtml != null)
                    return TextIndexer.StripHtml(PreambleHtml.ToHtmlString(), 0);
                return string.Empty;
            }
        }

        #endregion
    }
}
