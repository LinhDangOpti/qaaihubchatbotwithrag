using System.ComponentModel.DataAnnotations;
using DocumentFormat.OpenXml.Drawing.Diagrams;
using EPiServer;
using EPiServer.Cms.Shell.Json.Internal;
using Newtonsoft.Json;

namespace Ericsson.Core.Models.Properties.PropertyLists.EtrReportPage;

public class Reference
{
    [Display(Name = "Text", Order = 10)]
    [Required]
    public virtual string ReferenceText { get; set; }
    
    [Display(Name = "Link",Order = 20)]
    [JsonProperty]
    [JsonConverter(typeof(UrlConverter))]
    public virtual Url ReferenceLink { get; set; }
}