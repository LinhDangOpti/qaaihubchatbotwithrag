using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Ericsson.Core.Models.Entities
{
    [Table("CacheToBePurged", Schema = Schemas.Eri)]
    public class CacheToBePurged
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long Id { get; set; }

        public int? ContentId { get; set; }

        [MaxLength(20)]
        public string CultureInfoName { get; set; }

        [Column(TypeName = "nvarchar(MAX)")]
        public string ContentUrl { get; set; }

        /// <summary>
        /// Tags are separated by '|'.
        /// </summary>
        [Column(TypeName = "nvarchar(MAX)")]
        public string Tags { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? CreatedAtUtc { get; set; }
    }
}
