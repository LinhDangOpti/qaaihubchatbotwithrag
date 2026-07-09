using EPiServer.Core;
using EPiServer.DataAbstraction;
using EPiServer.DataAnnotations;
using Ericsson.Core.Business.Attributes;
using Ericsson.Core.Models.Interfaces;
using Ericsson.Core.Models.Pages.Abstractions;
using Newtonsoft.Json;
using Qbank.Connector.EpiCore.DataAnnotations;
using System.ComponentModel.DataAnnotations;
using Ericsson.Core.Business.EditorDescriptors;
using static Ericsson.Core.Global;
using QbankHint = Qbank.Connector.Core.Web.UIHint;

namespace Ericsson.Core.Models.Pages
{
    [ContentType(DisplayName = "Video", GUID = "babfdbc2-7e7a-4d5f-99b4-69e7e4720cb3",
        Description = "Video showing page.",
        Order = 50,
        GroupName = TypeGroupNames.Content)]
    [SiteImageUrl(StaticGraphicsFolderPath + "video-page.jpg")]
    public class VideoPage : ListablePage, IHasMainImage, IHasQBankKalturaPicker, IHasFallbackImageAltText, IHasYoutubeMicroData, IShareLinksPage
    {
        [CultureSpecific]
        [Display(Name = "Main content", Order = 205, GroupName = TabGroupNames.Content)]
        [XhtmlStringNotAllowedBlockTypesForListPageTypes]
        public override XhtmlString MainBody { get; set; }

        [JsonIgnore]
        [UIHint(QbankHint.QBankMedia)]
        [UISetting(false)]
        [CultureSpecific]
        [Display(GroupName = TabGroupNames.Content, Order = 210, Description = "Click and select an image relevant to the topic of the page. The file name should preferable be meaningful and SEO-friendly.")]
        public virtual ContentReference MainImage { get; set; }

        [UIHint(MediumTextBoxEditorDescriptor.MediumTextBox)]
        [CultureSpecific]
        [Display(Name = "Thumbnail alt text", GroupName = TabGroupNames.Content, Order = 220, Description = "Important for screen readers and for SEO. Describe what the image is depicting and, if applicable, include target keywords of the page. Max 125 characters.")]
        public virtual string AltText { get; set; }
        
        [CultureSpecific]
        [JsonIgnore]
        [Display(Name = "Video caption", GroupName = TabGroupNames.Content, Order = 225, Description = "Text below image. Captions make your content more engaging, and it's easier for readers and SEO to understand what the image is depicting. If applicable, include target keywords of the page.")]
        public virtual string Caption { get; set; }

        // [JsonIgnore]
        [CultureSpecific]
        [UIHint("KalturaIdPicker")]
        [Display(Name = "Kaltura video id", Description = "NOTE! To display a Kaltura video, it must be approved for external use in Kaltura. ", GroupName = TabGroupNames.Content, Order = 208)]
        public virtual string VideoId { get; set; }

        [JsonIgnore]
        [UIHint(QbankHint.QBankMedia)]
        [CultureSpecific]
        [Display(Name = "QBank video / audio file", GroupName = TabGroupNames.Content, Order = 209, Description = "Click and select a video / audio file from QBank. This will override the Kaltura video ID.")]
        public virtual ContentReference QBankMediaFile { get; set; }

        [ScaffoldColumn(false)]
        [UIHint(MediumTextBoxEditorDescriptor.MediumTextBox)]
        [JsonIgnore]
        [CultureSpecific]
        [Display(Name = "YouTube video id or URL", Description = "NOTE! Youtube videos will not display for all markets.", GroupName = TabGroupNames.Content, Order = 240)]
        public virtual string YoutubeUrl { get; set; }

        [CultureSpecific]
        [Display(Name = "Is Audio", Description = "Checked if media is audio, default is video", GroupName = TabGroupNames.Content, Order = 207)]
        public virtual bool IsAudio { get; set; }
        
        #region Import Tab
        
        [Editable(false)]
        [Display(GroupName = TabGroupNames.ImportData, Order = 10)]
        public virtual string Title { get; set; }
        
        [Editable(false)]
        [Display(GroupName = TabGroupNames.ImportData, Order = 20)]
        public virtual string UploadDate { get; set; }
        
        [Editable(false)]
        [Display(GroupName = TabGroupNames.ImportData, Order = 30)]
        public virtual string Duration { get; set; }
        
        [Editable(false)]
        [Display(GroupName = TabGroupNames.ImportData, Order = 40)]
        public virtual string Description { get; set; }
        
        [Editable(false)]
        [Display(GroupName = TabGroupNames.ImportData, Order = 50)]
        public virtual string ThumbnailUrl { get; set; }
        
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

        [ScaffoldColumn(false)]
        public virtual string ImageCaption { get; set; }

        /// <summary>
        /// Gets or sets the QBank's Kaltura video id (retrieve from a video/audio file picked from QBank through QBank metadata).
        /// </summary>
        /// <value>
        /// The QBank's Kaltura video id.
        /// </value>
        [CultureSpecific]
        [ScaffoldColumn(false)]
        public virtual string QBankKalturaId { get; set; }

        /// <summary>
        /// Get and sets the Kaltura media information in JSON format.
        /// </summary>
        [CultureSpecific]
        [ScaffoldColumn(false)]
        public virtual string KalturaMediaInformation { get; set; }
        
        #endregion

        public override void SetDefaultValues(ContentType contentType)
        {
            base.SetDefaultValues(contentType);
            SearchEngineVisibility = RobotConfiguration.NoindexNofollow;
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
        
        public string GetKalturaId()
        {
            return VideoId;
        }
    }
}