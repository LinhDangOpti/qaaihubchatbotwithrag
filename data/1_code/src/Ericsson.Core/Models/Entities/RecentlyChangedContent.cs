#nullable enable

using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Ericsson.Core.Business.RecentlyChangedContent;

namespace Ericsson.Core.Models.Entities
{
    [Table("RecentlyChangedContent", Schema = "eri")]
    public class RecentlyChangedContent
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long Id { get; set; }

        [MaxLength(50)]
        [DataType(DataType.Text)]
        public string ContentId { get; set; } = null!;

        [MaxLength(100)]
        [DataType(DataType.Text)]
        public string EditBy { get; set; } = null!;

        [MaxLength(5)]
        [DataType(DataType.Text)]
        public string LanguageCode { get; set; } = null!;

        [DataType(DataType.DateTime)]
        public DateTime CreatedAtUtc { get; set; }
        
        [DataType(DataType.DateTime)]
        public DateTime LastModifiedDateUtc { get; set; }
        
        [DataType(DataType.DateTime)]
        public DateTime VersionSavedTimeUtc { get; set; }
        
        [DataType(DataType.Text)]
        public string? ModifiedBlockId { get; set; }
                       
        [MaxLength(20)]
        [DataType(DataType.Text)]
        public ContentEventType ContentEventType { get; set; }
        
        [MaxLength(20)]
        [DataType(DataType.Text)]
        public ContentType ContentType { get; set; }

        [MaxLength(50)]
        [DataType(DataType.Text)]
        public ContentDeviceType TriggerDevice { get; set; }

        [DataType(DataType.Text)]
        public string? ExtendData { get; set; }

    }
}
