using EPiServer.DataAnnotations;
using static Ericsson.Core.Global;

namespace Ericsson.Core.Models.Blocks.BusinessPortal
{
    [ContentType(DisplayName = "Customer service request", GUID = "8BE2525B-F4F3-431A-8656-2E71BE57F898",
        Description = "",
        Order = 10,
        GroupName = TypeGroupNames.BusinessPortal)]
    [SiteImageUrl(StaticGraphicsFolderPath + "text-with-image.png")]
    public class CustomerServiceRequestBlock : SiteBlockData
    {

    }
}