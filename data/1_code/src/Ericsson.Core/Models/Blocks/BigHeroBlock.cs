using EPiServer;
using EPiServer.Cms.Shell.Json.Internal;
using EPiServer.Core;
using EPiServer.DataAbstraction;
using EPiServer.DataAnnotations;
using EPiServer.Web;
using Ericsson.Core.Business.Attributes.PropertyMetadataAttributes.MetadataModifier;
using Ericsson.Core.Models.Interfaces;
using Newtonsoft.Json;
using Qbank.Connector.EpiCore.DataAnnotations;
using System.ComponentModel.DataAnnotations;
using EPiServer.Shell.ObjectEditing;
using Ericsson.Core.Business.Attributes;
using Ericsson.Core.Business.EditorDescriptors;
using Ericsson.Core.Models.Properties.HeroBlock;
using static Ericsson.Core.Global;
using QbankHint = Qbank.Connector.Core.Web.UIHint;

namespace Ericsson.Core.Models.Blocks
{
    [ContentType(DisplayName = "Big hero", GUID = "D6AED89A-F28A-470A-A9CE-AA335136F815", Description = " ",
        Order = 10,
        GroupName = TypeGroupNames.Heros)]
    [SiteImageUrl(StaticGraphicsFolderPath + "big-hero-block.png")]
    public class BigHeroBlock : SmallHeroBlock, IHasQBankKalturaPicker
    {
        [CultureSpecific]
        [Display(GroupName = TabGroupNames.Content, Order = 10)]
        [SelectOne(SelectionFactoryType = typeof(BigHeroStyleSelectionFactory))]
        [NotShowInTranslationView]
        public virtual string Style { get; set; }
        
        [UIHint(MediumTextBoxEditorDescriptor.MediumTextBox)]
        [TextareaStyles(TextAreaStyleConstant.MediumTextAreaStyling)]
        public override string Heading { get; set; }

        [UIHint(UIHint.Textarea)]
        [TextareaStyles(TextAreaStyleConstant.MediumTextAreaStyling)]
        public override string Preamble { get; set; }

        [JsonConverter(typeof(UrlConverter))]
        public override Url ButtonLink { get; set; }

        [JsonIgnore]
        [CultureSpecific]
        [UIHint("KalturaIdPicker")]
        [Display(Name = "Kaltura video id", Description = "The Kaltura video to be used as hero background", GroupName = TabGroupNames.Content, Order = 155)]
        public virtual string VideoEntry { get; set; }

        [JsonIgnore]
        [UIHint(QbankHint.QBankMedia)]
        [CultureSpecific]
        [Display(Name = "QBank video / audio file", GroupName = TabGroupNames.Content, Description = "Click and select a video / audio file from QBank. This will override the Kaltura video ID.", Order = 158)]
        public virtual ContentReference QBankMediaFile { get; set; }

        [CultureSpecific]
        [Display(Name = "Background image", Order = 160, GroupName = TabGroupNames.Content,
            Description = "Click and select an image relevant to the topic of the page. The file name should preferable be meaningful and SEO-friendly.")]
        [UIHint(QbankHint.QBankMedia)]
        [UISetting(false)]
        [ShowModifyMetadataForAdmin]
        public override ContentReference BackgroundImage { get; set; }

        [UIHint(MediumTextBoxEditorDescriptor.MediumTextBox)]
        [CultureSpecific]
        [Display(Name = "Image alt text", Order = 165, GroupName = TabGroupNames.Content,
            Description = "Important for screen readers and for SEO. Describe what the image is depicting and, if applicable, include target keywords of the page. Max 125 characters.")]
        [ShowModifyMetadataForAdmin]
        public override string AltText { get; set; }
        
        public override void SetDefaultValues(ContentType contentType)
        {
            base.SetDefaultValues(contentType);
            UseHeroH1 = true;
            Style = "";
        }

        public string GetKalturaId()
        {
            return VideoEntry;
        }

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
    }
}