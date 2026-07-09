using EPiBootstrapArea.Models.Styles;
using EPiServer.Shell.ObjectEditing;
using Ericsson.Core.Business.Attributes;
using Ericsson.Core.Factories.Styles;
using System.ComponentModel.DataAnnotations;
using System.Text;
using EPiServer.DataAnnotations;

namespace Ericsson.Core.Models.Blocks
{
    /// <summary>
    /// Base class for all block types on the site
    /// </summary>
    public abstract class BaseContainerStyleBlock : SiteBlockData, IContainerStyle
    {
        #region Hidden

        [Ignore]
        public override string StyleOrientation { get; set; }

        [Ignore]
        public override int? StyleSpeed { get; set; }

        [Ignore]
        public override string StyleAnimation { get; set; }

        #endregion
        [Display(Order = 5, GroupName = Global.TabGroupNames.StyleSetting)]
        [Searchable(false)]
        public virtual bool IsFullWidth { get; set; }

        [GroupingHeader("Color group")]
        [SelectOne(SelectionFactoryType = typeof(BackgroundSelectionFactory))]
        [Display(Name = "Background Color", Description = "Background Color", Order = 40,
            GroupName = Global.TabGroupNames.StyleSetting)]
        [Searchable(false)]
        [ScaffoldColumn(false)]
        [NotShowInTranslationView]
        public virtual string StyleBackgroundColor { get; set; }

        [SelectOne(SelectionFactoryType = typeof(TextColorSelectionFactory))]
        [Display(Name = "Text Color", Description = "Text Color", Order = 50,
            GroupName = Global.TabGroupNames.StyleSetting)]
        [Searchable(false)]
        [ScaffoldColumn(false)]
        [NotShowInTranslationView]
        public virtual string StyleTextColor { get; set; }

        [GroupingHeader("Display Group")]
        [SelectOne(SelectionFactoryType = typeof(VerticalAlignItemsSelectionFactory))]
        [Display(Name = "Vertical align items",
            Description = "It controls the alignment of items on the Block Axis within their parent", Order = 80,
            GroupName = Global.TabGroupNames.StyleSetting)]
        [Searchable(false)]
        [ScaffoldColumn(false)]
        [NotShowInTranslationView]
        public virtual string StyleVerticalAlignItems { get; set; }

        [SelectOne(SelectionFactoryType = typeof(HorizontalJustifyContentSelectionFactory))]
        [Display(Order = 90, GroupName = Global.TabGroupNames.StyleSetting)]
        [Searchable(false)]
        [NotShowInTranslationView]
        public virtual string StyleHorizontalJustifyContent { get; set; }

        public override string GetClassStyle()
        {
            var classes = new StringBuilder(base.GetClassStyle());
            if (!string.IsNullOrWhiteSpace(StyleHorizontalJustifyContent))
            {
                classes.Append($" {StyleHorizontalJustifyContent}");
            }

            if (IsFullWidth)
            {
                classes.Append($" full-width");
            }
            return classes.ToString();
        }

    }
}