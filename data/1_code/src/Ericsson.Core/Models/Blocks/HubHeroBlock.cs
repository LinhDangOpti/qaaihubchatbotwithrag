using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using EPiServer.Core;
using EPiServer.DataAnnotations;
using EPiServer.Shell.ObjectEditing;
using EPiServer.SpecializedProperties;
using EPiServer.Web;
using Ericsson.Core.Business.Attributes;
using Ericsson.Core.Business.EditorDescriptors;
using Ericsson.Core.Models.Interfaces;
using Ericsson.Core.Models.Properties;
using Qbank.Connector.EpiCore.DataAnnotations;
using static Ericsson.Core.Global;

namespace Ericsson.Core.Models.Blocks
{
    [ContentType(GUID = "AFB614E7-6C3C-4943-86ED-FC3229B1080A",
        Order = 10,
        GroupName = TypeGroupNames.MWC)]
    [SiteImageUrl(StaticGraphicsFolderPath + "area-chart-block.png")]
    public class HubHeroBlock : SiteBlockData, IHasQBankKalturaPicker, IHeroSectionItemSelfRender
    {
        [Display(GroupName = TabGroupNames.Content, Order = 100)]
        [Required]
        [CultureSpecific]
        public virtual string EventName { get; set; }

        [Display(GroupName = TabGroupNames.Content, Order = 200)]
        [Required]
        [CultureSpecific]
        public virtual XhtmlString HeroHeading { get; set; }

        [Display(GroupName = TabGroupNames.Content, Order = 300)]
        [CultureSpecific]
        [UIHint(UIHint.Textarea)]
        public virtual string Description { get; set; }

        [Display(GroupName = TabGroupNames.Content, Order = 400)]
        [CultureSpecific]
        public virtual LinkItem FirstButton { get; set; }

        [Display(GroupName = TabGroupNames.Content, Order = 500)]
        [CultureSpecific]
        public virtual LinkItem SecondButton { get; set; }

        [CultureSpecific]
        [Display(Order = 600, GroupName = TabGroupNames.Content)]
        [UIHint(Qbank.Connector.Core.Web.UIHint.QBankMedia)]
        [UISetting(false)]
        public virtual ContentReference BackgroundImage { get; set; }

        [UIHint(MediumTextBoxEditorDescriptor.MediumTextBox)]
        [CultureSpecific]
        [Display(Order = 700, GroupName = TabGroupNames.Content)]
        public virtual string AltText { get; set; }

        [JsonIgnore]
        [CultureSpecific]
        [UIHint("KalturaIdPicker")]
        [Display(GroupName = TabGroupNames.Content, Order = 800)]
        public virtual string VideoEntry { get; set; }

        [JsonIgnore]
        [UIHint(Qbank.Connector.Core.Web.UIHint.QBankMedia)]
        [CultureSpecific]
        [Display(GroupName = TabGroupNames.Content, Order = 900)]
        public virtual ContentReference QBankMediaFile { get; set; }
        
        [CultureSpecific]
        [Display(GroupName = TabGroupNames.Content, Order = 1000)]
        [SelectOne(SelectionFactoryType = typeof(AlignCssClassSelectionFactory))]
        [NotShowInTranslationView]
        public virtual string Style { get; set; }
        
        [CultureSpecific]
        [Display(GroupName = TabGroupNames.Content, Order = 1200)]
        [NotShowInTranslationView]
        public virtual bool EnableBackgroundHoverEffect { get; set; }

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

        public string GetKalturaId()
        {
            return VideoEntry;
        }
    }
}