using DocumentFormat.OpenXml.Office2010.Excel;
using EPiServer.Core;
using EPiServer.DataAnnotations;
using EPiServer.Framework.Localization;
using EPiServer.Web;
using Ericsson.Core.Business.Attributes;
using Ericsson.Core.Models.Interfaces;
using Newtonsoft.Json;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using static Ericsson.Core.Global;
namespace Ericsson.Core.Models.Blocks
{
    [ContentType(GUID = "20427CE8-D05A-4190-AA72-0750F15EB6CC",
        Order = 150,
        GroupName = Global.TypeGroupNames.Content)]
    [SiteImageUrl(StaticGraphicsFolderPath + "text-with-image.png")]
    [AllowedBlocksInTinyMce]
    public class TextWithIconBlock : SiteBlockData, IFullWidthBlock
    {
        [NullableListItem(2, 6, false, PropertyName = "Items")]
        [Required]
        public virtual IList<TextWithIconBlockItem> Items { get; set; }
    }

    [ContentType(
        GUID = "46C1DFD0-C285-439A-9146-4882141C4D3F",
        AvailableInEditMode = false)]
    public class TextWithIconBlockItem : BlockData, IHasMainImage, IHasFallbackImageAltText
    {
        public virtual string Heading { get; set; }
        
        [UIHint(UIHint.Textarea)]
        public virtual string Text { get; set; }
        
        [UIHint(Qbank.Connector.Core.Web.UIHint.QBankMedia)]
        [Required]
        public virtual ContentReference MainImage { get; set; }
        public virtual string AltText { get; set; }
        
        [Ignore]
        public virtual string ImageCaption { get; set; }
        public bool NeedsFallbackAltText()
        {
            return string.IsNullOrWhiteSpace(AltText);
        }
        public ContentReference GetImageNeedsAltTextReference()
        {
            return MainImage;
        }
        public void SetFallbackImageAltText(string altText)
        {
            if (NeedsFallbackAltText())
            {
                AltText = altText;
            }
        }
    }
}