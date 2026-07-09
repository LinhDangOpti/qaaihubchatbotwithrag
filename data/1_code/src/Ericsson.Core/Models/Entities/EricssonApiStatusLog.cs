using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Ericsson.Core.Models.Entities;

[Table("EricssonApiStatusLogs", Schema = Schemas.Eri)]
public class EricssonApiStatusLog
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public long Id { get; set; }
    
    [Required]
    [MaxLength(200)]
    public string ServiceName { get; set; }
    
    [Required]
    public string Status { get; set; } // e.g., "Success", "Error"
    
    [MaxLength(1000)]
    public string ErrorMessage { get; set; }
    
    public DateTime CheckedAt { get; set; } = DateTime.UtcNow;
}