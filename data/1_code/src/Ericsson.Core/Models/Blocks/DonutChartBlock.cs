using System.ComponentModel.DataAnnotations;
using EPiBootstrapArea;
using EPiServer.Core;
using EPiServer.DataAbstraction;
using EPiServer.DataAnnotations;
using Ericsson.Core.Models.Interfaces;
using static Ericsson.Core.Global;

namespace Ericsson.Core.Models.Blocks
{
    [ContentType(DisplayName = "Donut chart block", GUID = "A9AD41E8-75C3-450E-8FFC-CB78E99FFF1E",
        Description = "",
        Order = 60,
        GroupName = Global.TypeGroupNames.Content)]
    [SiteImageUrl(StaticGraphicsFolderPath + "donut-chart-block.png")]
    [DefaultDisplayOption(ContentAreaTags.HalfWidth)]
    public class DonutChartBlock : SiteBlockData, IAllowedInXhtmlString, IChartBlock
    {
        [CultureSpecific]
        [Display(Name = "Description", Order = 100, GroupName = TabGroupNames.Content)]
        public virtual XhtmlString Description { get; set; }

        [CultureSpecific]
        [Display(Name = "Unit", Order = 200, GroupName = TabGroupNames.Content, Description = "")]
        public virtual string Unit { get; set; }

        [CultureSpecific]
        [Display(Name = "Show value", Order = 300, GroupName = TabGroupNames.Content)]
        public virtual bool ShowValue { get; set; }

        [CultureSpecific]
        [Display(Name = "Show first value by default", Order = 350, GroupName = TabGroupNames.Content)]
        public virtual bool IsActiveFirstItem { get; set; }

        [CultureSpecific]
        [Display(Name = "Show absolute value", Order = 400, GroupName = TabGroupNames.Content, Description = "")]
        public virtual bool ShowAbsoluteValue { get; set; }

        [CultureSpecific]
        [Display(Name = "Input chart parameter", Order = 500, GroupName = TabGroupNames.Content)]
        public virtual XhtmlString InputChartParameters { get; set; }

        [CultureSpecific]
        [Display(Name = "Caption", Order = 600, GroupName = TabGroupNames.Content, Description = "")]
        public virtual string Caption { get; set; }

        [CultureSpecific]
        [ScaffoldColumn(false)]
        public virtual string InputChartParametersBase64 { get; set; }
        
        [ScaffoldColumn(false)]
        public virtual bool IsColorUpdated { get; set; }

        public override void SetDefaultValues(ContentType contentType)
        {
            IsColorUpdated = true;
            base.SetDefaultValues(contentType);
        }
    }
}