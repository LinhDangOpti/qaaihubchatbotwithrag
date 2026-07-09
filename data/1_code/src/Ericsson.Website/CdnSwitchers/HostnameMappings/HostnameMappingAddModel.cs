using System.ComponentModel.DataAnnotations;

namespace Ericsson.Website.CdnSwitchers.HostnameMappings
{
    /// <summary>
    /// DTO model for HTTP POST method 
    /// </summary>
    public sealed class HostnameMappingAddModel
    {
        // Old host name
        [StringLength(255)]
        [Required]
        public string FromHost { get; set; }

        // New host name
        [StringLength(255)]
        [Required]
        public string ToHost { get; set; }

        public bool IsActive { get; set; }
    }
}