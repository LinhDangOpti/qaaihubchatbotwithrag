using System.ComponentModel.DataAnnotations;
using EPiServer;
using EPiServer.Core;
using EPiServer.DataAnnotations;
using EPiServer.Web;
using Ericsson.Core.Business.EditorDescriptors;
using Ericsson.Core.Models.Interfaces;
using static Ericsson.Core.Global;
using QbankWeb = Qbank.Connector.Core.Web;
using Ericsson.Core.Models.Properties.ContentAreaWidth;
using EPiServer.Shell.ObjectEditing;

namespace Ericsson.Core.Models.Blocks;

[ContentType(GUID = "807F3F52-1574-4066-AE56-E67E8AA3B7F7",
    Order = 30, GroupName = TypeGroupNames.Specialized)]
[SiteImageUrl(StaticGraphicsFolderPath + "carousel-hero-block.png")]
public class PromoBlock : SiteBlockData, IFullWidthBlock
{
    [UIHint("LargeTextBox")]
    [CultureSpecific]
    [Display(Order = 10)]
    public virtual string Heading { get; set; }

    [CultureSpecific]
    [Display(Order = 20)]
    [UIHint(UIHint.Textarea)]
    public virtual string Text { get; set; }
    
    [UIHint(QbankWeb.UIHint.QBankMedia)]
    [CultureSpecific]
    [Display(Order = 30)]
    public virtual ContentReference BackgroundImage { get; set; }
    
    [UIHint(MediumTextBoxEditorDescriptor.MediumTextBox)]
    [CultureSpecific]
    [Display(Order = 40)]
    public virtual string AltText { get; set; }

    [Display(Order = 50)] 
    public virtual Url ButtonLink { get; set; }

    [CultureSpecific]
    [Display(Order = 60)]
    [StringLength(35)]
    public virtual string ButtonText { get; set; }
    [CultureSpecific]
    [Display(Order = 5)]
    [SelectOne(SelectionFactoryType = typeof(ContentAreaPromoWidthSelectionFactory))]
    public virtual string PromoTextWidth { get; set; }
}