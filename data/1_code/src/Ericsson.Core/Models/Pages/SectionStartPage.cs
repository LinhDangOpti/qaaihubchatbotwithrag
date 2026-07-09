using System.Collections.Generic;
using EPiServer.Core;
using EPiServer.DataAbstraction;
using EPiServer.DataAnnotations;
using EPiServer.Shell.ObjectEditing;
using Ericsson.Core.Business.Attributes;
using Ericsson.Core.Business.EditorDescriptors;
using Ericsson.Core.Models.Blocks;
using Ericsson.Core.Models.Interfaces;
using Ericsson.Core.Models.Pages.Abstractions;
using Ericsson.Core.Models.Properties.ContentAreaTheme;
using System.ComponentModel.DataAnnotations;
using EPiServer.Cms.Shell.UI.ObjectEditing.EditorDescriptors;
using Ericsson.Core.Models.Properties.ContentAreaWidth;
using Ericsson.Core.Models.Properties.PropertyLists.EtrReportPage;
using static Ericsson.Core.Global;

namespace Ericsson.Core.Models.Pages
{
    [ContentType(DisplayName = "Rich content", GUID = "c33763ca-6312-4521-9153-ed0812572456",
        Description = "Used as as start of a section or for highlitghtning content.",
        Order = 40,
        GroupName = TypeGroupNames.Content)]
    [SiteImageUrl(StaticGraphicsFolderPath + "section-start-page.jpg")]
    [EricssonAvailableContent(Excludes = new[] { typeof(IHeroSectionItem) })]
    public class SectionStartPage : ListablePage, IHasHeroSection, IHasSectionMenu, IHasFullWidthContentArea, IShareLinksPage
    {
        #region Layout

        [Display(Name = "Show left Menu", GroupName = TabGroupNames.Layout, Order = 100)]
        [ScaffoldColumn(true)]
        public override bool ShowLeftMenu
        {
            get
            {
                var showLeftMenu = this.GetPropertyValue(p => p.ShowLeftMenu);
                return showLeftMenu;
            }
            set { this.SetPropertyValue(p => p.ShowLeftMenu, value); }
        }

        [Display(GroupName = TabGroupNames.Layout, Order = 120)]
        [ScaffoldColumn(true)]
        public override bool ShowLeftMenuOnlyOneParentPage { get; set; }

        #endregion
        
        // override this prop inherited from PublicContentPage to use custom attribute
        // to verify which blocks are not allowed in tinyMce
        [CultureSpecific]
        [Display(Name = "Main content", Order = 300, GroupName = TabGroupNames.Content)]
        [XhtmlStringNotAllowedBlockTypesForListPageTypes]
        public override XhtmlString MainBody { get; set; }

        [CultureSpecific]
        [Display(Name = "Hero", Description = "The page hero section.", GroupName = TabGroupNames.HeroSection,
            Order = 10)]
        [AllowedTypes(typeof(SmallHeroBlock), typeof(SimpleHeroBlock), typeof(BigHeroBlock), typeof(HubHeroBlock),
            typeof(HubHeroSmallBlock))]
        [UIHint(NoDisplayOptionContentAreaEditorDescriptor.UiHint)]
        public virtual ContentArea HeroSection { get; set; }

        /// <summary>
        /// In base class, it will fallback to page name if heading is empty. Must override heading property return empty if nothing is set
        /// </summary>
        [CultureSpecific]
        [Display(Name = "Heading", Order = 100, GroupName = TabGroupNames.Content)]
        public override string Heading { get; set; }

        [CultureSpecific]
        [Display(GroupName = TabGroupNames.Content, Order = 350)]
        public virtual bool UseAnchorLink { get; set; }

        #region Content areas

        #region Content area 1

        [CultureSpecific]
        [Display(Name = "Content area heading 1", Order = 400, GroupName = TabGroupNames.Content)]
        public virtual string ContentHeading1 { get; set; }
        
        [Searchable(false)]
        [CultureSpecific]
        [Display(GroupName = TabGroupNames.Content, Order = 430)]
        [SelectOne(SelectionFactoryType = typeof(ContentAreaThemeSelectionFactory))]
        public virtual string ContentArea1BackgroundColor { get; set; }
        
        [Searchable(false)]
        [CultureSpecific]
        [Display(GroupName = TabGroupNames.Content, Order = 450)]
        [SelectOne(SelectionFactoryType = typeof(ContentAreaWidthSelectionFactory))]
        public virtual string ContentArea1Width { get; set; }

