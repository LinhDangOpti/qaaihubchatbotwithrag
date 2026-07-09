using System.ComponentModel.DataAnnotations;
using EPiServer.Core;
using EPiServer.DataAnnotations;
using Ericsson.Core.Business.EditorDescriptors;
using QbankWeb = Qbank.Connector.Core.Web;

namespace Ericsson.Core.Models;

public class FaqItem
{
    [Display(Name = "Heading")]
    [Required]
    [CultureSpecific]
    public virtual string Headline { get; set; }

    [Display(Name = "Text")]
    [Required]
    [CultureSpecific]
    [UIHint(NoTableInTinyMceEditorDescriptor.UIHint)]
    public virtual XhtmlString MainBody { get; set; }

    [UIHint(QbankWeb.UIHint.QBankMedia)]
    [Display(Name = "Image", Description = "Click and select an image relevant to the topic of the page. The file name should preferable be meaningful and SEO-friendly.")]
    [CultureSpecific]
    public virtual ContentReference MainImage { get; set; }

    [Display(Name = "Image alt text", Description = "Important for screen readers and for SEO. Describe what the image is depicting and, if applicable, include target keywords of the page. Max 125 characters.")]
    [CultureSpecific]
    public virtual string AltText { get; set; }
}