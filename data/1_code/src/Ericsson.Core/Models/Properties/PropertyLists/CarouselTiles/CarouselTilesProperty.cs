using EPiServer.Core;
using EPiServer.PlugIn;
using Ericsson.Core.Models.Blocks;
using Ericsson.Core.Models.Properties.PropertyLists.CarouselTiles;

namespace Ericsson.Core.Models.Properties.PropertyLists
{
    [PropertyDefinitionTypePlugIn]
    public class CarouselTilesProperty : PropertyList<CarouselTile>
    {
    }
}
