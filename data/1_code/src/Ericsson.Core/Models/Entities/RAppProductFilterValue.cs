using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Ericsson.Core.Models.Entities;

[Table("rAppProductFilterValue", Schema = Schemas.Eri)]
public class RAppProductFilterValue
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int Id { get; set; }
    
    public string ProductCode { get; set; }
    
    [ForeignKey("RAppFilterValue")]
    public int RAppFilterValueId { get; set; }
    
    public RAppFilterValue RAppFilterValue { get; set; }
}