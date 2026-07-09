using EPiBootstrapArea;
using EPiServer.Core;
using EPiServer.DataAnnotations;
using System.ComponentModel.DataAnnotations;
using EPiServer.DataAbstraction;
using Ericsson.Core.Business.Attributes;
using Ericsson.Core.Models.Interfaces;
using static Ericsson.Core.Global;

namespace Ericsson.Core.Models.Blocks
{
    [ContentType(DisplayName = "Bar chart block", GUID = "e894c8e8-902e-4a98-affa-9b6ef016b2d8",
       Description = "",
       Order = 10,
       GroupName = Global.TypeGroupNames.Content)]
    [SiteImageUrl(StaticGraphicsFolderPath + "bar-chart-block.png")]
    [DefaultDisplayOption(ContentAreaTags.HalfWidth)]
    public class BarChartBlock : SiteBlockData, IAllowedInXhtmlString, IChartBlock
    {
        [CultureSpecific]
        [Display(Name = "Description", Order = 100, GroupName = TabGroupNames.Content)]
        public virtual XhtmlString Description { get; set; }

        [CultureSpecific]
        [Display(Name = "Unit", Order = 200, GroupName = TabGroupNames.Content, Description = "")]
        public virtual string Unit { get; set; }

        [CultureSpecific]
        [Display(Name = "Show stacked bars", Order = 300, GroupName = TabGroupNames.Content)]
        public virtual bool IsStacked { get; set; }

        [CultureSpecific]
        [Display(Name = "Input chart parameter", Order = 400, GroupName = TabGroupNames.Content)]
        public virtual XhtmlString InputChartParameters { get; set; }

        [CultureSpecific]
        [Display(Name = "Caption", Order = 500, GroupName = TabGroupNames.Content, Description = "")]
        public virtual string Caption { get; set; }
        
        [Display(GroupName = TabGroupNames.Content, Order = 510)]
        public virtual bool DisableShowTooltip { get; set; }

        [CultureSpecific]
        [ScaffoldColumn(false)]
        [NotShowInTranslationView]
        public virtual string InputChartParametersBase64 { get; set; }
        
        [ScaffoldColumn(false)]
        public virtual bool IsColorUpdated { get; set; }
        
        public override void SetDefaultValues(ContentType contentType)
        {
            base.SetDefaultValues(contentType);
            IsColorUpdated = true;
            DisableShowTooltip = false;
        }
    }
}