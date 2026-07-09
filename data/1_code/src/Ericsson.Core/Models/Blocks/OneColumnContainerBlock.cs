using EPiServer.Core;
using EPiServer.DataAbstraction;
using EPiServer.DataAnnotations;
using System.ComponentModel.DataAnnotations;

namespace Ericsson.Core.Models.Blocks
{
    [ContentType(DisplayName = "One row container block", GUID = "FAB724E7-6C3C-4943-86ED-FC3229B8010A",
        Description = "Row container for storytelling design. Allows display of blocks aligned left, center, right or full width.",
        Order = 37,
        GroupName = Global.TypeGroupNames.Specialized)]
    [SiteImageUrl(Global.StaticGraphicsFolderPath + "container-block.png")]
    public class OneColumnContainerBlock : BaseContainerStyleBlock
    {
        [Display(GroupName = Global.TabGroupNames.Content)]
        [AllowedTypes(RestrictedTypes = new[] { typeof(OneColumnContainerBlock) })]
        [CultureSpecific]
        public virtual ContentArea MainContent { get; set; }

        [Display(Order = 6, GroupName = Global.TabGroupNames.StyleSetting)]
        [Searchable(false)]
        public virtual bool IsStorytellingHero { get; set; }

        public override string GetClassStyle()
        {
            return $"{(IsStorytellingHero ? "storytellinghero" : "")} {base.GetClassStyle()}";
        }
        
        public override void SetDefaultValues(ContentType contentType)
        {
            base.SetDefaultValues(contentType);
            StyleHorizontalJustifyContent = Global.JustifyLeft;
        }
    }
}