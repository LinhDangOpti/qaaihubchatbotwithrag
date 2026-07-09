using EPiServer.Core;
using EPiServer.DataAnnotations;

namespace Ericsson.Tools.PortfolioFaker.Models.Blocks;

[ContentType(DisplayName = "Highlight block faker", GUID = "5CE211CD-520F-481D-A204-91E00063F771",
    Description = "",
    AvailableInEditMode = false)]
public class HighlightBlockFaker : BlockData
{
    public virtual string Header { get; set; }
    public virtual IList<string> Types { get; set; }
    public virtual string Image { get; set; }
    public virtual string PreambleText { get; set; }
    public virtual string Url { get; set; }
    public virtual string UrlText { get; set; }
}