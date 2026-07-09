using EPiBootstrapArea;
using EPiServer.Core;
using EPiServer.DataAnnotations;
using Ericsson.Core.Business.Attributes;
using Ericsson.Core.Models.Pages;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using EPiServer.Shell.ObjectEditing;
using EPiServer.SpecializedProperties;
using Ericsson.Core.Models.Interfaces;
using Ericsson.Core.Models.Properties.DisplayAutomated;
using static Ericsson.Core.Global;

namespace Ericsson.Core.Models.Blocks
{
    [ContentType(DisplayName = "Automated Highlight Block", GUID = "c326d0f3-bed9-460f-97b1-e871fb7a1170",
                  Description = "Used for adding a feed with images that fetches based on choosen content type and category tag.",
                  Order = 10,
                  GroupName = TypeGroupNames.Listing)]
    [SiteImageUrl(StaticGraphicsFolderPath + "automated-highlight-block.png")]
    [DefaultDisplayOption(ContentAreaTags.FullWidth)]
    [DefaultDisplayOptionForTag(RenderingTags.FeaturedTemplate, ContentAreaTags.FullWidth)]
    public class AutomatedHighlightBlock : SiteBlockData, IAllowedInXhtmlString, IFullWidthBlock
    {

        [CultureSpecific]
        [Display(Name = "Content type tag", GroupName = TabGroupNames.Content, Order = 100)]
        [AllowedTypes(typeof(TagPage))]
        [ContentTypeContainerReference]
        [TagRestriction(IsContentTypeTagAllowed = true)]
        public virtual IList<ContentReference> ContentTypeTags { get; set; }

        [CultureSpecific]
        [Display(Name = "Category tag", GroupName = TabGroupNames.Content, Order = 200)]
        [AllowedTypes(typeof(TagPage))]
        [CategoryContainerReference]
        [TagRestriction(IsCategoryTagAllowed = true)]
        public virtual IList<ContentReference> CategoryTags { get; set; }

        [CultureSpecific]
        [Display(Name = "Market tag", GroupName = TabGroupNames.Content, Order = 300)]
        [AllowedTypes(typeof(MarketTagPage))]
        [MarketContainerReference]
        public virtual IList<ContentReference> MarketTags { get; set; }

        [CultureSpecific]
        [Display(Name = "Internal tag", GroupName = TabGroupNames.Content, Order = 400)]
        [AllowedTypes(typeof(TagPage))]
        [InternalTagContainerReference]
        [TagRestriction(IsInternalTagAllowed = true)]
        public virtual IList<ContentReference> InternalTags { get; set; }

        [CultureSpecific]
        [Display(Name = "Display option", GroupName = TabGroupNames.Content, Order = 90)]
        [SelectOne(SelectionFactoryType = typeof(DisplayAutomated))]
        [NotShowInTranslationView]
        public virtual string DisplayOption { get; set; }
        
        [CultureSpecific]
        [Display(Name = "Word ranking", GroupName = TabGroupNames.Content, Order = 9000)]
        [BackingType(typeof(PropertyStringList))]
        [UIHint("SeparatedString")]
        public virtual IEnumerable<string> WordCloudList { get; set; }
    }

}