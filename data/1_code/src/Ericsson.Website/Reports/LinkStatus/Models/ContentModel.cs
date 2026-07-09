using System.Globalization;
using EPiServer.Core;

namespace Ericsson.Website.Reports.LinkStatus.Models;

public class ContentModel
{
    public ContentReference ContentId { get; set; }
    public string ContentLanguage { get; set; }
    public bool IsReplaced { get; set; }
    public string Message { get; set; }
}