using EPiServer.DataAbstraction;
using EPiServer.DataAnnotations;
using EPiServer.Shell.ObjectEditing;
using Ericsson.Core.Models.Properties.HeadingSize;
using System.ComponentModel.DataAnnotations;
using EPiServer;
using EPiServer.SpecializedProperties;
using Ericsson.Core.Models.Interfaces;
using static Ericsson.Core.Global;

namespace Ericsson.Core.Models.Blocks
{
    [ContentType(DisplayName = "Headline", GUID = "68BC2C25-5C4F-3EFD-24AF-962561A9AFEC",
        Description = "Create a heading line on the page",
        Order = 90,
        GroupName = TypeGroupNames.Content)]
    [SiteImageUrl(StaticGraphicsFolderPath + "highlighted-teaser-block.png")]
    public class HeadingBlock : SiteBlockData, IFullWidthBlock
    {
        [UIHint("LargeTextBox")]
        [Display(Name = "Heading", GroupName = TabGroupNames.Content, Order = 100)]
        [CultureSpecific]
        public virtual string Heading { get; set; }

        [CultureSpecific]
        [Display(Name = "Heading size", GroupName = TabGroupNames.Content, Order = 200)]
        [SelectOne(SelectionFactoryType = typeof(HeadingSelectionFactory))]
        public virtual string HeadingSize { get; set; }

        [CultureSpecific]
        [Display(GroupName = TabGroupNames.Content, Order = 300)]
        public virtual bool ShowInToC { get; set; }
        
        [Display(GroupName = TabGroupNames.Content, Order = 310)]
        public virtual Url MoreInfoLink { get; set; }
        
        [Display(GroupName = TabGroupNames.Content, Order = 320)]
        [StringLength(35)]
        public virtual string MoreInfoText { get; set; }

        public override void SetDefaultValues(ContentType contentType)
        {
            base.SetDefaultValues(contentType);
            HeadingSize = Global.HeadingSize.H3;
        }
    }
}