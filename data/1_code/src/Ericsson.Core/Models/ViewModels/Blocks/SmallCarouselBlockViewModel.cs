using System.Collections.Generic;
using EPiServer.Core;
using Ericsson.Core.Models.Properties.PropertyLists.SmallCarouselTiles;

namespace Ericsson.Core.Models.ViewModels.Blocks;

public class SmallCarouselBlockViewModel
{
    public IList<SmallCarouselTileViewModel> Tiles { get; set; } = new List<SmallCarouselTileViewModel>();
}

public class SmallCarouselTileViewModel(SmallCarouselTile tile)
{
    public string Heading => tile.Heading;
    public string Text => tile.Text;
    public string ContentType { get; set; }
    public string Date { get; set; }
    public string Url { get; set; }
    public ContentReference ImageContentLink { get; set; }
    public string ImageAltText { get; set; }
}