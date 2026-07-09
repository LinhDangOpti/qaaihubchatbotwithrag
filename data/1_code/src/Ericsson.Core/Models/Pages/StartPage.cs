using EPiServer.Core;
using EPiServer.DataAnnotations;
using Ericsson.Core.Business.Attributes;
using Ericsson.Core.Models.Blocks;
using Ericsson.Core.Models.Interfaces;
using Ericsson.Core.Models.Pages.Abstractions;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using EPiServer.DataAbstraction;
using EPiServer.Shell.ObjectEditing;
using Ericsson.Core.Business.EditorDescriptors;
using Ericsson.Core.Models.Properties.ContentAreaTheme;
using Ericsson.Core.Models.Properties.ContentAreaWidth;
using Newtonsoft.Json;
using QbankHint = Qbank.Connector.Core.Web.UIHint;
using static Ericsson.Core.Global;

namespace Ericsson.Core.Models.Pages
{
    [SiteContentType(DisplayName = "Start", GUID = "e4244b7a-e5bd-418d-a285-9ca1ad7b07d0", Description = "Home page of the site", GroupName = TypeGroupNames.Specialized,
        Order = 35, AvailableInEditMode = false)]
    [SiteImageUrl(StaticGraphicsFolderPath + "start-page.jpg")]
    public class StartPage : PublicContentPage, IHasHeroSection, IHasFullWidthContentArea, IShareLinksPage
    {
        #region Hero Section

        [CultureSpecific]
        [Display(Name = "Hero", Description = "The page hero section.", GroupName = TabGroupNames.HeroSection, Order = 100)]
        [AllowedTypes(typeof(BigHeroBlock), typeof(CarouselHeroBlock), typeof(SmallHeroBlock), typeof(HubHeroBlock),
            typeof(HubHeroSmallBlock))]
        [UIHint(NoDisplayOptionContentAreaEditorDescriptor.UiHint)]
        public virtual ContentArea HeroSection { get; set; }

        #endregion

        #region Content Areas

        #region Content Area 1

        [Display(Name = "Content area heading 1", GroupName = TabGroupNames.Content, Order = 3000)]
        [CultureSpecific]
        public virtual string ContentArea1Heading { get; set; }
        
        [Searchable(false)]
        [CultureSpecific]
        [Display(GroupName = TabGroupNames.Content, Order = 3001)]
        [SelectOne(SelectionFactoryType = typeof(StartPageContentAreaThemeSelectionFactory))]
        [NotShowInTranslationView]
        public virtual string ContentArea1BackgroundColor { get; set; }

        [Searchable(false)]
        [CultureSpecific]
        [Display(GroupName = TabGroupNames.Content, Order = 3005)]
        [SelectOne(SelectionFactoryType = typeof(StartPageContentAreaWidthSelectionFactory))]
        [NotShowInTranslationView]
        public virtual string ContentArea1Width { get; set; }
        
        [Display(GroupName = TabGroupNames.Content, Order = 3010)]        
        [CultureSpecific]
        public virtual ContentArea ContentArea1 { get; set; }

        #endregion

        #region Content Area 2

        [Display(GroupName = TabGroupNames.Content, Order = 3100)]        
        [CultureSpecific]
        public virtual string ContentArea2Heading { get; set; }
        
        [Searchable(false)]
        [CultureSpecific]
        [Display(GroupName = TabGroupNames.Content, Order = 3101)]
        [SelectOne(SelectionFactoryType = typeof(StartPageContentAreaThemeSelectionFactory))]
        [NotShowInTranslationView]
        public virtual string ContentArea2BackgroundColor { get; set; }

        [Searchable(false)]
        [CultureSpecific]
        [Display(GroupName = TabGroupNames.Content, Order = 3105)]
        [SelectOne(SelectionFactoryType = typeof(StartPageContentAreaWidthSelectionFactory))]
        [NotShowInTranslationView]
        public virtual string ContentArea2Width { get; set; }
        
        [Display(GroupName = TabGroupNames.Content, Order = 3110)]
        [CultureSpecific]
        public virtual ContentArea ContentArea2 { get; set; }

        #endregion

        #region Content Area 3

        [Display(GroupName = TabGroupNames.Content, Order = 3200)]
        [CultureSpecific]
        public virtual string ContentArea3Heading { get; set; }
        
        [Searchable(false)]
        [CultureSpecific]
        [Display(GroupName = TabGroupNames.Content, Order = 3201)]
        [SelectOne(SelectionFactoryType = typeof(StartPageContentAreaThemeSelectionFactory))]
        [NotShowInTranslationView]
        public virtual string ContentArea3BackgroundColor { get; set; }

        [Searchable(false)]
        [CultureSpecific]
        [Display(GroupName = TabGroupNames.Content, Order = 3205)]
        [SelectOne(SelectionFactoryType = typeof(StartPageContentAreaWidthSelectionFactory))]
        [NotShowInTranslationView]
        public virtual string ContentArea3Width { get; set; }
        
        [Display(GroupName = TabGroupNames.Content, Order = 3210)]
        [CultureSpecific]
        public virtual ContentArea ContentArea3 { get; set; }

