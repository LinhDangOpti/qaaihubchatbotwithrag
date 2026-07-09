using EPiServer.Core;
using EPiServer.PlugIn;
using Ericsson.Core.Models.Properties.PropertyLists.TeaserTiles;

namespace Ericsson.Core.Models.Properties.PropertyLists
{
    [PropertyDefinitionTypePlugIn]
    public class TeaserTilesProperty : PropertyList<TeaserImageTile>
    {
    }
}
