using EPiServer.Core;
using EPiServer.DataAbstraction;
using EPiServer.DataAnnotations;
using Ericsson.Core.Models.Interfaces;
using Newtonsoft.Json;
using Qbank.Connector.EpiCore.DataAnnotations;
using System.ComponentModel.DataAnnotations;
using Ericsson.Core.Business.Attributes;
using Ericsson.Core.Business.EditorDescriptors;
using static Ericsson.Core.Global;
using QbankWeb = Qbank.Connector.Core.Web;

namespace Ericsson.Core.Models.Blocks
{
    public abstract class BasePlacementVideoBlock : SiteBlockData, IHasQBankKalturaPicker, IHasFallbackImageAltText, IYoutubeVideo
    {
        [UIHint("LargeTextBox")]
        [CultureSpecific]
        [Display(Name = "Heading", Order = 100, GroupName = TabGroupNames.Content)]
        public virtual string Heading { get; set; }

        [CultureSpecific]
        [Display(Order = 110, GroupName = TabGroupNames.Content)]
        public virtual XhtmlString MainBody { get; set; }

        [JsonIgnore]
        [CultureSpecific]
        [Display(Name = "Video", Description = "The video Id or URL", Order = 120, GroupName = TabGroupNames.Content)]
        public abstract string VideoEntry { get; set; }

        [JsonIgnore]
        [UIHint(QbankWeb.UIHint.QBankMedia)]
        [CultureSpecific]
        [Display(Name = "QBank video / audio file", GroupName = TabGroupNames.Content, Order = 125, Description = "Click and select a video / audio file from QBank. This will override the Kaltura video ID.")]
        public virtual ContentReference QBankMediaFile { get; set; }

        [CultureSpecific]
        [JsonIgnore]
        [UIHint(QbankWeb.UIHint.QBankMedia)]
        [UISetting(false)]
        [Display(Name = "Main image", Order = 130, GroupName = TabGroupNames.Content,
            Description = "Click and select an image relevant to the topic of the page. The file name should preferable be meaningful and SEO-friendly.")]
        public virtual ContentReference ThumbnailImage { get; set; }

        [UIHint(MediumTextBoxEditorDescriptor.MediumTextBox)]
        [CultureSpecific]
        [Display(Name = "Image alt text", Order = 140, GroupName = TabGroupNames.Content,
            Description = "Important for screen readers and for SEO. Describe what the image is depicting and, if applicable, include target keywords of the page. Max 125 characters.")]
        public virtual string AltText { get; set; }

        [JsonIgnore]
        [Searchable(false)]
        [CultureSpecific]
        [UIHint("MediaPlacement")]
        [Display(Name = "Media placement", Order = 150, GroupName = TabGroupNames.Content,
            Description = "'Top' placement will be used, if no media is added.")]
        [NotShowInTranslationView]
        public virtual string VideoPlacement { get; set; }
        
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

        #region Hidden properties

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

        public override void SetDefaultValues(ContentType contentType)
        {
            base.SetDefaultValues(contentType);
            VideoPlacement = "top";
        }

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

        public string GetKalturaId()
        {
            return VideoEntry;
        }
    }
}