        [CultureSpecific]
        [Display(Name = "Content area 1", Order = 500, GroupName = TabGroupNames.Content)]
        public virtual ContentArea ContentArea1 { get; set; }

        #endregion

        #region Content area 2

        [CultureSpecific]
        [Display(Name = "Content area heading 2", Order = 600, GroupName = TabGroupNames.Content)]
        public virtual string ContentHeading2 { get; set; }
        
        [Searchable(false)]
        [CultureSpecific]
        [Display(GroupName = TabGroupNames.Content, Order = 630)]
        [SelectOne(SelectionFactoryType = typeof(ContentAreaThemeSelectionFactory))]
        public virtual string ContentArea2BackgroundColor { get; set; }
        
        [Searchable(false)]
        [CultureSpecific]
        [Display(GroupName = TabGroupNames.Content, Order = 650)]
        [SelectOne(SelectionFactoryType = typeof(ContentAreaWidthSelectionFactory))]
        public virtual string ContentArea2Width { get; set; }

        [CultureSpecific]
        [Display(Name = "Content area 2", Order = 700, GroupName = TabGroupNames.Content)]
        public virtual ContentArea ContentArea2 { get; set; }

        #endregion

        #region Content area 3

        [CultureSpecific]
        [Display(Name = "Content area heading 3", Order = 800, GroupName = TabGroupNames.Content)]
        public virtual string ContentHeading3 { get; set; }

        [Searchable(false)]
        [CultureSpecific]
        [Display(GroupName = TabGroupNames.Content, Order = 850)]
        [SelectOne(SelectionFactoryType = typeof(ContentAreaThemeSelectionFactory))]
        public virtual string ContentArea3BackgroundColor { get; set; }
        
        [Searchable(false)]
        [CultureSpecific]
        [Display(GroupName = TabGroupNames.Content, Order = 860)]
        [SelectOne(SelectionFactoryType = typeof(ContentAreaWidthSelectionFactory))]
        public virtual string ContentArea3Width { get; set; }

        [CultureSpecific]
        [Display(Name = "Content area 3", Order = 900, GroupName = TabGroupNames.Content)]
        public virtual ContentArea ContentArea3 { get; set; }

        #endregion

        #region Content area 4

        [CultureSpecific]
        [Display(Name = "Content area heading 4", Order = 1000, GroupName = TabGroupNames.Content)]
        public virtual string ContentHeading4 { get; set; }
        
        [Searchable(false)]
        [CultureSpecific]
        [Display(GroupName = TabGroupNames.Content, Order = 1030)]
        [SelectOne(SelectionFactoryType = typeof(ContentAreaThemeSelectionFactory))]
        public virtual string ContentArea4BackgroundColor { get; set; }
        
        [Searchable(false)]
        [CultureSpecific]
        [Display(GroupName = TabGroupNames.Content, Order = 1050)]
        [SelectOne(SelectionFactoryType = typeof(ContentAreaWidthSelectionFactory))]
        public virtual string ContentArea4Width { get; set; }

        [CultureSpecific]
        [Display(Name = "Content area 4", Order = 1100, GroupName = TabGroupNames.Content)]
        public virtual ContentArea ContentArea4 { get; set; }

        #endregion

        #region Content area 5

        [CultureSpecific]
        [Display(Name = "Content area heading 5", Order = 1200, GroupName = TabGroupNames.Content)]
        public virtual string ContentHeading5 { get; set; }

        [Searchable(false)]
        [CultureSpecific]
        [Display(GroupName = TabGroupNames.Content, Order = 1250)]
        [SelectOne(SelectionFactoryType = typeof(ContentAreaThemeSelectionFactory))]
        public virtual string ContentArea5BackgroundColor { get; set; }
        
        [Searchable(false)]
        [CultureSpecific]
        [Display(GroupName = TabGroupNames.Content, Order = 1260)]
        [SelectOne(SelectionFactoryType = typeof(ContentAreaWidthSelectionFactory))]
        public virtual string ContentArea5Width { get; set; }

        [CultureSpecific]
        [Display(Name = "Content area 5", Order = 1300, GroupName = TabGroupNames.Content)]
        public virtual ContentArea ContentArea5 { get; set; }

        #endregion

        #region Content area 6

        [CultureSpecific]
        [Display(Name = "Content area heading 6", Order = 1400, GroupName = TabGroupNames.Content)]
        public virtual string ContentHeading6 { get; set; }
        
