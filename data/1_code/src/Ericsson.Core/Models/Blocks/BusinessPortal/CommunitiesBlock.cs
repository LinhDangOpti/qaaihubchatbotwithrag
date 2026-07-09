using EPiServer.DataAbstraction;
using EPiServer.DataAnnotations;
using System.ComponentModel.DataAnnotations;
using static Ericsson.Core.Global;

namespace Ericsson.Core.Models.Blocks.BusinessPortal
{
    [ContentType(DisplayName = "My Communities", GUID = "49327B0C-C1F9-4F04-82DA-2471F0015CB9",
        Description = "",
        Order = 30,
        GroupName = TypeGroupNames.BusinessPortal)]
    [SiteImageUrl(StaticGraphicsFolderPath + "text-with-image.png")]
    public class CommunitiesBlock : SiteBlockData
    {
        [Display(GroupName = TabGroupNames.Content, Order = 10)]
        [CultureSpecific]
        public virtual string Heading { get; set; }

        [Display(Name = "Button text", GroupName = TabGroupNames.Content, Order = 30)]
        [CultureSpecific]
        public virtual string SeeAllButtonText { get; set; }

        public override void SetDefaultValues(ContentType contentType)
        {
            base.SetDefaultValues(contentType);
            SeeAllButtonText = "See All";
        }
    }
}