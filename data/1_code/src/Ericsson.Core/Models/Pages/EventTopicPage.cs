using System.ComponentModel.DataAnnotations;
using EPiServer.Core;
using EPiServer.DataAnnotations;
using EPiServer.Shell.ObjectEditing;
using Ericsson.Core.Models.Interfaces;
using Ericsson.Core.Models.Pages.Abstractions;
using EPiServer.Web;
using Ericsson.Core.Business.Attributes;
using Ericsson.Core.Business.EditorDescriptors;
using Ericsson.Core.Models.Properties.ContentAreaTheme;
using Ericsson.Core.Models.Properties.ContentAreaWidth;
using static Ericsson.Core.Global;
using Ericsson.Core.Helpers;
using EPiBootstrapArea;

namespace Ericsson.Core.Models.Pages;

[ContentType(GUID = "17501B2A-C6A1-4180-9C3E-02D860172CF9", GroupName = TypeGroupNames.MWC)]
[SiteImageUrl(StaticGraphicsFolderPath + "old-article-icon.png")]
[DefaultDisplayOption(ContentAreaTags.OneThirdWidth)]
public class EventTopicPage : MwcBasePage, IHasMainImage, IHasListImage, IShareLinksPage    
{
    [CultureSpecific]
    [Display(Order = 10, GroupName = TabGroupNames.Content)]
    public virtual string EyebrowHeading { get; set; }

    [CultureSpecific]
    [Display(Order = 20, GroupName = TabGroupNames.Content)]
    [UIHint(UIHint.Textarea)]
    public virtual XhtmlString TopicHeading { get; set; }

    [CultureSpecific]
    [Display(Order = 30, GroupName = TabGroupNames.Content)]
    [UIHint(UIHint.Textarea)]
    public override string Preamble { get; set; }

    [CultureSpecific]
    [UIHint(Qbank.Connector.Core.Web.UIHint.QBankMedia)]
    [Display(Order = 40, GroupName = TabGroupNames.Content)]
    public virtual ContentReference MainImage { get; set; }

    [CultureSpecific]
    [Display(Order = 50, GroupName = TabGroupNames.Content)]
    [UIHint(MediumTextBoxEditorDescriptor.MediumTextBox)]
    public virtual string AltText { get; set; }
    [CultureSpecific]
    [Display(Order = 60, GroupName = TabGroupNames.Content)]
    [UIHint(Qbank.Connector.Core.Web.UIHint.QBankMedia)]
    public virtual ContentReference ListImage { get; set; }

    [UIHint(MediumTextBoxEditorDescriptor.MediumTextBox)]
    [CultureSpecific]
    [Display(Order = 70, GroupName = TabGroupNames.Content)]
    public virtual string ListImageAltText { get; set; }

    #region Content area 1

    [GroupingHeader("Content area 1")]
    [Searchable(false)]
    [CultureSpecific]
    [Display(GroupName = TabGroupNames.Content, Order = 1000)]
    [SelectOne(SelectionFactoryType = typeof(ContentAreaThemeSelectionFactory))]
    public virtual string ContentArea1BackgroundColor { get; set; }

    [Searchable(false)]
    [CultureSpecific]
    [Display(GroupName = TabGroupNames.Content, Order = 1100)]
    [SelectOne(SelectionFactoryType = typeof(ContentAreaWidthSelectionFactory))]
    public virtual string ContentArea1Width { get; set; }

    [Searchable(false)]
    [CultureSpecific]
    [Display(Order = 1120, GroupName = TabGroupNames.Content)]
    public virtual bool ContentArea1UseStaggered { get; set; }

    [CultureSpecific]
    [Display(Order = 1200, GroupName = TabGroupNames.Content)]
    public virtual ContentArea ContentArea1 { get; set; }

    #endregion

    #region Content area 2

    [GroupingHeader("Content area 2")]
    [Searchable(false)]
    [CultureSpecific]
    [Display(GroupName = TabGroupNames.Content, Order = 1220)]
    [SelectOne(SelectionFactoryType = typeof(ContentAreaThemeSelectionFactory))]
    public virtual string ContentArea2BackgroundColor { get; set; }

