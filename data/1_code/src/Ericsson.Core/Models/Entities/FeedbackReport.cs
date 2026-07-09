using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace Ericsson.Core.Models.Entities
{
    [Table("FeedbackReport", Schema = Schemas.Eri)]
    public class FeedbackReport
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long Id { get; set; }
        [Column(TypeName = "nvarchar(100)")]
        public string UserName { get; set; }
        [Column(TypeName = "nvarchar(100)")]
        public string UserMail { get; set; }
        [Column(TypeName = "nvarchar(max)")]
        public string Feedback { get; set; }
        [Column(TypeName = "int")]
        public RateLevel Rate { get; set; }
        public DateTime CreatedDate { get; set; }
        [Column(TypeName = "nvarchar(2048)")]
        public string Url { get; set; }
    }
    public enum RateLevel
    {
        None,
        Like,
        Dislike
    }
}