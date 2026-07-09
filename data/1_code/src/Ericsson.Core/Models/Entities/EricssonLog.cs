using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Ericsson.Core.Models.Entities;

[Table("EricssonLogs", Schema = Schemas.Eri)]
public class EricssonLog
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public long Id { get; set; }

    public int? ContentId { get; set; }

    [Column(TypeName = "nvarchar(50)")]
    public string Type { get; set; }
    
    [Column(TypeName = "nvarchar(MAX)")]
    public string LogData { get; set; }

    [Column(TypeName = "nvarchar(MAX)")]
    public string Message { get; set; }
    
    [Column(TypeName = "datetime")]
    public DateTime? CreatedAtUtc { get; set; }
}