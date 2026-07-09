using EPiBootstrapArea;
using EPiServer.Core;
using EPiServer.DataAbstraction;
using EPiServer.DataAnnotations;
using EPiServer.Shell.ObjectEditing;
using Ericsson.Core.Business.EditorDescriptors;
using Ericsson.Core.Models.Pages.Abstractions;
using Ericsson.Core.Models.Properties.ContentAreaTheme;
using Ericsson.Core.Models.Properties.ContentAreaWidth;
using System.ComponentModel.DataAnnotations;
using Ericsson.Core.Helpers;
using Ericsson.Core.Models.Interfaces;
using UIHint = Qbank.Connector.Core.Web.UIHint;
using static Ericsson.Core.Global;

namespace Ericsson.Core.Models.Pages
{
    [ContentType(GUID = "83540953-C769-4AAA-B47A-63523253A561", Order = 50, GroupName = TypeGroupNames.MWC)]
    [SiteImageUrl(StaticGraphicsFolderPath + "old-article-icon.png")]
    [DefaultDisplayOption(ContentAreaTags.OneThirdWidth)]
    public class SpeakerPage : MwcBasePage, IShareLinksPage
    {
        [ScaffoldColumn(false)]
        public override string Heading { get; set; }
        
        [ScaffoldColumn(false)]
        public override string Preamble { get; set; }
        
        [CultureSpecific]
        [Display(Order = 100)]
        public virtual string EventName { get; set; }
        
        [CultureSpecific]
        [Display(Order = 110)]
        public virtual XhtmlString SpeakerName { get; set; }

        [CultureSpecific]
        [Display(Order = 120)]
        public virtual string Title { get; set; }
        
        [UIHint(UIHint.QBankMedia)]
        [Display(Order = 130)]
        [Required]
        public virtual ContentReference Image { get; set; }
        
        [Display(Order = 140)]
        [UIHint(MediumTextBoxEditorDescriptor.MediumTextBox)]
        public virtual string ImageAltText { get; set; }

        [CultureSpecific]
        [Display(Order = 150)]
        public override XhtmlString MainBody { get; set; }
        
        [UIHint(UIHint.QBankMedia)]
        [Display(Order = 160)]
        public virtual ContentReference BiographyBackgroundImage { get; set; }
        
        [Display(Order = 170)]
        public virtual bool SpeakerListStaggered { get; set; }
        
        [Display(Order = 180)]
        public virtual PageReference ViewAllSpeakers { get; set; }
        
        [Display(Order = 190)]
        public virtual PageReference ViewAllSessions { get; set; }
        
        [Searchable(false)]
        [CultureSpecific]
        [Display(GroupName = TabGroupNames.Content, Order = 200)]
        [SelectOne(SelectionFactoryType = typeof(ContentAreaThemeSelectionFactory))]
        public virtual string ContentAreaBackgroundColor { get; set; }
        
        [Searchable(false)]
        [CultureSpecific]
        [Display(GroupName = TabGroupNames.Content, Order = 210)]
        [SelectOne(SelectionFactoryType = typeof(ContentAreaWidthSelectionFactory))]
        public virtual string ContentAreaWidth { get; set; }
        
        [Display(Order = 220)]
        public virtual bool ContentAreaStaggered { get; set; }

        [Display(Order = 230)]
        public virtual ContentArea ContentArea { get; set; }

        [Searchable(false)]
        [CultureSpecific]
        [Display(GroupName = TabGroupNames.Content, Order = 240)]
        [SelectOne(SelectionFactoryType = typeof(ContentAreaThemeSelectionFactory))]
        public virtual string ContentArea2BackgroundColor { get; set; }

        [Searchable(false)]
        [CultureSpecific]
        [Display(GroupName = TabGroupNames.Content, Order = 250)]
        [SelectOne(SelectionFactoryType = typeof(ContentAreaWidthSelectionFactory))]
        public virtual string ContentArea2Width { get; set; }
        
        [Display(Order = 260)]
        public virtual bool ContentArea2Staggered { get; set; }

        [Display(Order = 270)]
        public virtual ContentArea ContentArea2 { get; set; }

        public override void SetDefaultValues(ContentType contentType)
        {
            ContentAreaBackgroundColor = Theme.BgWhite;
            ContentAreaWidth = ContentAreaWidthConstant.WideValue;
            ContentArea2BackgroundColor = Theme.BgWhite;
            ContentArea2Width = ContentAreaWidthConstant.WideValue;
            base.SetDefaultValues(contentType);
        }

        public string GetShortAbout()
        {
            if (MainBody == null || MainBody.IsEmpty)
            {
                return string.Empty;
            }
            return MainBody.GetWordsUpToLength(100);
        }
    }
}