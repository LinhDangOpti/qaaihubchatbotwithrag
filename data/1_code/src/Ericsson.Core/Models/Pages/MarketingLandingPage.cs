using EPiServer.Core;
using EPiServer.DataAbstraction;
using EPiServer.DataAnnotations;
using Ericsson.Core.Models.Blocks;
using Ericsson.Core.Models.Interfaces;
using Ericsson.Core.Models.Pages.Abstractions;
using System.ComponentModel.DataAnnotations;
using EPiServer.Forms.Implementation.Elements;
using Ericsson.Core.Business.Attributes;
using Ericsson.Core.Business.EditorDescriptors;
using static Ericsson.Core.Global;
using Newtonsoft.Json;

namespace Ericsson.Core.Models.Pages
{
    [ContentType(DisplayName = "Marketing landing", GUID = "CE239957-1ABF-47C2-82F1-9413AAE99E71",
        Description = "Used as the page that appears in response to clicking on an online advertisement or search engine optimized search result. Are used for lead generation.",
        Order = 25,
        GroupName = TypeGroupNames.Content)]
    [SiteImageUrl(StaticGraphicsFolderPath + "marketing-landing.jpg")]
    public class MarketingLandingPage : PublicContentPage, IHasHeroSection, ICustomBreadcrumbRendering
    {
        #region Content Tab

        [CultureSpecific]
        [Display(Name = "Hero", GroupName = TabGroupNames.HeroSection, Order = 90)]
        [AllowedTypes(typeof(SimpleHeroBlock))]
        public virtual ContentArea HeroSection { get; set; }

        // override this prop inherited from PublicContentPage to use custom attribute
        // to verify which blocks are not allowed in tinyMce
        [CultureSpecific]
        [Display(Name = "Main body", Order = 120, GroupName = TabGroupNames.Content)]
        [XhtmlStringNotAllowedBlockTypesForListPageTypes]
        public override XhtmlString MainBody { get; set; }
        
        [Display(Name = "Content area heading - right column", GroupName = TabGroupNames.Content, Order = 130, Description = "Subheading for the block(s) in the area.")]
        [CultureSpecific]
        public virtual string ContentAreaHeadingRightColumn { get; set; }

        [Display(Name = "Content area - right column", GroupName = TabGroupNames.Content, Order = 140, Description = "Area for blocks. Allows unlimited number of blocks, but only certain block types.")]
        [CultureSpecific]
        [AllowedTypes(typeof(FormContainerBlock), typeof(TextWithKalturaVideoBlock), typeof(JavascriptBlock), typeof(MarketoBlock))]
        [UIHint(NoDisplayOptionContentAreaEditorDescriptor.UiHint)]
        public virtual ContentArea ContentAreaRight { get; set; }
        
        [Display(Name = "Content area heading - bottom", GroupName = TabGroupNames.Content, Order = 150)]
        [CultureSpecific]
        public virtual string ContentAreaHeadingBottom { get; set; }

        [Display(Name = " Content area - bottom	",
            GroupName = TabGroupNames.Content, Order = 160)]
        [CultureSpecific]
        public virtual ContentArea ContentAreaBottom { get; set; }

        #endregion

        #region hidden Properties

        [ScaffoldColumn(false)]
        [NotShowInTranslationView]
        public override string Preamble { get; set; }

        [ScaffoldColumn(false)]
        public override ContentReference CanonicalLink { get; set; }

        [CultureSpecific]
        [JsonIgnore]
        [Searchable(false)]
        [Editable(false)]
        [ScaffoldColumn(false)]
        [Display(Description = "The old reference to BackgroundImage.", GroupName = TabGroupNames.ImportData)]
        public virtual ContentReference OldBackgroundImage { get; set; }

        #endregion

        public override void SetDefaultValues(ContentType contentType)
        {
            base.SetDefaultValues(contentType);
            SearchEngineVisibility = RobotConfiguration.NoindexNofollow;
            VisibleInMenu = false;
        }
    }
}