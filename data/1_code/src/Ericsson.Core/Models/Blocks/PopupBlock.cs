using EPiServer.DataAnnotations;
using System.ComponentModel.DataAnnotations;
using EPiServer;
using EPiServer.Web;
using Ericsson.Core.Business.EditorDescriptors;
using static Ericsson.Core.Global;

namespace Ericsson.Core.Models.Blocks;

[ContentType(DisplayName = "Pop-up block", GUID = "DDD9DFE0-E57B-4203-800E-74CF00C82C8E",
    Description = "",
    Order = 25, GroupName = TypeGroupNames.Specialized)]
[SiteImageUrl(StaticGraphicsFolderPath + "image-icon.png")]
public class PopupBlock : SiteBlockData
{
    [UIHint("LargeTextBox")]
    [CultureSpecific]
    [Display(Name = "Heading", Order = 10)]
    public virtual string Heading { get; set; }

    [CultureSpecific]
    [Display(Order = 20)]
    [UIHint(UIHint.Textarea)]
    public virtual string Preamble { get; set; }

    [CultureSpecific]
    [Display(Order = 40)]
    [UIHint(MediumTextBoxEditorDescriptor.MediumTextBox)]
    [StringLength(35)]
    public virtual string ButtonText { get; set; }

    [CultureSpecific]
    [Display(Name = "Button link", Order = 30, Description = "")]
    public virtual Url ButtonLink { get; set; }

    [Required(ErrorMessage = "Time before pop-up displays must have a value.")]
    [CultureSpecific]
    [Range(0, 1000)]
    [Display(Name = "Time to display popup", Order = 50, Description = "")]
    public virtual int TimeToDisplay { get; set; }

    [CultureSpecific]
    [Display(Name = "Show on sub-pages", Order = 60, Description = "")]
    public virtual bool ShowOnSubPages { get; set; }
}