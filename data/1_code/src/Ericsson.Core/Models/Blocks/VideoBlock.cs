using EPiServer.Core;
using EPiServer.DataAnnotations;
using Ericsson.Core.Models.Interfaces;
using Newtonsoft.Json;
using Qbank.Connector.EpiCore.DataAnnotations;
using System.ComponentModel.DataAnnotations;
using Ericsson.Core.Business.Attributes;
using Ericsson.Core.Business.EditorDescriptors;
using static Ericsson.Core.Global;
using QbankHint = Qbank.Connector.Core.Web.UIHint;

namespace Ericsson.Core.Models.Blocks
{
    public abstract class VideoBlock : SiteBlockData, IAllowedInXhtmlString, IHasQBankKalturaPicker, IHasFallbackImageAltText, IYoutubeVideo
    {
        #region Content Tab

        [CultureSpecific]
        [Display(Name = "Media is audio", Description = "Select if block should be used for audio, default is unselect (video). Note! No image will display, if audio is selected.", GroupName = TabGroupNames.Content, Order = 5)]
        public virtual bool IsAudio { get; set; }

        [CultureSpecific]
        [Display(Name = "Video", Description = "The video Id or URL", GroupName = TabGroupNames.Content, Order = 10)]
        public abstract string VideoEntry { get; set; }

        [JsonIgnore]
        [UIHint(QbankHint.QBankMedia)]
        [CultureSpecific]
        [Display(Name = "QBank video / audio file", GroupName = TabGroupNames.Content, Description = "Click and select a video / audio file from QBank. This will override the Kaltura video ID.", Order = 15)]
        public virtual ContentReference QBankMediaFile { get; set; }

        [CultureSpecific]
        [JsonIgnore]
        [UIHint(QbankHint.QBankMedia)]
        [UISetting(false)]
        [Display(Name = "Thumbnail", Description = "Click and select an image relevant to the topic of the page. The file name should preferable be meaningful and SEO-friendly.", GroupName = TabGroupNames.Content, Order = 20)]
        public virtual ContentReference ThumbnailImage { get; set; }

        [UIHint(MediumTextBoxEditorDescriptor.MediumTextBox)]
        [CultureSpecific]
        [Display(Name = "Thumbnail alt text", Description = "Important for screen readers and for SEO. Describe what the image is depicting and, if applicable, include target keywords of the page. Max 125 characters.", GroupName = TabGroupNames.Content, Order = 35)]
        public virtual string AltText { get; set; }
        
        [CultureSpecific]
        [JsonIgnore]
        [Display(Name = "Caption text", Description = "Text below image. Captions make your content more engaging, and it's easier for readers and SEO to understand what the image is depicting. If applicable, include target keywords of the page.", GroupName = TabGroupNames.Content, Order = 40)]
        public virtual string VideoCaption { get; set; }

        #endregion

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

        #region hidden Properties

        // NOTE: this is just used for data migrating
        [CultureSpecific]
        [Editable(false)]
        [ScaffoldColumn(false)]
        public virtual ContentReference OldVideo { get; set; }

        /// <summary>
        /// Gets or sets the QBank's Kaltura video id (retrieve from a video/audio file picked from QBank through QBank metadata).
        /// </summary>
        /// <value>
        /// The QBank's Kaltura video id.
        /// </value>
        [CultureSpecific]
        [ScaffoldColumn(false)]
        [NotShowInTranslationView]
        public virtual string QBankKalturaId { get; set; }
        
        /// <summary>
        /// Get and sets the Kaltura media information in JSON format.
        /// </summary>
        [CultureSpecific]
        [ScaffoldColumn(false)]
        [NotShowInTranslationView]
        public virtual string KalturaMediaInformation { get; set; }
        
        #endregion

        public ContentReference GetImageNeedsAltTextReference()
        {
            return this.ThumbnailImage;
        }

        public void SetFallbackImageAltText(string altText)
        {
            if (this.NeedsFallbackAltText())
            {
                this.AltText = altText;
            }
        }

        public bool NeedsFallbackAltText()
        {
            return string.IsNullOrWhiteSpace(this.AltText);
        }

        public virtual string GetKalturaId()
        {
            return VideoEntry;
        }
    }
}