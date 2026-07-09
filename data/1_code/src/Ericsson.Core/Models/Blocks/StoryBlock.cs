using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using EPiServer.Core;
using EPiServer.DataAnnotations;
using EPiServer.Shell.ObjectEditing;
using EPiServer.SpecializedProperties;
using EPiServer.Web;
using Ericsson.Core.Factories;
using Ericsson.Core.Models.Interfaces;
using static Ericsson.Core.Global;

namespace Ericsson.Core.Models.Blocks;

[ContentType(GUID = "a1f0c1d3-9d3e-44fb-8b1f-8b22aa2e1e12", GroupName = TypeGroupNames.Specialized, Order = 50)]
[SiteImageUrl(StaticGraphicsFolderPath + "big-hero-block.png")]
public class StoryBlock : SiteBlockData, IFullWidthBlock
{
    [Display(Order = 10)]
    [UIHint(Qbank.Connector.Core.Web.UIHint.QBankMedia)]
    public virtual ContentReference SlideBackgroundImage { get; set; }

    [Display(Order = 20)] public virtual string AltText { get; set; }

    [Display(Order = 30)]
    [UIHint(Qbank.Connector.Core.Web.UIHint.QBankMedia)]
    public virtual ContentReference SlideMobileBackgroundImage { get; set; }

    [Display(Order = 40)] public virtual string MobileAltText { get; set; }
    
    [SelectOne(SelectionFactoryType = typeof(StoryThemeSelectionFactory))]
    [Display(Order = 45)] public virtual string Theme { get; set; }

    [ListItems(1, 10, ErrorMessage = "Slide items can have a maximum of 10 items.")]
    [Display(Order = 50)] public virtual IList<StorySlideItemBlock> Slides { get; set; }
}

//StorySlideItemBlock just for the story block
[ContentType(GUID = "b9d12f7c-34e0-44ab-92c3-7f64b5a2e123", AvailableInEditMode = false)]
public class StorySlideItemBlock : SiteBlockData
{
    [Display(Order = 10)] public virtual string Heading { get; set; }

    [UIHint(UIHint.Textarea)]
    [Display(Order = 20)]
    public virtual string Text { get; set; }

    [Display(Order = 30)] public virtual LinkItemCollection Buttons { get; set; }

    [Display(Order = 40)]
    [UIHint(Qbank.Connector.Core.Web.UIHint.QBankMedia)]
    public virtual ContentReference SlideImage { get; set; }

    [Display(Order = 50)] public virtual string AltText { get; set; }

    [Display(Order = 60)] public virtual bool ImageOnLeft { get; set; }

    [Display(Order = 70)] public virtual string PagingText { get; set; }
}