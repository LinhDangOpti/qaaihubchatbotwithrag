using System.ComponentModel.DataAnnotations;
using EPiServer.DataAnnotations;
using EPiServer.Shell.ObjectEditing;
using Ericsson.Core.Business.Attributes;
using Ericsson.Core.Factories.Styles;

namespace Ericsson.Core.Models.Blocks;

/// <summary>
/// Block base which contains style tab to config style for block
/// </summary>
public abstract class StyleBlockData : SiteBlockData
{
    [GroupingHeader("Animation effects")]
    [SelectOne(SelectionFactoryType = typeof(AnimationSelectionFactory))]
    [Display(Order = 60, GroupName = Global.TabGroupNames.StyleSetting)]
    [Searchable(false)]
    [ScaffoldColumn(true)]
    [NotShowInTranslationView]
    public override string StyleAnimation { get; set; }

    [Range(0, 100)]
    [Display(Order = 70, GroupName = Global.TabGroupNames.StyleSetting)]
    [Searchable(false)]
    [ScaffoldColumn(true)]
    public override int? StyleSpeed { get; set; }

    [SelectOne(SelectionFactoryType = typeof(OrientationSelectionFactory))]
    [Display(Order = 78, GroupName = Global.TabGroupNames.StyleSetting)]
    [Searchable(false)]
    [ScaffoldColumn(true)]
    [NotShowInTranslationView]
    public override string StyleOrientation { get; set; }
}