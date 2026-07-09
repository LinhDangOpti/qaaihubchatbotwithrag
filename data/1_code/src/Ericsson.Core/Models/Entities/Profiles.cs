using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Ericsson.Core.Models.Entities;

[Table("Profiles", Schema = "dbo")]
public class Profiles
{
    [Key] [ForeignKey(nameof(User))] public Guid UserId { get; set; }

    public virtual User User { get; set; }
}
