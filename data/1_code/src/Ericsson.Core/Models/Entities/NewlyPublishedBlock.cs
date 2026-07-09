using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Ericsson.Core.Models.Entities
{
    [Table("NewlyPublishedBlock", Schema = "eri")]
    public class NewlyPublishedBlock
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long Id { get; set; }

        public int ContentId { get; set; }

        [Required]
        [MaxLength(20)]
        public string CultureInfoName { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime CreatedAtUtc { get; set; }
    }
}
