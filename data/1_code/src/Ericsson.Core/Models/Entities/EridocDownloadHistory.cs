using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Ericsson.Core.Models.Entities
{
    public class EridocDownloadHistory
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long Id { get; set; }

        public string Title { get; set; }

        public string ObjectId { get; set; }

        public string DocumentNo { get; set; }

        public string Revision { get; set; }

        public DateTime? ApprovedDate { get; set; }

        public DateTime? PreparedDate { get; set; }

        public string Url { get; set; }

        public string DownloadedBy { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? CreatedAtUtc { get; set; }

        public string FileName { get; set; }
    }
}