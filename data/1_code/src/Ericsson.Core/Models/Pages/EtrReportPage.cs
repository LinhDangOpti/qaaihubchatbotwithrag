using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using EPiServer.Cms.Shell.UI.ObjectEditing.EditorDescriptors;
using EPiServer.Core;
using EPiServer.DataAbstraction;
using EPiServer.DataAnnotations;
using EPiServer.Shell.ObjectEditing;
using EPiServer.Web;
using Ericsson.Core.Business.Attributes;
using Ericsson.Core.Business.EditorDescriptors;
using Ericsson.Core.Models.Interfaces;
using Ericsson.Core.Models.Media;
using Ericsson.Core.Models.Pages.Abstractions;
using Ericsson.Core.Models.Properties.ETR;
using Ericsson.Core.Models.Properties.PropertyLists.EtrReportPage;
using static Ericsson.Core.Global;
using QbankHint=Qbank.Connector.Core.Web.UIHint;

namespace Ericsson.Core.Models.Pages;

[ContentType(DisplayName = "ETR article page", GUID = "84A4B8B1-8FE7-4710-8532-011BEEF153F5",
    Description = "Specific report article template for Ericsson Technology Review",
    Order = 5,
    GroupName = TypeGroupNames.Content)]
[SiteImageUrl(StaticGraphicsFolderPath + "old-article-icon.png")]
[EricssonAvailableContent(Excludes = [])]
public class EtrReportPage : ListablePage, IHasSectionMenu, IHasAutomatedReadingTime, IShareLinksPage
{
    # region Content

    // override this prop inherited from PublicContentPage to use custom attribute
    // to verify which blocks are not allowed in tinyMce
    [CultureSpecific]
    [Display(Name = "Main content", Order = 300, GroupName = TabGroupNames.Content)]
    [ClientEditor(ClientEditingClass = "ericsson/editors/tinyMCE/EtrReport/custom-etr-tinymce")]
    [XhtmlStringNotAllowedBlockTypesForEtrArticlePage]
    public override XhtmlString MainBody { get; set; }

    # endregion

    #region Hero

    [Display(GroupName = TabGroupNames.HeroSection, Order = 10)]
    [SelectOne(SelectionFactoryType = typeof(EtrThemeSelectionFactory))]
    public virtual string ThemeColor { get; set; }

    [CultureSpecific]
    [Required]
    [UIHint("LargeTextBox")]
    [Display(GroupName = TabGroupNames.HeroSection, Order = 20)]
    public override string Heading { get; set; }

    [CultureSpecific]
    [UIHint(UIHint.Textarea)]
    [Display(GroupName = TabGroupNames.HeroSection, Order = 30)]
    public override string Preamble { get; set; }

    [CultureSpecific]
    [Display(GroupName = TabGroupNames.HeroSection, Order = 40)]
    [UIHint(QbankHint.QBankMedia)]
    public virtual ContentReference HeroImage { get; set; }

    [UIHint(MediumTextBoxEditorDescriptor.MediumTextBox)]
    [CultureSpecific]
    [Display(GroupName = TabGroupNames.HeroSection, Order = 50)]
    public virtual string HeroImageAltText { get; set; }

    [Display(Order = 55, GroupName = TabGroupNames.HeroSection)]
    [GroupingHeader]
    public override string ListHeading { get; set; }

    [GroupingHeader("Metadata area")]
    [CultureSpecific]
    [Display(GroupName = TabGroupNames.HeroSection, Order = 60)]
    public virtual string Metadata { get; set; }

    [CultureSpecific]
    [Display(GroupName = TabGroupNames.HeroSection, Order = 65)]
    [ScaffoldColumn(false)]
    public virtual PageReference MetadataLink { get; set; }

    [CultureSpecific]
    [Display(GroupName = TabGroupNames.HeroSection, Order = 70)]
    [AllowedTypes(typeof(PdfFile))]
    public virtual ContentReference PdfLink { get; set; }

    [CultureSpecific]
    [Display(GroupName = TabGroupNames.HeroSection, Order = 80)]
    [ReadOnly(true)]
    public virtual int AutomaticReadTimeEstimate { get; set; }

    [GroupingHeader("CTO area")]
    [CultureSpecific]
    [Display(GroupName = TabGroupNames.HeroSection, Order = 90)]
    [UIHint(QbankHint.QBankMedia)]
    public virtual ContentReference CtoImage { get; set; }

    [UIHint(MediumTextBoxEditorDescriptor.MediumTextBox)]
    [CultureSpecific]
    [Display(GroupName = TabGroupNames.HeroSection, Order = 100)]
    public virtual string CtoImageAltText { get; set; }

    [CultureSpecific]
    [Display(GroupName = TabGroupNames.HeroSection, Order = 110)]
    [StringLength(450)]
    public virtual string CtoHeading { get; set; }

    [CultureSpecific]
    [Display(GroupName = TabGroupNames.HeroSection, Order = 120)]
    public virtual string CtoText { get; set; }

    [CultureSpecific]
    [Display(GroupName = TabGroupNames.HeroSection, Order = 130)]
    [UIHint(UIHint.Textarea)]
    public virtual string CtoModalText { get; set; }

    #endregion

    #region References

    [Display(GroupName = TabGroupNames.Content, Order = 330)]
    [EditorDescriptor(EditorDescriptorType = typeof(CollectionEditorDescriptor<Reference>))]
    [FriendlyUrlItemList(nameof(Reference.ReferenceLink), null)]
    [ClientEditor(ClientEditingClass = "ericsson/editors/FriendlyUrlItemCollectionEditor")]
    [CultureSpecific]
    public virtual IList<Reference> References { get; set; }

    [CultureSpecific]
    [Display(GroupName = TabGroupNames.Content, Order = 340)]
    public virtual IList<AuthorBlock> Authors { get; set; }

    #endregion

    #region Content

    [CultureSpecific]
    [Display(GroupName = TabGroupNames.Content, Order = 325)]
    public virtual bool UseAnchorLink { get; set; }

    [CultureSpecific]
    [Display(GroupName = TabGroupNames.Content, Order = 327)]
    public virtual ContentArea WideContentArea { get; set; }

    #endregion

    #region hidden

    [ScaffoldColumn(false)]
    public override ContentReference ListImage { get; set; }

    [ScaffoldColumn(false)]
    [NotShowInTranslationView]
    public override string ListImageAltText { get; set; }

    #endregion

    public override void SetDefaultValues(ContentType contentType)
    {
        base.SetDefaultValues(contentType);
        ThemeColor = "blue";
    }
}
[ContentType(DisplayName = "Author block", GUID = "1812C01C-FF9D-4C0A-8AD7-79A7985CF6E6",
    Description = "Author block for ETR Report Page",
    Order = 40,
    AvailableInEditMode = false,
    GroupName = TypeGroupNames.Heros)]
public class AuthorBlock : BlockData
{
    [CultureSpecific]
    [Display(Order = 10)]
    public virtual string Heading { get; set; }

    [CultureSpecific]
    [UIHint(UIHint.Textarea)]
    [Display(Order = 20)]
    public virtual string Text { get; set; }

    [CultureSpecific]
    [Display(Order = 30)]
    [UIHint(QbankHint.QBankMedia)]
    public virtual ContentReference Image { get; set; }

    [CultureSpecific]
    [Display(Order = 40)]
    public virtual string AltText { get; set; }
}