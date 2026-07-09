using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace Ericsson.Website.Plugins.BulkTagging.Models
{
    public class UploadExcelInput
    {
        [Required]
        public IFormFile File { get; set; }
    }
}
