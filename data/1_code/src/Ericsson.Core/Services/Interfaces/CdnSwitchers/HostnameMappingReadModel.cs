using System;

namespace Ericsson.Core.Services.Interfaces.CdnSwitchers
{
    // Model to save in database and cache for host name mapping from old host to new host
    public class HostnameMappingReadModel
    {
        public int Id { get; set; }
        public string FromHost { get; set; }
        public string ToHost { get; set; }
        public bool IsActive { get; set; }
        public DateTime LastModifiedAtUtc { get; set; }
        public string LastModifiedBy { get; set; }
    }
}