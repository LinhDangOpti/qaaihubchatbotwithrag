using System.ComponentModel.DataAnnotations;
using EPiServer.Core;
using EPiServer.DataAnnotations;
using EPiServer.SpecializedProperties;
using EPiServer.Web;

namespace Ericsson.Core.Models.Blocks;

[ContentType(DisplayName = "Curtain item detail block", GUID = "B4478906-DC6E-4348-8E59-79027588A750",
    Description = "",
    Order = 40,
    GroupName = Global.TypeGroupNames.Content, AvailableInEditMode = false)]
public class CurtainItemDetailBlock : SiteBlockData
{
    [Required(AllowEmptyStrings = true)]
    [CultureSpecific]
    [Display(Order = 100)]
    public virtual string Heading { get; set; }

    [CultureSpecific]
    [Display(Order = 200)]
    public virtual string SubHeading { get; set; }

    [UIHint(UIHint.Textarea)]
    [CultureSpecific]
    [Display(Order = 300)]
    public virtual string Preamble { get; set; }

    [Required(AllowEmptyStrings = true)]
    [CultureSpecific]
    [Display(Order = 400)]
    public virtual LinkItem Link { get; set; }

    [Required]
    [UIHint(Qbank.Connector.Core.Web.UIHint.QBankMedia)]
    [CultureSpecific]
    [Display(Order = 500)]
    public virtual ContentReference Image { get; set; }

    [CultureSpecific]
    [Display(Order = 600)]
    [Required]
    public virtual string ImageAltText { get; set; }

}