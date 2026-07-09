using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace Ericsson.Core.Models.Entities
{
    [Table("HostnameMapping", Schema = Schemas.Eri)]
    public class HostnameMapping
    {
        public int Id { get; set; }
        public string FromHost { get; set; }
        public string ToHost { get; set; }
        public bool IsActive { get; set; }
        public DateTime LastModifiedAtUtc { get; set; }
        public string LastModifiedBy { get; set; }
    }
}