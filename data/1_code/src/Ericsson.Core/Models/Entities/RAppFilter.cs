using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Ericsson.Core.Models.Entities;

[Table("rAppFilter", Schema = Schemas.Eri)]
public class RAppFilter
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int Id { get; set; }

    public string Name { get; set; }

    public int Order { get; set; }
    
    public string DisplayName { get; set; }

    public ICollection<RAppFilterValue> RAppFilterValues { get; set; }
}