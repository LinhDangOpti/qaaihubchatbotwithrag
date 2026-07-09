    using EPiServer.Core;
using EPiServer.DataAbstraction;
using EPiServer.DataAnnotations;
using Ericsson.Core.Business.Attributes;
using Ericsson.Core.Models.Blocks;
using Ericsson.Core.Models.Interfaces;
using Ericsson.Core.Models.Pages.Abstractions;
using System.ComponentModel.DataAnnotations;

namespace Ericsson.Core.Models.Pages
{
    [ContentType(DisplayName = "Storytelling page", GUID = "7CC1B821-56A0-4BAD-934F-56D25DE643F0",
        Description = "Special template for experimental storytelling design. Options for different page widths, text alignments, fade in and parallax.",
        Order = 50,
        GroupName = Global.TypeGroupNames.Specialized)]
    [SiteImageUrl(Global.StaticGraphicsFolderPath + "old-article-icon.png")]
    public class StorytellingPage : ListablePage, IHasSectionMenu, IShareLinksPage
    {
        [CultureSpecific]
        [Display(GroupName = Global.TabGroupNames.Content, Order = 350)]
        public virtual bool UseAnchorLink { get; set; }
        
        [Display(Order = 360, GroupName = Global.TabGroupNames.Content)]
        [GroupingHeader]
        public override string ListHeading{get;set;}

        [CultureSpecific]
        [AllowedTypes(AllowedTypes = new[] { typeof(OneColumnContainerBlock) })]
        [Display(Name = "Content area", Order = 370)]
        public virtual ContentArea ContentArea1 { get; set; }

        #region hidden

        [ScaffoldColumn(false)]
        public override string Preamble { get; set; }

        [ScaffoldColumn(false)]
        public override string Heading { get; set; }

        [ScaffoldColumn(false)]
        public override XhtmlString MainBody { get; set; }
        
        [ScaffoldColumn(false)]
        public override ContentReference ListImage { get; set; }
        
        [ScaffoldColumn(false)]
        public override string ListImageAltText { get; set; }


        #endregion
    }
}
