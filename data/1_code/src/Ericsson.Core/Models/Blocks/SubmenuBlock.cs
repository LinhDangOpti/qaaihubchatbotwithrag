using EPiServer.DataAnnotations;
using EPiServer.SpecializedProperties;
using System.ComponentModel.DataAnnotations;
namespace Ericsson.Core.Models.Blocks
{
    [ContentType(GUID = "555EB453-02B5-4AF5-9213-42578AF2E0B6", Order = 20, GroupName = Global.TypeGroupNames.MWC )]
    [SiteImageUrl(Global.StaticGraphicsFolderPath + "carousel-block.png")]
    public class SubmenuBlock : SiteBlockData
    {
        [CultureSpecific]
        [Display(Order = 10)]
        public virtual LinkItemCollection SubmenuItems { get; set; }
        
        [CultureSpecific]
        [Display(Order = 20)]
        public virtual bool IsCenterAligned { get; set; }
    }
}