        [Searchable(false)]
        [CultureSpecific]
        [Display(GroupName = TabGroupNames.Content, Order = 1430)]
        [SelectOne(SelectionFactoryType = typeof(ContentAreaThemeSelectionFactory))]
        public virtual string ContentArea6BackgroundColor { get; set; }
        
        [Searchable(false)]
        [CultureSpecific]
        [Display(GroupName = TabGroupNames.Content, Order = 1450)]
        [SelectOne(SelectionFactoryType = typeof(ContentAreaWidthSelectionFactory))]
        public virtual string ContentArea6Width { get; set; }

        [CultureSpecific]
        [Display(Name = "Content area 6", Order = 1500, GroupName = TabGroupNames.Content)]
        public virtual ContentArea ContentArea6 { get; set; }

        #endregion

        #region Content area 7

        [CultureSpecific]
        [Display(Name = "Content area heading 7", Order = 1600, GroupName = TabGroupNames.Content)]
        public virtual string ContentHeading7 { get; set; }

        [Searchable(false)]
        [CultureSpecific]
        [Display(GroupName = TabGroupNames.Content, Order = 1650)]
        [SelectOne(SelectionFactoryType = typeof(ContentAreaThemeSelectionFactory))]
        public virtual string ContentArea7BackgroundColor { get; set; }
        
        [Searchable(false)]
        [CultureSpecific]
        [Display(GroupName = TabGroupNames.Content, Order = 1660)]
        [SelectOne(SelectionFactoryType = typeof(ContentAreaWidthSelectionFactory))]
        public virtual string ContentArea7Width { get; set; }

        [CultureSpecific]
        [Display(Name = "Content area 7", Order = 1700, GroupName = TabGroupNames.Content)]
        public virtual ContentArea ContentArea7 { get; set; }

        #endregion

        #region Content area 8

        [CultureSpecific]
        [Display(Name = "Content area heading 8", Order = 1800, GroupName = TabGroupNames.Content)]
        public virtual string ContentHeading8 { get; set; }
        
        [Searchable(false)]
        [CultureSpecific]
        [Display(GroupName = TabGroupNames.Content, Order = 1830)]
        [SelectOne(SelectionFactoryType = typeof(ContentAreaThemeSelectionFactory))]
        public virtual string ContentArea8BackgroundColor { get; set; }
        
        [Searchable(false)]
        [CultureSpecific]
        [Display(GroupName = TabGroupNames.Content, Order = 1850)]
        [SelectOne(SelectionFactoryType = typeof(ContentAreaWidthSelectionFactory))]
        public virtual string ContentArea8Width { get; set; }

        [CultureSpecific]
        [Display(Name = "Content area 8", Order = 1900, GroupName = TabGroupNames.Content)]
        public virtual ContentArea ContentArea8 { get; set; }

        #endregion

        #region Content area 9

        [CultureSpecific]
        [Display(Name = "Content area heading 9", Order = 2000, GroupName = TabGroupNames.Content)]
        public virtual string ContentHeading9 { get; set; }
        
        [Searchable(false)]
        [CultureSpecific]
        [Display(GroupName = TabGroupNames.Content, Order = 2020)]
        [SelectOne(SelectionFactoryType = typeof(ContentAreaThemeSelectionFactory))]
        public virtual string ContentArea9BackgroundColor { get; set; }
        
        [Searchable(false)]
        [CultureSpecific]
        [Display(GroupName = TabGroupNames.Content, Order = 2050)]
        [SelectOne(SelectionFactoryType = typeof(ContentAreaWidthSelectionFactory))]
        public virtual string ContentArea9Width { get; set; }

        [CultureSpecific]
        [Display(Name = "Content area 9", Order = 2100, GroupName = TabGroupNames.Content)]
        public virtual ContentArea ContentArea9 { get; set; }
        
        #endregion

        #region Content area 10

        [CultureSpecific]
        [Display(Name = "Content area heading 10", Order = 2200, GroupName = TabGroupNames.Content)]
        public virtual string ContentHeading10 { get; set; }
        
        [Searchable(false)]
        [CultureSpecific]
        [Display(GroupName = TabGroupNames.Content, Order = 2230)]
        [SelectOne(SelectionFactoryType = typeof(ContentAreaThemeSelectionFactory))]
        public virtual string ContentArea10BackgroundColor { get; set; }
        
