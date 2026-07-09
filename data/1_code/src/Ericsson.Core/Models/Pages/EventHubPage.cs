using EPiServer.Core;
using EPiServer.DataAnnotations;
using EPiServer.Shell.ObjectEditing;
using Ericsson.Core.Business.EditorDescriptors;
using Ericsson.Core.Models.Blocks;
using Ericsson.Core.Models.Interfaces;
using Ericsson.Core.Models.Pages.Abstractions;
using Ericsson.Core.Models.Properties.ContentAreaTheme;
using System.ComponentModel.DataAnnotations;
using Ericsson.Core.Models.Properties.ContentAreaWidth;
using static Ericsson.Core.Global;

namespace Ericsson.Core.Models.Pages;

[ContentType(GUID = "6834BEBB-3C6E-42E3-9735-0D15F5C8EAA4", GroupName = TypeGroupNames.MWC)]
[SiteImageUrl(StaticGraphicsFolderPath + "section-start-page.jpg")]
public class EventHubPage : MwcBasePage, IHasHeroSection, IShareLinksPage
{
    [CultureSpecific]
    [Display(Order = 10, GroupName = TabGroupNames.Content)]
    public virtual bool IncludeChildrenInActiveSession { get; set; }
    
    #region HeroSection

    [CultureSpecific]
    [Display(GroupName = TabGroupNames.HeroSection, Order = 5)]
    [AllowedTypes(typeof(SmallHeroBlock), typeof(SimpleHeroBlock), typeof(BigHeroBlock), typeof(HubHeroBlock), typeof(HubHeroSmallBlock))]
    [UIHint(NoDisplayOptionContentAreaEditorDescriptor.UiHint)]
    public virtual ContentArea HeroSection { get; set; }

    #endregion

    #region Content area 1

    [CultureSpecific]
    [Display(Order = 400, GroupName = TabGroupNames.Content)]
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

    [Searchable(false)]
    [CultureSpecific]
    [Display(Order = 460, GroupName = TabGroupNames.Content)]
    public virtual bool ContentArea1UseStaggered { get; set; }

    [CultureSpecific]
    [Display(Order = 500, GroupName = TabGroupNames.Content)]
    public virtual ContentArea ContentArea1 { get; set; }

    #endregion

    #region Content area 2

    [CultureSpecific]
    [Display(Order = 600, GroupName = TabGroupNames.Content)]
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

    [Searchable(false)]
    [CultureSpecific]
    [Display(Order = 660, GroupName = TabGroupNames.Content)]
    public virtual bool ContentArea2UseStaggered { get; set; }

    [CultureSpecific]
    [Display(Order = 700, GroupName = TabGroupNames.Content)]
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

    [Searchable(false)]
    [CultureSpecific]
    [Display(Order = 870, GroupName = TabGroupNames.Content)]
    public virtual bool ContentArea3UseStaggered { get; set; }

    [CultureSpecific]
    [Display(Order = 900, GroupName = TabGroupNames.Content)]
    public virtual ContentArea ContentArea3 { get; set; }

    #endregion

    #region Content area 4

    [CultureSpecific]
    [Display(Order = 1000, GroupName = TabGroupNames.Content)]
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

    [Searchable(false)]
    [CultureSpecific]
    [Display(Order = 1070, GroupName = TabGroupNames.Content)]
    public virtual bool ContentArea4UseStaggered { get; set; }

    [CultureSpecific]
    [Display(Order = 1100, GroupName = TabGroupNames.Content)]
    public virtual ContentArea ContentArea4 { get; set; }

    #endregion

    #region Content area 5

    [CultureSpecific]
    [Display(Order = 1200, GroupName = TabGroupNames.Content)]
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

    [Searchable(false)]
    [CultureSpecific]
    [Display(Order = 1270, GroupName = TabGroupNames.Content)]
    public virtual bool ContentArea5UseStaggered { get; set; }

    [CultureSpecific]
    [Display(Order = 1300, GroupName = TabGroupNames.Content)]
    public virtual ContentArea ContentArea5 { get; set; }

    #endregion

    #region Content area 6

    [CultureSpecific]
    [Display(Order = 1400, GroupName = TabGroupNames.Content)]
    public virtual string ContentHeading6 { get; set; }

    [Searchable(false)]
    [CultureSpecific]
    [Display(GroupName = TabGroupNames.Content, Order = 1450)]
    [SelectOne(SelectionFactoryType = typeof(ContentAreaThemeSelectionFactory))]
    public virtual string ContentArea6BackgroundColor { get; set; }

    [Searchable(false)]
    [CultureSpecific]
    [Display(GroupName = TabGroupNames.Content, Order = 1460)]
    [SelectOne(SelectionFactoryType = typeof(ContentAreaWidthSelectionFactory))]
    public virtual string ContentArea6Width { get; set; }

