using System.ComponentModel.DataAnnotations;

namespace Ericsson.Website.CdnSwitchers.HostnameMappings
{
    // DTO model for HTTP PUT method 
    public class HostnameMappingUpdateModel
    {
        [Range(1, int.MaxValue)]
        public int Id { get; set; }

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