        [Searchable(false)]
        [CultureSpecific]
        [Display(GroupName = TabGroupNames.Content, Order = 2250)]
        [SelectOne(SelectionFactoryType = typeof(ContentAreaWidthSelectionFactory))]
        public virtual string ContentArea10Width { get; set; }

        [CultureSpecific]
        [Display(Name = "Content area 10", Order = 2300, GroupName = TabGroupNames.Content)]
        public virtual ContentArea ContentArea10 { get; set; }

        #endregion

        #region Content area 11

        [CultureSpecific]
        [Display(Name = "Content area heading 11", Order = 2400, GroupName = TabGroupNames.Content)]
        public virtual string ContentHeading11 { get; set; }
        
        [Searchable(false)]
        [CultureSpecific]
        [Display(GroupName = TabGroupNames.Content, Order = 2430)]
        [SelectOne(SelectionFactoryType = typeof(ContentAreaThemeSelectionFactory))]
        public virtual string ContentArea11BackgroundColor { get; set; }
        
        [Searchable(false)]
        [CultureSpecific]
        [Display(GroupName = TabGroupNames.Content, Order = 2450)]
        [SelectOne(SelectionFactoryType = typeof(ContentAreaWidthSelectionFactory))]
        public virtual string ContentArea11Width { get; set; }

        [CultureSpecific]
        [Display(Name = "Content area 11", Order = 2500, GroupName = TabGroupNames.Content)]
        public virtual ContentArea ContentArea11 { get; set; }

        #endregion

        #region Content area 12

        [CultureSpecific]
        [Display(Name = "Content area heading 12", Order = 2600, GroupName = TabGroupNames.Content)]
        public virtual string ContentHeading12 { get; set; }
        
        [Searchable(false)]
        [CultureSpecific]
        [Display(GroupName = TabGroupNames.Content, Order = 2630)]
        [SelectOne(SelectionFactoryType = typeof(ContentAreaThemeSelectionFactory))]
        public virtual string ContentArea12BackgroundColor { get; set; }
        
        [Searchable(false)]
        [CultureSpecific]
        [Display(GroupName = TabGroupNames.Content, Order = 2650)]
        [SelectOne(SelectionFactoryType = typeof(ContentAreaWidthSelectionFactory))]
        public virtual string ContentArea12Width { get; set; }

        [CultureSpecific]
        [Display(Name = "Content area 12", Order = 2700, GroupName = TabGroupNames.Content)]
        public virtual ContentArea ContentArea12 { get; set; }

        #endregion

        #region Content area 13

        [CultureSpecific]
        [Display(Name = "Content area heading 13", Order = 2800, GroupName = TabGroupNames.Content)]
        public virtual string ContentHeading13 { get; set; }
        
        [Searchable(false)]
        [CultureSpecific]
        [Display(GroupName = TabGroupNames.Content, Order = 2830)]
        [SelectOne(SelectionFactoryType = typeof(ContentAreaThemeSelectionFactory))]
        public virtual string ContentArea13BackgroundColor { get; set; }
        
        [Searchable(false)]
        [CultureSpecific]
        [Display(GroupName = TabGroupNames.Content, Order = 2850)]
        [SelectOne(SelectionFactoryType = typeof(ContentAreaWidthSelectionFactory))]
        public virtual string ContentArea13Width { get; set; }

        [CultureSpecific]
        [Display(Name = "Content area 13", Order = 2900, GroupName = TabGroupNames.Content)]
        public virtual ContentArea ContentArea13 { get; set; }

        #endregion

        #region Content area 14

        [CultureSpecific]
        [Display(Name = "Content area heading 14", Order = 3000, GroupName = TabGroupNames.Content)]
        public virtual string ContentHeading14 { get; set; }
        
        [Searchable(false)]
        [CultureSpecific]
        [Display(GroupName = TabGroupNames.Content, Order = 3030)]
        [SelectOne(SelectionFactoryType = typeof(ContentAreaThemeSelectionFactory))]
        public virtual string ContentArea14BackgroundColor { get; set; }
        
        [Searchable(false)]
        [CultureSpecific]
        [Display(GroupName = TabGroupNames.Content, Order = 3050)]
        [SelectOne(SelectionFactoryType = typeof(ContentAreaWidthSelectionFactory))]
        public virtual string ContentArea14Width { get; set; }

