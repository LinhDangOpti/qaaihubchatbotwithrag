using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using EPiServer.Core;
using EPiServer.DataAnnotations;
using EPiServer.Web;
using Ericsson.Core.Business.Attributes;

namespace Ericsson.Core.Models.Blocks;

[ContentType(DisplayName = "Marketo instance", GUID = "CE18A4C2-F616-459B-8AA3-ABAE1369A230",
    Description = "Values for marketo settings",
    AvailableInEditMode = false)]
public class MarketoSettingsBlock : BlockData
{
    [Display(Order = 10)]
    [Required]
    public virtual string Name { get; set; }
    
    [Display(Order = 20)]
    [UIHint("LargeTextBox")]
    [Required]
    [NotShowInTranslationView]
    public virtual string MarketoScript { get; set; }

    [Display(Order = 30)]
    [Required]
    [NotShowInTranslationView]
    public virtual string MarketoCode { get; set; }

    [UIHint(UIHint.Textarea)]
    [Display(Order = 40)]
    [NotShowInTranslationView]
    public virtual string AdditionalScript { get; set; }
    
    [Display(Order = 50)]
    public virtual IList<string> MarketoCssUrls { get; set; }
}