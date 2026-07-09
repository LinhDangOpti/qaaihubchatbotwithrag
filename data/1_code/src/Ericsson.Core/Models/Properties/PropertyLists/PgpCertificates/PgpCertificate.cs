using System.ComponentModel.DataAnnotations;
using EPiServer.Web;

namespace Ericsson.Core.Models.Properties.PropertyLists.PgpCertificates;

public class PgpCertificate
{
    public virtual string Name { get; set; }

    [Required]
    public virtual string Email { get; set; }

    [Required]
    [Display(Name = "/contenttypes/PgpCertificate/properties/publickey")]
    [UIHint(UIHint.Textarea)]
    public virtual string PublicKey { get; set; }
}