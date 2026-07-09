using System.ComponentModel.DataAnnotations;
using EPiBootstrapArea;
using EPiServer.Core;
using EPiServer.DataAbstraction;
using EPiServer.DataAnnotations;
using EPiServer.Shell.ObjectEditing;
using Ericsson.Core.Business.Attributes;
using Ericsson.Core.Models.Interfaces;
using Ericsson.Core.Models.Properties.ChartScaleTypeSelector;
using Ericsson.Core.Models.Properties.ChartHeightSelector;
using static Ericsson.Core.Global;

namespace Ericsson.Core.Models.Blocks
{
    [ContentType(DisplayName = "Area chart block", GUID = "FAB724E7-6C3C-4943-86ED-FC3229B1080A",
        Description = "",
        Order = 10,
        GroupName = Global.TypeGroupNames.Content)]
    [SiteImageUrl(StaticGraphicsFolderPath + "area-chart-block.png")]
    [DefaultDisplayOption(ContentAreaTags.HalfWidth)]
    public class AreaChartBlock : SiteBlockData, IAllowedInXhtmlString, IChartBlock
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
        [Display(Name = "Input chart parameter", Order = 300, GroupName = TabGroupNames.Content)]
        public virtual XhtmlString InputChartParameters { get; set; }

        [CultureSpecific]
        [Display(Name = "Caption", Order = 400, GroupName = TabGroupNames.Content, Description = "")]
        public virtual string Caption { get; set; }

        [CultureSpecific]
        [Display(Name = "Display as percentage", Order = 500, GroupName = TabGroupNames.Content, Description = "")]
        public virtual bool IsPercentageY { get; set; }

        [CultureSpecific]
        [Display(Name = "Display X-axis with", GroupName = TabGroupNames.Content, Order = 600)]
        [SelectOne(SelectionFactoryType = typeof(ChartScaleTypeSelectionFactory))]
        public virtual string ScaleType { get; set; }

        [CultureSpecific]
        [Display(Name = "Height", GroupName = TabGroupNames.Content, Order = 700)]
        [SelectOne(SelectionFactoryType = typeof(ChartHeightSelectionFactory))]
        public virtual string Height { get; set; }
        
        [Display(GroupName = TabGroupNames.Content, Order = 710)]
        public virtual bool DisableShowTooltip { get; set; }

        [CultureSpecific]
        [ScaffoldColumn(false)]
        [NotShowInTranslationView]
        public virtual string InputChartParametersBase64 { get; set; }
        
        [ScaffoldColumn(false)]
        public virtual bool IsColorUpdated { get; set; }
        
        public override void SetDefaultValues(ContentType contentType)
        {
            ScaleType = "time";
            DisableShowTooltip = false;
            IsColorUpdated = true;
            base.SetDefaultValues(contentType);
        }
    }
}