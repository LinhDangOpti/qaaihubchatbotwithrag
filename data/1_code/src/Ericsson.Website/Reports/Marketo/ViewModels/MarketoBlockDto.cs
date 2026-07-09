using EPiServer.Core;
using EPiServer.Editor;

namespace Ericsson.Website.Reports.Marketo.ViewModels;

public class MarketoBlockDto
{
    public string ContentId { get; set; }

    public string ContentEditLink { get; set; }

    public string MarketoFormId { get; set; }
}