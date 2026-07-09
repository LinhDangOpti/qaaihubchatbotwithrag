using System.ComponentModel.DataAnnotations;
using EPiBootstrapArea;
using EPiServer.Core;
using EPiServer.DataAbstraction;
using EPiServer.DataAnnotations;
using EPiServer.Shell.ObjectEditing;
using Ericsson.Core.Business.Attributes;
using Ericsson.Core.Models.Interfaces;
using Ericsson.Core.Models.Properties.ChartHeightSelector;
using static Ericsson.Core.Global;

namespace Ericsson.Core.Models.Blocks
{
    [ContentType(DisplayName = "Bubble chart block", GUID = "D48EB640-5981-4241-8E23-F8D34D4253BA",
        Description = "",
        Order = 15,
        GroupName = Global.TypeGroupNames.Content)]
    [SiteImageUrl(StaticGraphicsFolderPath + "area-chart-block.png")]
    [DefaultDisplayOption(ContentAreaTags.HalfWidth)]
    public class BubbleChartBlock : SiteBlockData, IAllowedInXhtmlString, IChartBlock
    {
        [CultureSpecific]
        [Display(Name = "Text", Order = 100, GroupName = TabGroupNames.Content)]
        public virtual XhtmlString Description { get; set; }

        [CultureSpecific]
        [Display(Name = "Unit, Y-axis", Order = 200, GroupName = TabGroupNames.Content, Description = "")]
        public virtual string UnitY { get; set; }

        [CultureSpecific]
        [Display(Name = "Unit, X-axis", Order = 250, GroupName = TabGroupNames.Content, Description = "")]
        public virtual string UnitX { get; set; }
        
        [CultureSpecific]
        [Display(Name = "Unit, R-axis", Order = 250, GroupName = TabGroupNames.Content, Description = "")]
        public virtual string UnitR { get; set; }

        [CultureSpecific]
        [Display(Name = "Input chart parameter", Order = 300, GroupName = TabGroupNames.Content)]
        [NotShowInTranslationView]
        public virtual XhtmlString InputChartParameters { get; set; }

        [CultureSpecific]
        [Display(Name = "Min bubble size", Order = 400, GroupName = TabGroupNames.Content)]
        public virtual int MinBubbleSize { get; set; }
        
        [CultureSpecific]
        [Display(Name = "Max bubble size", Order = 500, GroupName = TabGroupNames.Content)]
        public virtual int MaxBubbleSize { get; set; }
        
        [CultureSpecific]
        [Display(Name = "X start from zero", Order = 600, GroupName = TabGroupNames.Content)]
        public virtual bool IsXStartFromZero { get; set; }
        
        [CultureSpecific]
        [Display(Name = "Y start from zero", Order = 700, GroupName = TabGroupNames.Content)]
        public virtual bool IsYStartFromZero { get; set; }
        
        [CultureSpecific]
        [Display(Name = "Caption", Order = 800, GroupName = TabGroupNames.Content, Description = "")]
        public virtual string Caption { get; set; }

        [CultureSpecific]
        [Display(Name = "Height", GroupName = TabGroupNames.Content, Order = 900)]
        [SelectOne(SelectionFactoryType = typeof(ChartHeightSelectionFactory))]
        public virtual string Height { get; set; }
        
        [CultureSpecific]
        [Display(GroupName = TabGroupNames.Content, Order = 1000)]
        public virtual bool DisableTooltip { get; set; }
        
        [CultureSpecific]
        [ScaffoldColumn(false)]
        [NotShowInTranslationView]
        public virtual string InputChartParametersBase64 { get; set; }
        
        [ScaffoldColumn(false)]
        public virtual bool IsColorUpdated { get; set; }

        public override void SetDefaultValues(ContentType contentType)
        {
            base.SetDefaultValues(contentType);
            IsXStartFromZero = true;
            IsYStartFromZero = true;
            IsColorUpdated = true;
        }
    }
}