        #endregion

        #region Content Area 4

        [Display(GroupName = TabGroupNames.Content, Order = 3300)]
        [CultureSpecific]
        public virtual string ContentArea4Heading { get; set; }
        
        [Searchable(false)]
        [CultureSpecific]
        [Display(GroupName = TabGroupNames.Content, Order = 3301)]
        [SelectOne(SelectionFactoryType = typeof(StartPageContentAreaThemeSelectionFactory))]
        [NotShowInTranslationView]
        public virtual string ContentArea4BackgroundColor { get; set; }

        [Searchable(false)]
        [CultureSpecific]
        [Display(GroupName = TabGroupNames.Content, Order = 3305)]
        [SelectOne(SelectionFactoryType = typeof(StartPageContentAreaWidthSelectionFactory))]
        [NotShowInTranslationView]
        public virtual string ContentArea4Width { get; set; }
        
        [Display(GroupName = TabGroupNames.Content, Order = 3310)]
        [CultureSpecific]
        public virtual ContentArea ContentArea4 { get; set; }

        #endregion

        #region Content Area 5

        [Display(GroupName = TabGroupNames.Content, Order = 3400)]
        [CultureSpecific]
        public virtual string ContentAreaHeading5 { get; set; }
        
        [Searchable(false)]
        [CultureSpecific]
        [Display(GroupName = TabGroupNames.Content, Order = 3401)]
        [SelectOne(SelectionFactoryType = typeof(StartPageContentAreaThemeSelectionFactory))]
        [NotShowInTranslationView]
        public virtual string ContentArea5BackgroundColor { get; set; }

        [Searchable(false)]
        [CultureSpecific]
        [Display(GroupName = TabGroupNames.Content, Order = 3405)]
        [SelectOne(SelectionFactoryType = typeof(StartPageContentAreaWidthSelectionFactory))]
        [NotShowInTranslationView]
        public virtual string ContentArea5Width { get; set; }
        
        [Display(GroupName = TabGroupNames.Content, Order = 3410)]
        [CultureSpecific]
        public virtual ContentArea ContentArea5 { get; set; }

        #endregion

        #region Content Area 6

        [Display(GroupName = TabGroupNames.Content, Order = 3500)]
        [CultureSpecific]
        public virtual string ContentAreaHeading6 { get; set; }
        
        [Searchable(false)]
        [CultureSpecific]
        [Display(GroupName = TabGroupNames.Content, Order = 3501)]
        [SelectOne(SelectionFactoryType = typeof(StartPageContentAreaThemeSelectionFactory))]
        [NotShowInTranslationView]
        public virtual string ContentArea6BackgroundColor { get; set; }

        [Searchable(false)]
        [CultureSpecific]
        [Display(GroupName = TabGroupNames.Content, Order = 3505)]
        [SelectOne(SelectionFactoryType = typeof(StartPageContentAreaWidthSelectionFactory))]
        [NotShowInTranslationView]
        public virtual string ContentArea6Width { get; set; }
        
        [Display(GroupName = TabGroupNames.Content, Order = 3510)]
        [CultureSpecific]
        public virtual ContentArea ContentArea6 { get; set; }

        #endregion

        #region Content Area 7

        [Display(GroupName = TabGroupNames.Content, Order = 3600)]
        [CultureSpecific]
        public virtual string ContentAreaHeading7 { get; set; }
        
        [Searchable(false)]
        [CultureSpecific]
        [Display(GroupName = TabGroupNames.Content, Order = 3601)]
        [SelectOne(SelectionFactoryType = typeof(StartPageContentAreaThemeSelectionFactory))]
        [NotShowInTranslationView]
        public virtual string ContentArea7BackgroundColor { get; set; }

        [Searchable(false)]
        [CultureSpecific]
        [Display(GroupName = TabGroupNames.Content, Order = 3605)]
        [SelectOne(SelectionFactoryType = typeof(StartPageContentAreaWidthSelectionFactory))]
        [NotShowInTranslationView]
        public virtual string ContentArea7Width { get; set; }
        
        [Display(GroupName = TabGroupNames.Content, Order = 3610)]
        [CultureSpecific]
        public virtual ContentArea ContentArea7 { get; set; }

        #endregion

        #region Content Area 8

        [Display(GroupName = TabGroupNames.Content, Order = 3700)]
        [CultureSpecific]
        public virtual string ContentAreaHeading8 { get; set; }
        
        [Searchable(false)]
        [CultureSpecific]
        [Display(GroupName = TabGroupNames.Content, Order = 3701)]
        [SelectOne(SelectionFactoryType = typeof(StartPageContentAreaThemeSelectionFactory))]
        [NotShowInTranslationView]
        public virtual string ContentArea8BackgroundColor { get; set; }

        [Searchable(false)]
        [CultureSpecific]
        [Display(GroupName = TabGroupNames.Content, Order = 3705)]
        [SelectOne(SelectionFactoryType = typeof(StartPageContentAreaWidthSelectionFactory))]
        [NotShowInTranslationView]
        public virtual string ContentArea8Width { get; set; }
        
