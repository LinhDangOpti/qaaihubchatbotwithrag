using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using EPiBootstrapArea;
using EPiServer.Core;
using EPiServer.DataAbstraction;
using EPiServer.DataAnnotations;
using EPiServer.Shell.ObjectEditing;
using EPiServer.Web;
using Ericsson.Core.Business.Attributes;
using Ericsson.Core.Models.Interfaces;
using Ericsson.Core.Models.Properties.ImageGallery;
using static Ericsson.Core.Global;

namespace Ericsson.Core.Models.Blocks;

[ContentType(GUID = "18338306-473F-4F0A-B009-04EAC39E8629", GroupName = TypeGroupNames.Specialized)]
[SiteImageUrl(StaticGraphicsFolderPath + "big-hero-block.png")]
[ConditionalDisplayOption(nameof(GalleryType), ImageGalleryTypes.Large, "/validations/ImageGalleryBlock/invalid_display_option", ContentAreaTags.FullWidth)]
[ConditionalDisplayOption(nameof(GalleryType), ImageGalleryTypes.Small, "/validations/ImageGalleryBlock/invalid_display_option", ContentAreaTags.HalfWidth, ContentAreaTags.TwoThirdsWidth)]
public class ImageGalleryBlock : SiteBlockData, IFullWidthBlock
{
    [CultureSpecific]
    [Display(Order = 10)] 
    [ListItems(1, 50, ErrorMessage = "Slide items can have a maximum of 50 items.")]
    public virtual IList<GalleryImageItemBlock> Images { get; set; }
    
    [Searchable(false)]
    [CultureSpecific]
    [Display(Order = 10)]
    [NotShowInTranslationView]
    [SelectOne(SelectionFactoryType = typeof(ImageGalleryTypeSelectionFactory))]
    public virtual string GalleryType { get; set; }

    public override void SetDefaultValues(ContentType contentType)
    {
        base.SetDefaultValues(contentType);
        
        GalleryType = ImageGalleryTypes.Large;
    }
}


[ContentType(GUID = "BE0BF676-2BDC-47C0-84B0-A3CF4D36A0EF", AvailableInEditMode = false)]
public class GalleryImageItemBlock : SiteBlockData
{
    [CultureSpecific]
    [Display(Order = 10)]
    [UIHint(Qbank.Connector.Core.Web.UIHint.QBankMedia)]
    public virtual ContentReference Image { get; set; }

    [CultureSpecific]
    [Display(Order = 20)] 
    public virtual string AltText { get; set; }

    [CultureSpecific]
    [Display(Order = 30)]
    public virtual string Heading { get; set; }
    
    [CultureSpecific]
    [Display(Order = 40)]
    [UIHint(UIHint.Textarea)]
    public virtual string Description { get; set; }
}

