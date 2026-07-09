using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Ericsson.Core.Models.Entities;

[Table("rAppFilterValue", Schema = Schemas.Eri)]
public class RAppFilterValue
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int Id { get; set; }

    [ForeignKey("RAppFilter")]
    public int RAppFilterId { get; set; }
    
    public string Value { get; set; }

    public ICollection<RAppProductFilterValue> RAppProductFilterValues { get; set; }
    
    [NotMapped]
    public int TotalProduct { get; set; }
}