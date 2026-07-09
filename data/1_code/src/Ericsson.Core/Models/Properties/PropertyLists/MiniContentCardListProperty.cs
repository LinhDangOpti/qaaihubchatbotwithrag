using EPiServer.PlugIn;
using Ericsson.Core.Models.Pages.MiniContentJourneyPageComponents;

namespace Ericsson.Core.Models.Properties.PropertyLists
{
    /// <summary>
    /// Custom property to handle the card lists on the Mini Journey Content page.
    /// </summary>
    /// <seealso cref="Ericsson.Core.Models.Properties.PropertyLists.PropertyListBase{Ericsson.Core.Models.Pages.MiniContentJourneyPageComponents.MiniContentCard}" />
    [PropertyDefinitionTypePlugIn]
    public class MiniContentCardListProperty : PropertyListBase<MiniContentCard>
    {
    }
}
