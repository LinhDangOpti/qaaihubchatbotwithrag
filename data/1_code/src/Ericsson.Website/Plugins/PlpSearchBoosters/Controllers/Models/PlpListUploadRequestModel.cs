#nullable enable
using Microsoft.AspNetCore.Http;

namespace Ericsson.Website.Plugins.PlpSearchBoosters.Models
{
    public class PlpListUploadRequestModel
    {
        public IFormFile? File { get; set; }
    }
}