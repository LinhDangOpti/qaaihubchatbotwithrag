using EPiServer;
using EPiServer.Cms.Shell.Json.Internal;
using EPiServer.Core;
using EPiServer.DataAbstraction;
using EPiServer.DataAnnotations;
using EPiServer.Shell.ObjectEditing;
using EPiServer.Web;
using Ericsson.Core.Business.Attributes;
using Ericsson.Core.Models.Properties.BackgroundColor;
using Ericsson.Core.Models.Properties.PropertyLists.TeaserTiles;
using Newtonsoft.Json;
using Qbank.Connector.EpiCore.DataAnnotations;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Ericsson.Core.Business.EditorDescriptors;
using Ericsson.Core.Models.Interfaces;
using static Ericsson.Core.Global;
using QbankHint = Qbank.Connector.Core.Web.UIHint;

namespace Ericsson.Core.Models.Blocks
{

    [ContentType(DisplayName = "Tile teaser", GUID = "D0D21556-22C0-4704-87F3-43F07AAD1BFE",
        Description = "Used for adding 2-4 tiles with text, images and link. Can be used for e.g. navigation to sub pages.",
        Order = 40,
        GroupName = TypeGroupNames.Teasers)]
    [SiteImageUrl(StaticGraphicsFolderPath + "tile-teaser-block.png")]
    public class TileTeasersBlock : SiteBlockData, IFullWidthBlock
    {
        #region Tile 1

        [GroupingHeader("Tile 1")]
        [UIHint("LargeTextBox")]
        [CultureSpecific]
        [Display(Name = "Heading", GroupName = TabGroupNames.Content, Order = 100)]
        public virtual string Headline { get; set; }

        [JsonIgnore]
        [Searchable(false)]
        [CultureSpecific]
        [Display(Name = "Background color", GroupName = TabGroupNames.Content, Order = 200)]
        [UIHint(BackgroundColorEditorDescriptor.UIHint.BackgroundColor_DarkLight)]
        public virtual string BackgroundColor { get; set; }

        [CultureSpecific]
        [Display(Name = "Text", GroupName = TabGroupNames.Content, Order = 300)]
        [UIHint(UIHint.Textarea)]
        public virtual string Text { get; set; }

        [UIHint(MediumTextBoxEditorDescriptor.MediumTextBox)]
        [CultureSpecific]
        [Display(Name = "Link", GroupName = TabGroupNames.Content, Order = 400)]
        public virtual Url Link { get; set; }

        [UIHint(MediumTextBoxEditorDescriptor.MediumTextBox)]
        [CultureSpecific]
        [Display(GroupName = TabGroupNames.Content, Order = 500)]
        [StringLength(35)]
        public virtual string LinkText { get; set; }

        [CultureSpecific]
        [EditorDescriptor(EditorDescriptorType = typeof(TeaserTileEditorDescriptor))]
        [FriendlyUrlItemList(nameof(TeaserImageTile.Link), null)]
        [ClientEditor(ClientEditingClass = "ericsson/editors/FriendlyUrlItemCollectionEditor")]
        [Display(GroupName = TabGroupNames.Content, Order = 510)]
        public virtual IList<TeaserImageTile> ImageTiles { get; set; }
        #endregion

        #region Tile 2

        [GroupingHeader("Tile 2")]

        [UIHint("LargeTextBox")]
        [CultureSpecific]
        [Display(Name = "Heading", Order = 550)]
        [Editable(false)]
        public virtual string Tile2Headline { get; set; }

        [CultureSpecific]
        [Display(Name = "Background image", Order = 600,
            Description = "Click and select an image relevant to the topic of the page. The file name should preferable be meaningful and SEO-friendly.")]
        [UIHint(QbankHint.QBankMedia)]
        [UISetting(false)]
        [Editable(false)]
        public virtual ContentReference Tile2Image { get; set; }

        [UIHint("LargeTextBox")]
        [CultureSpecific]
        [Display(Name = "Image alt text", Order = 650, GroupName = TabGroupNames.Content,
            Description = "Important for screen readers and for SEO. Describe what the image is depicting and, if applicable, include target keywords of the page. Max 125 characters.")]
        [Editable(false)]
        public virtual string Tile2AltText { get; set; }

        [UIHint(MediumTextBoxEditorDescriptor.MediumTextBox)]
        [CultureSpecific]
        [JsonConverter(typeof(UrlConverter))]
        [Display(Name = "Link", Order = 800)]
        [Editable(false)]
        public virtual Url Tile2Link { get; set; }

        #endregion

        #region Tile 3

        [GroupingHeader("Tile 3")]
        [UIHint("LargeTextBox")]
        [CultureSpecific]
        [Display(Name = "Heading", Order = 950)]
        [Editable(false)]
        public virtual string Tile3Headline { get; set; }

        [CultureSpecific]
        [Display(Name = "Background image", Order = 1000,
            Description = "Click and select an image relevant to the topic of the page. The file name should preferable be meaningful and SEO-friendly.")]
        [UIHint(QbankHint.QBankMedia)]
        [UISetting(false)]
        [Editable(false)]
        public virtual ContentReference Tile3Image { get; set; }

        [UIHint("LargeTextBox")]
        [CultureSpecific]
        [Display(Name = "Image alt text", Order = 1050, GroupName = TabGroupNames.Content,
            Description = "Important for screen readers and for SEO. Describe what the image is depicting and, if applicable, include target keywords of the page. Max 125 characters.")]
        [Editable(false)]
        public virtual string Tile3AltText { get; set; }

        [UIHint(MediumTextBoxEditorDescriptor.MediumTextBox)]
        [CultureSpecific]
        [JsonConverter(typeof(UrlConverter))]
        [Display(Name = "Link", Order = 1200)]
        [Editable(false)]
        public virtual Url Tile3Link { get; set; }

        #endregion

        #region Tile 4

        [GroupingHeader("Tile 4")]
        [UIHint("LargeTextBox")]
        [CultureSpecific]
        [Display(Name = "Heading", Order = 1350)]
        [Editable(false)]
        public virtual string Tile4Headline { get; set; }

        [CultureSpecific]
        [Display(Name = "Background image", Order = 1400,
            Description = "Click and select an image relevant to the topic of the page. The file name should preferable be meaningful and SEO-friendly.")]
        [UIHint(QbankHint.QBankMedia)]
        [UISetting(false)]
        [Editable(false)]
        public virtual ContentReference Tile4Image { get; set; }

        [UIHint("LargeTextBox")]
        [CultureSpecific]
        [Display(Name = "Image alt text", Order = 1450, GroupName = TabGroupNames.Content,
            Description = "Important for screen readers and for SEO. Describe what the image is depicting and, if applicable, include target keywords of the page. Max 125 characters.")]
        [Editable(false)]
        public virtual string Tile4AltText { get; set; }

        [UIHint(MediumTextBoxEditorDescriptor.MediumTextBox)]
        [CultureSpecific]
        [JsonConverter(typeof(UrlConverter))]
        [Display(Name = "Link", Order = 1600)]
        [Editable(false)]
        public virtual Url Tile4Link { get; set; }

        #endregion
        
        public override void SetDefaultValues(ContentType contentType)
        {
            base.SetDefaultValues(contentType);
            BackgroundColor = "dark-grey";
        }
    }
}