        [CultureSpecific]
        [Display(Name = "Content area 14", Order = 3100, GroupName = TabGroupNames.Content)]
        public virtual ContentArea ContentArea14 { get; set; }

        #endregion

        #region Content area 15

        [CultureSpecific]
        [Display(Name = "Content area heading 15", Order = 3200, GroupName = TabGroupNames.Content)]
        public virtual string ContentHeading15 { get; set; }
        
        [Searchable(false)]
        [CultureSpecific]
        [Display(GroupName = TabGroupNames.Content, Order = 3230)]
        [SelectOne(SelectionFactoryType = typeof(ContentAreaThemeSelectionFactory))]
        public virtual string ContentArea15BackgroundColor { get; set; }
        
        [Searchable(false)]
        [CultureSpecific]
        [Display(GroupName = TabGroupNames.Content, Order = 3250)]
        [SelectOne(SelectionFactoryType = typeof(ContentAreaWidthSelectionFactory))]
        public virtual string ContentArea15Width { get; set; }

        [CultureSpecific]
        [Display(Name = "Content area 15", Order = 3300, GroupName = TabGroupNames.Content)]
        public virtual ContentArea ContentArea15 { get; set; }

        #endregion

        [Ignore]
        public bool HasSectionMenu => !string.IsNullOrWhiteSpace(ContentHeading1) || !string.IsNullOrWhiteSpace(ContentHeading2) || !string.IsNullOrWhiteSpace(ContentHeading3)
                                      || !string.IsNullOrWhiteSpace(ContentHeading4) || !string.IsNullOrWhiteSpace(ContentHeading5) || !string.IsNullOrWhiteSpace(ContentHeading6)
                                      || !string.IsNullOrWhiteSpace(ContentHeading7) || !string.IsNullOrWhiteSpace(ContentHeading8) || !string.IsNullOrWhiteSpace(ContentHeading9)
                                      || !string.IsNullOrWhiteSpace(ContentHeading10) || !string.IsNullOrWhiteSpace(ContentHeading11) || !string.IsNullOrWhiteSpace(ContentHeading12)
                                      || !string.IsNullOrWhiteSpace(ContentHeading13) || !string.IsNullOrWhiteSpace(ContentHeading14);


        #endregion

        [Display(GroupName = TabGroupNames.Content, Order = 3350)]
        [CultureSpecific]
        [EditorDescriptor(EditorDescriptorType = typeof(CollectionEditorDescriptor<Reference>))]
        [FriendlyUrlItemList(nameof(Reference.ReferenceLink), null)]
        [ClientEditor(ClientEditingClass = "ericsson/editors/FriendlyUrlItemCollectionEditor")]
        public virtual IList<Reference> References { get; set; }
        
        #region Hidden Columns

        [ScaffoldColumn(false)] public override ContentReference CanonicalLink { get; set; }

        [ScaffoldColumn(false)] public override ContentReference ListImage { get; set; }
        [ScaffoldColumn(false)] public override string ListImageAltText { get; set; }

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
            ContentArea11BackgroundColor = Theme.BgWhite;
            ContentArea12BackgroundColor = Theme.BgWhite;
            ContentArea13BackgroundColor = Theme.BgWhite;
            ContentArea14BackgroundColor = Theme.BgWhite;
            ContentArea15BackgroundColor = Theme.BgWhite;

            ContentArea1Width = ContentAreaWidthConstant.WideValue;
            ContentArea2Width = ContentAreaWidthConstant.WideValue;
            ContentArea3Width = ContentAreaWidthConstant.WideValue;
            ContentArea4Width = ContentAreaWidthConstant.WideValue;
            ContentArea5Width = ContentAreaWidthConstant.WideValue;
            ContentArea6Width = ContentAreaWidthConstant.WideValue;
            ContentArea7Width = ContentAreaWidthConstant.WideValue;
            ContentArea8Width = ContentAreaWidthConstant.WideValue;
            ContentArea9Width = ContentAreaWidthConstant.WideValue;
            ContentArea10Width = ContentAreaWidthConstant.WideValue;
            ContentArea11Width = ContentAreaWidthConstant.WideValue;
            ContentArea12Width = ContentAreaWidthConstant.WideValue;
            ContentArea13Width = ContentAreaWidthConstant.WideValue;
            ContentArea14Width = ContentAreaWidthConstant.WideValue;
            ContentArea15Width = ContentAreaWidthConstant.WideValue;
            
            base.SetDefaultValues(contentType);
        }
    }
}