    [Searchable(false)]
    [CultureSpecific]
    [Display(GroupName = TabGroupNames.Content, Order = 1230)]
    [SelectOne(SelectionFactoryType = typeof(ContentAreaWidthSelectionFactory))]
    public virtual string ContentArea2Width { get; set; }

    [Searchable(false)]
    [CultureSpecific]
    [Display(Order = 1240, GroupName = TabGroupNames.Content)]
    public virtual bool ContentArea2UseStaggered { get; set; }

    [CultureSpecific]
    [Display(Order = 1250, GroupName = TabGroupNames.Content)]
    public virtual ContentArea ContentArea2 { get; set; }

    #endregion

    #region Content area 3

    [GroupingHeader("Content area 3")]
    [Searchable(false)]
    [CultureSpecific]
    [Display(GroupName = TabGroupNames.Content, Order = 1400)]
    [SelectOne(SelectionFactoryType = typeof(ContentAreaThemeSelectionFactory))]
    public virtual string ContentArea3BackgroundColor { get; set; }

    [Searchable(false)]
    [CultureSpecific]
    [Display(GroupName = TabGroupNames.Content, Order = 1500)]
    [SelectOne(SelectionFactoryType = typeof(ContentAreaWidthSelectionFactory))]
    public virtual string ContentArea3Width { get; set; }

    [Searchable(false)]
    [CultureSpecific]
    [Display(Order = 1600, GroupName = TabGroupNames.Content)]
    public virtual bool ContentArea3UseStaggered { get; set; }

    [CultureSpecific]
    [Display(Order = 1700, GroupName = TabGroupNames.Content)]
    public virtual ContentArea ContentArea3 { get; set; }

    #endregion

    #region Content area 4

    [GroupingHeader("Content area 4")]
    [Searchable(false)]
    [CultureSpecific]
    [Display(GroupName = TabGroupNames.Content, Order = 1900)]
    [SelectOne(SelectionFactoryType = typeof(ContentAreaThemeSelectionFactory))]
    public virtual string ContentArea4BackgroundColor { get; set; }

    [Searchable(false)]
    [CultureSpecific]
    [Display(GroupName = TabGroupNames.Content, Order = 2000)]
    [SelectOne(SelectionFactoryType = typeof(ContentAreaWidthSelectionFactory))]
    public virtual string ContentArea4Width { get; set; }

    [Searchable(false)]
    [CultureSpecific]
    [Display(Order = 2100, GroupName = TabGroupNames.Content)]
    public virtual bool ContentArea4UseStaggered { get; set; }

    [CultureSpecific]
    [Display(Order = 2200, GroupName = TabGroupNames.Content)]
    public virtual ContentArea ContentArea4 { get; set; }

    #endregion

    #region Content area 5

    [GroupingHeader("Content area 5")]
    [Searchable(false)]
    [CultureSpecific]
    [Display(GroupName = TabGroupNames.Content, Order = 2400)]
    [SelectOne(SelectionFactoryType = typeof(ContentAreaThemeSelectionFactory))]
    public virtual string ContentArea5BackgroundColor { get; set; }

    [Searchable(false)]
    [CultureSpecific]
    [Display(GroupName = TabGroupNames.Content, Order = 2500)]
    [SelectOne(SelectionFactoryType = typeof(ContentAreaWidthSelectionFactory))]
    public virtual string ContentArea5Width { get; set; }

    [Searchable(false)]
    [CultureSpecific]
    [Display(Order = 2600, GroupName = TabGroupNames.Content)]
    public virtual bool ContentArea5UseStaggered { get; set; }

    [CultureSpecific]
    [Display(Order = 2700, GroupName = TabGroupNames.Content)]
    public virtual ContentArea ContentArea5 { get; set; }

    #endregion

    #region Hidden properties

    [ScaffoldColumn(false)] public override string Heading { get; set; }
    [ScaffoldColumn(false)] public override XhtmlString MainBody { get; set; }
    [ScaffoldColumn(false)] public virtual string ImageCaption { get; set; }
    [ScaffoldColumn(false)] public virtual string ListHeading { get; set; }

    #endregion

    public string GetShortAbout()
    {
        return string.IsNullOrWhiteSpace(Preamble) ? Preamble : Preamble.Truncate(100,true);
    }
}