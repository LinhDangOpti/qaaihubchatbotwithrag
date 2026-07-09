using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using EPiServer.Cms.Shell.UI.ObjectEditing.EditorDescriptors;
using EPiServer.DataAbstraction;
using EPiServer.DataAnnotations;
using EPiServer.Shell.ObjectEditing;
using Ericsson.Core.Models.Properties.CounterTheme;
using Ericsson.Core.Models.Properties.HeadingSize;
using static Ericsson.Core.Global;

namespace Ericsson.Core.Models.Blocks
{
    [ContentType(DisplayName = "Counter / Ticker", GUID = "B6335305-CD9E-4348-8E59-79027588A750",
        Description = "",
        Order = 40,
        GroupName = TypeGroupNames.Content)]
    [SiteImageUrl(StaticGraphicsFolderPath + "counter-ticker-block.png")]
    public class CounterBlock : SiteBlockData
    {
        [Display(Name = "Counter", Description = "1-4 tickers side by side", GroupName = SystemTabNames.Content, Order = 100)]
        [EditorDescriptor(EditorDescriptorType = typeof(CollectionEditorDescriptor<CounterItem>))]
        [CultureSpecific]
        public virtual IList<CounterItem> Counters { get; set; }

        [CultureSpecific]
        [Display(Name = "Heading size", GroupName = TabGroupNames.Content, Order = 90)]
        [SelectOne(SelectionFactoryType = typeof(CounterHeadingSelectionFactory))]
        public virtual string HeadingSize { get; set; }

        [CultureSpecific]
        [Display(Name = "Theme", GroupName = TabGroupNames.Content, Order = 80)]
        [SelectOne(SelectionFactoryType = typeof(CounterThemeSelectionFactory))]
        public virtual string Theme { get; set; }

        public override void SetDefaultValues(ContentType contentType)
        {
            base.SetDefaultValues(contentType);
            Theme = Global.Theme.DarkGray;
            HeadingSize = FontSizeByClass.Font52Px.Item2;
        }
    }

    public class CounterItem
    {
        [Required]
        [Display(Name = "Value", Description = "Value must be a positive or negative number.")]
        public decimal Value { get; set; }

        [Display(Name = "Text")]
        public string Title { get; set; }

        [StringLength(5)]
        public string Prefix { get; set; }

        [Display(Name = "Suffix")]
        [StringLength(10)]
        public string Postfix { get; set; }
    }
}