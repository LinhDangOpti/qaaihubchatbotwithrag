using EPiServer.DataAbstraction;
using EPiServer.DataAnnotations;
using System.ComponentModel.DataAnnotations;
using static Ericsson.Core.Global;

namespace Ericsson.Core.Models.Blocks.BusinessPortal
{
    /// <summary>
    /// Block to show notification in current site
    /// </summary>
    [ContentType(DisplayName = "Notification", GUID = "796FF0FC-65B5-4025-84B2-7D9896D2E8BF",
        Description = "",
        Order = 20,
        GroupName = TypeGroupNames.BusinessPortal)]
    [SiteImageUrl(StaticGraphicsFolderPath + "text-with-image.png")]
    public class NotificationBlock : SiteBlockData
    {
        [Display(Name = "Heading", GroupName = TabGroupNames.Content, Order = 10)]
        [CultureSpecific]
        public virtual string Heading { get; set; }

        [Display(Name = "Button text", GroupName = TabGroupNames.Content, Order = 20)]
        [CultureSpecific]
        public virtual string SeeAllButtonText { get; set; }

        public override void SetDefaultValues(ContentType contentType)
        {
            base.SetDefaultValues(contentType);
            SeeAllButtonText = "See All";
        }
    }
}