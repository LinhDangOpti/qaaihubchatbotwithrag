using System.ComponentModel.DataAnnotations;
using EPiServer.Core;
using EPiServer.DataAbstraction;
using EPiServer.DataAnnotations;
using Ericsson.Core.Business.Attributes;
using Ericsson.Core.Business.EditorDescriptors;
using Ericsson.Core.Models.Blocks;
using Ericsson.Core.Models.Interfaces;
using Ericsson.Core.Models.Pages.Abstractions;
using static Ericsson.Core.Global;

namespace Ericsson.Core.Models.Pages
{
    [ContentType(
        DisplayName = "Marketplace list page",
        GUID = "437947A2-5ED7-4FFB-9F2B-C5BF412A9A34",
        Description = "Lists partner products in a feed with filtering capabilities. Options for simple hero",
        Order = 33,
        GroupName = TypeGroupNames.Listing)]
    [SiteImageUrl(StaticGraphicsFolderPath + "document-icon.png")]
    public class MarketplaceGenericListPage : PublicContentPage, IHasHeroSection, IShareLinksPage
    {
        [CultureSpecific]
        [Display(GroupName = TabGroupNames.HeroSection, Order = 100)]
        [AllowedTypes(typeof(SimpleHeroBlock))]
        [UIHint(NoDisplayOptionContentAreaEditorDescriptor.UiHint)]
        public virtual ContentArea HeroSection { get; set; }

        [ScaffoldColumn(false)]
        public override XhtmlString MainBody { get; set; }

        [ScaffoldColumn(false)]
        public override PageReference ContentTypeTag { get; set; }

        [ScaffoldColumn(false)]
        public override bool ShowLeftMenu { get; set; }

        [ScaffoldColumn(false)]
        public override bool ShowSectionTopMenuChild { get; set; }

        [ScaffoldColumn(false)]
        public override bool ShowSectionTopMenu { get; set; }

        [ScaffoldColumn(false)]
        public override bool HideInThisSubMenu { get; set; }

        [ScaffoldColumn(false)]
        public override bool ShowSubPagesInTopMenu { get; set; }

        [ScaffoldColumn(false)]
        public override ContentReference CanonicalLink { get; set; }

        #region Hidden properties

        [ScaffoldColumn(false)]
        [NotShowInTranslationView]
        public override string Preamble { get; set; }

        #endregion

        public override void SetDefaultValues(ContentType contentType)
        {
            base.SetDefaultValues(contentType);
            AppendBrowserTitleSuffix = false;
        }
    }
}