    [Searchable(false)]
    [CultureSpecific]
    [Display(Order = 1470, GroupName = TabGroupNames.Content)]
    public virtual bool ContentArea6UseStaggered { get; set; }

    [CultureSpecific]
    [Display(Order = 1500, GroupName = TabGroupNames.Content)]
    public virtual ContentArea ContentArea6 { get; set; }

    #endregion

    #region Content area 7

    [CultureSpecific]
    [Display(Order = 1600, GroupName = TabGroupNames.Content)]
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

    [Searchable(false)]
    [CultureSpecific]
    [Display(Order = 1670, GroupName = TabGroupNames.Content)]
    public virtual bool ContentArea7UseStaggered { get; set; }

    [CultureSpecific]
    [Display(Order = 1700, GroupName = TabGroupNames.Content)]
    public virtual ContentArea ContentArea7 { get; set; }

    #endregion

    #region Content area 8

    [CultureSpecific]
    [Display(Order = 1800, GroupName = TabGroupNames.Content)]
    public virtual string ContentHeading8 { get; set; }

    [Searchable(false)]
    [CultureSpecific]
    [Display(GroupName = TabGroupNames.Content, Order = 1850)]
    [SelectOne(SelectionFactoryType = typeof(ContentAreaThemeSelectionFactory))]
    public virtual string ContentArea8BackgroundColor { get; set; }

    [Searchable(false)]
    [CultureSpecific]
    [Display(GroupName = TabGroupNames.Content, Order = 1860)]
    [SelectOne(SelectionFactoryType = typeof(ContentAreaWidthSelectionFactory))]
    public virtual string ContentArea8Width { get; set; }

    [Searchable(false)]
    [CultureSpecific]
    [Display(Order = 1870, GroupName = TabGroupNames.Content)]
    public virtual bool ContentArea8UseStaggered { get; set; }

    [CultureSpecific]
    [Display(Order = 1900, GroupName = TabGroupNames.Content)]
    public virtual ContentArea ContentArea8 { get; set; }

    #endregion

    #region Content area 9

    [CultureSpecific]
    [Display(Order = 2000, GroupName = TabGroupNames.Content)]
    public virtual string ContentHeading9 { get; set; }

    [Searchable(false)]
    [CultureSpecific]
    [Display(GroupName = TabGroupNames.Content, Order = 2050)]
    [SelectOne(SelectionFactoryType = typeof(ContentAreaThemeSelectionFactory))]
    public virtual string ContentArea9BackgroundColor { get; set; }

    [Searchable(false)]
    [CultureSpecific]
    [Display(GroupName = TabGroupNames.Content, Order = 2060)]
    [SelectOne(SelectionFactoryType = typeof(ContentAreaWidthSelectionFactory))]
    public virtual string ContentArea9Width { get; set; }

    [Searchable(false)]
    [CultureSpecific]
    [Display(Order = 2070, GroupName = TabGroupNames.Content)]
    public virtual bool ContentArea9UseStaggered { get; set; }

    [CultureSpecific]
    [Display(Order = 2100, GroupName = TabGroupNames.Content)]
    public virtual ContentArea ContentArea9 { get; set; }

    #endregion

    #region Content area 10

    [CultureSpecific]
    [Display(Order = 2200, GroupName = TabGroupNames.Content)]
    public virtual string ContentHeading10 { get; set; }

    [Searchable(false)]
    [CultureSpecific]
    [Display(GroupName = TabGroupNames.Content, Order = 2250)]
    [SelectOne(SelectionFactoryType = typeof(ContentAreaThemeSelectionFactory))]
    public virtual string ContentArea10BackgroundColor { get; set; }

    [Searchable(false)]
    [CultureSpecific]
    [Display(GroupName = TabGroupNames.Content, Order = 2260)]
    [SelectOne(SelectionFactoryType = typeof(ContentAreaWidthSelectionFactory))]
    public virtual string ContentArea10Width { get; set; }

    [Searchable(false)]
    [CultureSpecific]
    [Display(Order = 2270, GroupName = TabGroupNames.Content)]
    public virtual bool ContentArea10UseStaggered { get; set; }

    [CultureSpecific]
    [Display(Order = 2300, GroupName = TabGroupNames.Content)]
    public virtual ContentArea ContentArea10 { get; set; }

    #endregion


    #region Hidden properties

    [ScaffoldColumn(false)] public override string Heading { get; set; }
    [ScaffoldColumn(false)] public override string Preamble { get; set; }
    [ScaffoldColumn(false)] public override XhtmlString MainBody { get; set; }

    #endregion
}