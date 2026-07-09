using System;
using System.ComponentModel.DataAnnotations;
using EPiServer;
using EPiServer.Core;
using EPiServer.DataAbstraction;
using EPiServer.DataAnnotations;
using EPiServer.Shell.ObjectEditing;
using EPiServer.Web;
using Ericsson.Core.Business;
using Ericsson.Core.Business.Attributes;
using Ericsson.Core.Business.EditorDescriptors;
using Ericsson.Core.Models.Blocks;
using Ericsson.Core.Models.Blocks.Quote;
using Ericsson.Core.Models.Pages.Abstractions;
using Ericsson.Core.Models.Properties.ETR;
using static Ericsson.Core.Global;
using QbankHint = Qbank.Connector.Core.Web.UIHint;
using Ericsson.Core.Models.Interfaces;

namespace Ericsson.Core.Models.Pages
{
    [ContentType(DisplayName = "ETR start/volume page", GUID = "E603A466-67B7-48F7-AB05-D41D075E7843",
        Description = "",
        Order = 5,
        GroupName = TypeGroupNames.Content)]
    [SiteImageUrl(StaticGraphicsFolderPath + "old-article-icon.png")]
    [EricssonAvailableContent(Excludes = new Type[]{})]
    public class EtrStartPage : ListablePage, IShareLinksPage
    {
        # region Content
        
        // override this prop inherited from PublicContentPage to use custom attribute
        // to verify which blocks are not allowed in tinyMce
        [CultureSpecific]
        [Display(Name = "Main content", Order = 300, GroupName = TabGroupNames.Content)]
        [XhtmlStringNotAllowedBlockTypesForListPageTypes]
        public override XhtmlString MainBody { get; set; }
        
        #endregion
        
        #region Hero

        [CultureSpecific]
        [Display(GroupName = TabGroupNames.HeroSection, Order = 5)]
        [SelectOne(SelectionFactoryType = typeof(EtrThemeSelectionFactory))]
        public virtual string Theme { get; set; }

        [Required]
        [CultureSpecific]
        [Display(GroupName = TabGroupNames.HeroSection, Order = 10)]
        public override string Heading { get; set; }

        [CultureSpecific]
        [Display(GroupName = TabGroupNames.HeroSection, Order = 20)]
        public virtual string SubHeading { get; set; }

        [CultureSpecific]
        [Display(GroupName = TabGroupNames.HeroSection, Order = 30)]
        [UIHint(UIHint.Textarea)]
        public override string Preamble { get; set; }

        [Display(GroupName = TabGroupNames.HeroSection, Order = 40)]
        [UIHint(QbankHint.QBankMedia)]
        public virtual ContentReference HeroImage { get; set; }

        [Display(GroupName = TabGroupNames.HeroSection, Order = 50)]
        [UIHint(MediumTextBoxEditorDescriptor.MediumTextBox)]
        public virtual string HeroImageAltText { get; set; }
        
        [Display(Order = 55, GroupName = TabGroupNames.HeroSection)]
        [GroupingHeader]
        public override string ListHeading{get;set;}

        [CultureSpecific]
        [Display(GroupName = TabGroupNames.HeroSection, Order = 60)]
        public virtual Url CtaLink { get; set; }

        [CultureSpecific]
        [Display(GroupName = TabGroupNames.HeroSection, Order = 70)]
        [UIHint(MediumTextBoxEditorDescriptor.MediumTextBox)]
        [StringLength(35)]
        public virtual string CtaText { get; set; }

        [GroupingHeader("Featured items area")]
        [CultureSpecific]
        [Display(GroupName = TabGroupNames.HeroSection, Order = 80)]
        public virtual string HeroContentHeading { get; set; }

        [CultureSpecific]
        [Display(GroupName = TabGroupNames.HeroSection, Order = 90)]
        public virtual ContentArea HeroContentArea { get; set; }

        #endregion

        #region Content Area
        
        [CultureSpecific]
        [Display(Order = 1000, GroupName = TabGroupNames.Content)]
        public virtual string ContentHeading1 { get; set; }

        [CultureSpecific]
        [Display(Order = 2000, GroupName = TabGroupNames.Content)]
        public virtual ContentArea ContentArea1 { get; set; }
        
        [CultureSpecific]
        [Display(Order = 3000, GroupName = TabGroupNames.Content)]
        public virtual string ContentHeading2 { get; set; }

        [CultureSpecific]
        [Display(Order = 4000, GroupName = TabGroupNames.Content)]
        public virtual ContentArea ContentArea2 { get; set; }
        
        [CultureSpecific]
        [Display(Order = 5000, GroupName = TabGroupNames.Content)]
        public virtual string ContentHeading3 { get; set; }

        [CultureSpecific]
        [Display(Order = 6000, GroupName = TabGroupNames.Content)]
        public virtual ContentArea ContentArea3 { get; set; }

        #endregion

        #region Volume Page Properties

        [PropertyEditRestriction(new[] { CmsRole.CmsAdmins, CmsRole.Administrators, CmsRole.WebAdmins })]
        [CultureSpecific]
        [Display(Name = "Is ETR volume page", GroupName = TabGroupNames.Settings, Order = 10000)]
        public virtual bool IsEtrVolumePage { get; set; }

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
            Theme = "blue";
            IsEtrVolumePage = true;
        }
    }
}
