using EPiBootstrapArea;
using EPiServer;
using EPiServer.Core;
using EPiServer.DataAbstraction;
using EPiServer.DataAnnotations;
using Ericsson.Core.Models.Interfaces;
using Newtonsoft.Json;
using Qbank.Connector.EpiCore.DataAnnotations;
using System.ComponentModel.DataAnnotations;
using EPiServer.Shell.ObjectEditing;
using Ericsson.Core.Business.Attributes;
using Ericsson.Core.Business.EditorDescriptors;
using Ericsson.Core.Factories;
using Ericsson.Core.PropertyDefinitions;
using static Ericsson.Core.Global;
using QbankWeb = Qbank.Connector.Core.Web;

namespace Ericsson.Core.Models.Blocks
{
    [ContentType(DisplayName = "Teaser editorial", GUID = "555EB453-02B5-4AF5-9213-42578AF2E0D6", Description = " ",
        Order = 20,
        GroupName = TypeGroupNames.Teasers)]
    [SiteImageUrl(StaticGraphicsFolderPath + "text-with-image.png")]
    [DefaultDisplayOption(ContentAreaTags.HalfWidth)]
    [DefaultDisplayOptionForTag(RenderingTags.FeaturedTemplate, ContentAreaTags.HalfWidth)]
    public class TeaserEditorialWithVideoBlock : StyleBlockData, IAllowedInXhtmlString, IHasQBankKalturaPicker, IHasFallbackImageAltText, IHasYoutubeMicroData
    {
        [CultureSpecific]
        [SelectOne(SelectionFactoryType = typeof(TeaserEditorialBackgroundColorSelectionFactory))]
        [Display(Order = 50)]
        public virtual string BackgroundColor { get; set; }
     
        [UIHint("LargeTextBox")]
        [CultureSpecific]
        [Display(Name = "Heading", Order = 100, GroupName = TabGroupNames.Content)]
        public virtual string Heading { get; set; }

        [CultureSpecific]
        [Display(Name = "Main body", Order = 200, GroupName = TabGroupNames.Content)]
        public virtual XhtmlString MainBody { get; set; }

        [UIHint("KalturaIdPicker")]
        [CultureSpecific]
        [Display(Name = "Kaltura video id", Order = 300, GroupName = TabGroupNames.Content)]
        public virtual string Video { get; set; }

        [JsonIgnore]
        [UIHint(QbankWeb.UIHint.QBankMedia)]
        [CultureSpecific]
        [Display(Name = "QBank video / audio file", Order = 350, GroupName = TabGroupNames.Content, Description = "Click and select a video / audio file from QBank. This will override the Kaltura video ID.")]
        public virtual ContentReference QBankMediaFile { get; set; }

        [CultureSpecific]
        [JsonIgnore]
        [UIHint(QbankWeb.UIHint.QBankMedia)]
        [UISetting(false)]
        [Display(Name = "Main image", Order = 400, GroupName = TabGroupNames.Content,
            Description = "Click and select an image relevant to the topic of the page. The file name should preferable be meaningful and SEO-friendly.")]
        public virtual ContentReference ThumbnailImage { get; set; }

        [UIHint(MediumTextBoxEditorDescriptor.MediumTextBox)]
        [CultureSpecific]
        [Display(Name = "Image alt text", Order = 450, GroupName = TabGroupNames.Content,
            Description = "Important for screen readers and for SEO. Describe what the image is depicting and, if applicable, include target keywords of the page. Max 125 characters.")]
        public virtual string AltText { get; set; }

        [JsonIgnore]
        [Searchable(false)]
        [CultureSpecific]
        [UIHint("MediaPlacement")]
        [Display(Name = "Media placement", GroupName = TabGroupNames.Content, Order = 500,
            Description = "'Top' placement will be used, if no media is added.")]
        [NotShowInTranslationView]
        public virtual string MediaPlacement { get; set; }

        [UIHint(MediumTextBoxEditorDescriptor.MediumTextBox)]
        [CultureSpecific]
        [BackingType(typeof(PropertyLongUrl))]
        [Display(Name = "Link", Order = 600, Description = "Fetch internal page/media or add email address/URL for a link.", GroupName = TabGroupNames.Content)]
        public virtual Url Link { get; set; }

        [UIHint(MediumTextBoxEditorDescriptor.MediumTextBox)]
        [CultureSpecific]
        [Display(Order = 700, GroupName = TabGroupNames.Content)]
        [StringLength(35)]
        public virtual string LinkTitle { get; set; }

        [CultureSpecific]
        [Display(Name = "Show teaser as button", Order = 800, GroupName = TabGroupNames.Content)]
        public virtual bool ShowTeaserAsButton { get; set; }

        public override void SetDefaultValues(ContentType contentType)
        {
            base.SetDefaultValues(contentType);
            MediaPlacement = "top";
        }
        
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
        
        public string GetKalturaId()
        {
            return Video;
        }
    }
}