        [Display(GroupName = TabGroupNames.Content, Order = 3710)]
        [CultureSpecific]
        public virtual ContentArea ContentArea8 { get; set; }

        #endregion

        #region Content Area 9

        [Display(GroupName = TabGroupNames.Content, Order = 3800)]
        [CultureSpecific]
        public virtual string ContentAreaHeading9 { get; set; }
        
        [Searchable(false)]
        [CultureSpecific]
        [Display(GroupName = TabGroupNames.Content, Order = 3801)]
        [SelectOne(SelectionFactoryType = typeof(StartPageContentAreaThemeSelectionFactory))]
        [NotShowInTranslationView]
        public virtual string ContentArea9BackgroundColor { get; set; }

        [Searchable(false)]
        [CultureSpecific]
        [Display(GroupName = TabGroupNames.Content, Order = 3805)]
        [SelectOne(SelectionFactoryType = typeof(StartPageContentAreaWidthSelectionFactory))]
        [NotShowInTranslationView]
        public virtual string ContentArea9Width { get; set; }
        
        [Display(Name = "Content area 9", GroupName = TabGroupNames.Content, Order = 3810)]
        [CultureSpecific]
        public virtual ContentArea ContentArea9 { get; set; }

        #endregion

        #region Content Area 10

        [Display(GroupName = TabGroupNames.Content, Order = 3900)]
        [CultureSpecific]
        public virtual string ContentAreaHeading10 { get; set; }
        
        [Searchable(false)]
        [CultureSpecific]
        [Display(GroupName = TabGroupNames.Content, Order = 3901)]
        [SelectOne(SelectionFactoryType = typeof(StartPageContentAreaThemeSelectionFactory))]
        [NotShowInTranslationView]
        public virtual string ContentArea10BackgroundColor { get; set; }

        [Searchable(false)]
        [CultureSpecific]
        [Display(GroupName = TabGroupNames.Content, Order = 3905)]
        [SelectOne(SelectionFactoryType = typeof(StartPageContentAreaWidthSelectionFactory))]
        [NotShowInTranslationView]
        public virtual string ContentArea10Width { get; set; }
        
        [GroupingFooter]
        [Display(GroupName = TabGroupNames.Content, Order = 3910)]
        [CultureSpecific]
        public virtual ContentArea ContentArea10 { get; set; }

        #endregion

        #endregion

        #region Settings Tab

        [Display(GroupName = TabGroupNames.Settings, Order = 3000)]
        [ScaffoldColumn(true)]
        public override bool HideBreadcrumbs { get; set; }

        [Display(GroupName = SystemTabNames.Settings, Order = 3700)]
        public virtual bool ShowTopBanner { get; set; }
        
        [JsonIgnore]
        [UIHint(QbankHint.QBankMedia)]
        [CultureSpecific]
        [Display(GroupName = TabGroupNames.Settings, Order = 3800)]
        public virtual ContentReference TopBanner { get; set; }

        #endregion

        #region Hidden Properties

        [ScaffoldColumn(false)]
        [NotShowInTranslationView]
        public override string Heading { get; set; }

        [ScaffoldColumn(false)]
        [NotShowInTranslationView]
        public override string Preamble { get; set; }

        [ScaffoldColumn(false)]
        [NotShowInTranslationView]
        public override XhtmlString MainBody { get; set; }

        [ScaffoldColumn(false)]
        public override PageReference ContentTypeTag { get; set; }

        [ScaffoldColumn(false)]
        public override IList<ContentReference> MarketVisible { get; set; }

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

        #endregion
        
        public override void SetDefaultValues(ContentType contentType)
        {
            ContentArea1BackgroundColor = Theme.BgWhite;
            ContentArea2BackgroundColor = Theme.BgWhite;
            ContentArea3BackgroundColor = Theme.BgWhite;
            ContentArea4BackgroundColor = Theme.BgWhite;
            ContentArea5BackgroundColor = Theme.BgWhite;
            ContentArea6BackgroundColor = Theme.BgWhite;
            ContentArea7BackgroundColor = Theme.BgWhite;
            ContentArea8BackgroundColor = Theme.BgWhite;
            ContentArea9BackgroundColor = Theme.BgWhite;
            ContentArea10BackgroundColor = Theme.BgWhite;

            ContentArea1Width = ContentAreaWidthConstant.NormalValue;
            ContentArea2Width = ContentAreaWidthConstant.NormalValue;
            ContentArea3Width = ContentAreaWidthConstant.NormalValue;
            ContentArea4Width = ContentAreaWidthConstant.NormalValue;
            ContentArea5Width = ContentAreaWidthConstant.NormalValue;
            ContentArea6Width = ContentAreaWidthConstant.NormalValue;
            ContentArea7Width = ContentAreaWidthConstant.NormalValue;
            ContentArea8Width = ContentAreaWidthConstant.NormalValue;
            ContentArea9Width = ContentAreaWidthConstant.NormalValue;
            ContentArea10Width = ContentAreaWidthConstant.NormalValue;

            
            base.SetDefaultValues(contentType);
        }
    }
}