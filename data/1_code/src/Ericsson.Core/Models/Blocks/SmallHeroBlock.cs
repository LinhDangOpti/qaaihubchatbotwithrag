using EPiServer;
using EPiServer.DataAnnotations;
using EPiServer.Web;
using System.ComponentModel.DataAnnotations;
using Ericsson.Core.Business.Attributes;
using Ericsson.Core.Business.EditorDescriptors;
using static Ericsson.Core.Global;

namespace Ericsson.Core.Models.Blocks
{
    [ContentType(DisplayName = "Small hero", GUID = "37c9aa71-c213-4f04-aa67-8f6aeb686419", Description = "Small hero section on a page.",
        Order = 40,
        GroupName = TypeGroupNames.Heros)]
    [SiteImageUrl(StaticGraphicsFolderPath + "small-hero-block.png")]
    public class SmallHeroBlock : BaseHeroBlock
    {
        [CultureSpecific]
        [Display(GroupName = TabGroupNames.Content, Order = 120)]
        public virtual bool UseHeroH1 { get; set; }

        [CultureSpecific]
        [UIHint(UIHint.Textarea)]
        [TextareaStyles(TextAreaStyleConstant.MediumTextAreaStyling)]
        [Display(Name = "Short capturing text, max 110 characters.", GroupName = TabGroupNames.Content, Order = 150)]
        public virtual string Preamble { get; set; }

        [UIHint(MediumTextBoxEditorDescriptor.MediumTextBox)]
        [CultureSpecific]
        [Display(Name = "Button link", GroupName = TabGroupNames.Content, Order = 170)]
        public virtual Url ButtonLink { get; set; }

        [UIHint(MediumTextBoxEditorDescriptor.MediumTextBox)]
        [Searchable(false)]
        [CultureSpecific]
        [Display(GroupName = TabGroupNames.Content, Order = 180)]
        [StringLength(35)]
        public virtual string ButtonText { get; set; }
    }
}