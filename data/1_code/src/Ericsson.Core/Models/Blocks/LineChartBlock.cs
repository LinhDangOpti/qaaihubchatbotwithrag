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
    [ContentType(DisplayName = "Line chart block", GUID = "5FF2E0BB-0CA4-4046-BF9E-132C6DDF760A",
        Description = "",
        Order = 10,
        GroupName = Global.TypeGroupNames.Content)]
    [SiteImageUrl(StaticGraphicsFolderPath + "line-chart-block.png")]
    [DefaultDisplayOption(ContentAreaTags.HalfWidth)]
    public class LineChartBlock : SiteBlockData, IAllowedInXhtmlString, IChartBlock
    {
        [CultureSpecific]
        [Display(Name = "Description", Order = 100, GroupName = TabGroupNames.Content)]
        public virtual XhtmlString Description { get; set; }

        [CultureSpecific]
        [Display(Order = 200, GroupName = TabGroupNames.Content)]
        public virtual string Unit { get; set; }

        [CultureSpecific]
        [Display(Order = 250, GroupName = TabGroupNames.Content)]
        public virtual string UnitX { get; set; }
        
        [CultureSpecific]
        [Display(Name = "Input chart parameter", Order = 300, GroupName = TabGroupNames.Content)]
        [NotShowInTranslationView]
        public virtual XhtmlString InputChartParameters { get; set; }

        [CultureSpecific]
        [Display(Name = "Caption", Order = 400, GroupName = TabGroupNames.Content, Description = "")]
        public virtual string Caption { get; set; }

        [CultureSpecific]
        [Display(Name = "Height", GroupName = TabGroupNames.Content, Order = 500)]
        [SelectOne(SelectionFactoryType = typeof(ChartHeightSelectionFactory))]
        [NotShowInTranslationView]
        public virtual string Height { get; set; }

        [CultureSpecific]
        [Display(GroupName = TabGroupNames.Content, Order = 600)]
        public virtual string MaxCommon { get; set; }
        
        [CultureSpecific]
        [Display(GroupName = TabGroupNames.Content, Order = 700)]
        public virtual string MinCommon { get; set; }
        
        [CultureSpecific]
        [Display(GroupName = TabGroupNames.Content, Order = 800)]
        public virtual double? MaxValue { get; set; }
        
        [CultureSpecific]
        [Display(GroupName = TabGroupNames.Content, Order = 900)]
        public virtual double? MinValue { get; set; }

        [CultureSpecific]
        [Display(GroupName = TabGroupNames.Content, Order = 1000, Prompt = "")]
        public virtual string XTimeFormat { get; set; }
        
        [CultureSpecific]
        [ScaffoldColumn(false)]
        public virtual string InputChartParametersBase64 { get; set; }
        
        [Display(GroupName = TabGroupNames.Content, Order = 510)]
        public virtual bool DisableShowTooltip { get; set; }
        
        [ScaffoldColumn(false)]
        public virtual bool IsColorUpdated { get; set; }

        public override void SetDefaultValues(ContentType contentType)
        {
            base.SetDefaultValues(contentType);
            DisableShowTooltip = false;
            IsColorUpdated = true;
        }
    }
}