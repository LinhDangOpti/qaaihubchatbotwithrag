using EPiServer;
using EPiServer.Core;
using EPiServer.DataAbstraction;
using EPiServer.DataAnnotations;
using EPiServer.Web;
using Ericsson.Core.Business.Attributes;
using Ericsson.Core.Business.EditorDescriptors;
using Ericsson.Core.Models.Blocks;
using Ericsson.Core.Models.Interfaces;
using Ericsson.Core.Models.Pages.Abstractions;
using Newtonsoft.Json;
using Qbank.Connector.EpiCore.DataAnnotations;
using System;
using System.ComponentModel.DataAnnotations;
using System.Globalization;
using EPiServer.Shell.ObjectEditing;
using Ericsson.Core.Factories;
using Ericsson.Core.PropertyDefinitions;
using static Ericsson.Core.Global;
using QbankHint = Qbank.Connector.Core.Web.UIHint;

namespace Ericsson.Core.Models.Pages
{
    [ContentType(DisplayName = "Event", GUID = "4a0ad00c-d19c-4339-ae38-92dbc3befb4a",
        Description = "Used as a landing page for an event.",
        Order = 20,
        GroupName = TypeGroupNames.Content)]
    [SiteImageUrl(StaticGraphicsFolderPath + "default-icon.png")]
    public class EventPage : AuthorRelatedPage, IHasMainImage, IHasHeroSection, IHasFallbackImageAltText, IShareLinksPage
    {
        #region Content Tab

        [CultureSpecific]
        [Display(Name = "Hero", Description = "The page hero section.", GroupName = TabGroupNames.HeroSection, Order = 10)]
        [AllowedTypes(typeof(SmallHeroBlock), RestrictedTypes = new Type[] { typeof(BigHeroBlock) })]
        [UIHint(NoDisplayOptionContentAreaEditorDescriptor.UiHint)]
        public virtual ContentArea HeroSection { get; set; }

        [Display(Name = "Event start time", Order = 110, GroupName = TabGroupNames.Content)]
        [UIHint("DateTimePicker")]
        public virtual string EventStartTime { get; set; }

        [Display(Name = "Event end time", Order = 120, GroupName = TabGroupNames.Content)]
        [UIHint("DateTimePicker")]
        public virtual string EventEndTime { get; set; }

        [SelectOne(SelectionFactoryType = typeof(TimezoneSelectionFactory))]
        [Display(Name = "Time zone", Order = 130, GroupName = TabGroupNames.Content, Description = "Enter time zone in free text, e.g. CEST, PDT. The system will not recalculate the time for different time zones. If left blank, 'Local time' will display on frontend.")]
        public virtual string TimeZone { get; set; }

        [CultureSpecific]
        [Display(Name = "Main body", Order = 290, GroupName = TabGroupNames.Content)]
        [XhtmlStringNotAllowedBlockTypesForListPageTypes]
        public override XhtmlString MainBody { get; set; }

        [CultureSpecific]
        [JsonIgnore]
        [Display(Name = "Main image", Order = 300, GroupName = TabGroupNames.Content,
            Description = "Click and select an image relevant to the topic of the page. The file name should preferable be meaningful and SEO-friendly.")]
        [UIHint(QbankHint.QBankMedia)]
        [UISetting(false)]
        public virtual ContentReference MainImage { get; set; }

        [UIHint(MediumTextBoxEditorDescriptor.MediumTextBox)]
        [CultureSpecific]
        [Display(Name = "Alt text", Description = "Important for screen readers and for SEO. Describe what the image is depicting and, if applicable, include target keywords of the page. Max 125 characters.", Order = 305, GroupName = TabGroupNames.Content)]
        public virtual string AltText { get; set; }
        
        [CultureSpecific]
        [JsonIgnore]
        [Display(Name = "Image caption", Order = 309, GroupName = TabGroupNames.Content,
            Description = "Text below image. Captions make your content more engaging, and it's easier for readers and SEO to understand what the image is depicting. If applicable, include target keywords of the page.")]
        [GroupingFooter]
        public virtual string ImageCaption { get; set; }

        [CultureSpecific]
        [Display(Name = "Event location", Order = 416, GroupName = TabGroupNames.Content)]
        [UIHint(UIHint.Textarea)]
        public virtual string EventLocation { get; set; }

        [CultureSpecific]
        [JsonIgnore]
        [Display(Name = "Digital event", Order = 418, GroupName = TabGroupNames.Content)]
        public virtual bool IsWebinar { get; set; }

        [CultureSpecific]
        [JsonIgnore]
        [Display(Name = "Button link", Order = 422, GroupName = TabGroupNames.Content)]
        [BackingType(typeof(PropertyLongUrl))]
        public virtual Url RegisterLink { get; set; }

        [UIHint(MediumTextBoxEditorDescriptor.MediumTextBox)]
        [CultureSpecific]
        [JsonIgnore]
        [Display(Order = 425, GroupName = TabGroupNames.Content)]
        [StringLength(35)]
        public virtual string RegisterButtonText { get; set; }
        
        [CultureSpecific]
        [Display(Name = "Content area heading 1", Description = "Subheading for the block(s) in the area.", Order = 500, GroupName = TabGroupNames.Content)]
        public virtual string ContentAreaHeading1 { get; set; }

        [CultureSpecific]
        [Display(Name = "Content area 1", Description = "Area for blocks. Allows unlimited number of blocks, but only certain block types.", Order = 510, GroupName = TabGroupNames.Content)]
        public virtual ContentArea ContentArea1 { get; set; }
        
        [CultureSpecific]
        [Display(Order = 520, GroupName = TabGroupNames.Content)]
        public virtual string ContentAreaHeading2 { get; set; }

        [CultureSpecific]
        [Display(Order = 530, GroupName = TabGroupNames.Content)]
        public virtual ContentArea ContentArea2 { get; set; }
        
        [CultureSpecific]
        [Display(Order = 540, GroupName = TabGroupNames.Content)]
        public virtual string ContentAreaHeading3 { get; set; }

        [CultureSpecific]
        [Display(Order = 550, GroupName = TabGroupNames.Content)]
        public virtual ContentArea ContentArea3 { get; set; }

        #endregion

        #region hidden properties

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

        [ScaffoldColumn(false)]
        public DateTime ConvertedEventStartTime
        {
            get
            {
                if (!string.IsNullOrEmpty(EventStartTime))
                {
                    if (DateTime.TryParse(EventStartTime, CultureInfo.InvariantCulture, DateTimeStyles.None, out var startTime))
                    {
                        return startTime;
                    }
                }

                return DateTime.MinValue;
            }
        }

        [ScaffoldColumn(false)]
        public DateTime ConvertedEventEndTime
        {
            get
            {
                if (!string.IsNullOrEmpty(EventEndTime))
                {
                    if (DateTime.TryParse(EventEndTime, CultureInfo.InvariantCulture, DateTimeStyles.None, out var endTime))
                    {
                        return endTime;
                    }
                }

                return DateTime.MinValue;
            }
        }

        public override void SetDefaultValues(ContentType contentType)
        {
            base.SetDefaultValues(contentType);

            // Set Display in navigation to true
            VisibleInMenu = true;
        }

        public ContentReference GetImageNeedsAltTextReference()
        {
            return this.MainImage;
        }

        public bool NeedsFallbackAltText()
        {
            return !ContentReference.IsNullOrEmpty(this.GetImageNeedsAltTextReference()) && string.IsNullOrWhiteSpace(this.AltText);
        }

        public void SetFallbackImageAltText(string altText)
        {
            this.AltText = altText;
        }
    }
}