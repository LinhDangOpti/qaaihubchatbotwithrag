using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using EPiServer.Core;
using EPiServer.DataAbstraction;
using EPiServer.DataAnnotations;
using EPiServer.Shell.ObjectEditing;
using EPiServer.SpecializedProperties;
using EPiServer.Web;
using Ericsson.Core.Business.Attributes;
using Ericsson.Core.Business.Validations;
using Ericsson.Core.Models.Interfaces;
using Ericsson.Core.Models.Pages;
using static Ericsson.Core.Global;

namespace Ericsson.Core.Models.Blocks
{
    [ContentType(DisplayName = "Expanding highlight block", GUID = "B6555306-DC6E-4348-8E59-72097588A750",
        Description = "",
        Order = 40,
        GroupName = TypeGroupNames.Content)]
    [SiteImageUrl(StaticGraphicsFolderPath + "counter-ticker-block.png")]
    [AvailableForContentArea(ContentType = typeof(StartPage))]
    public class ExpandingHighlightBlock : SiteBlockData, IFullWidthBlock
    {
        public const int MaxItems = ExpandingHighlightBlockValidation.MaxItems;
        public const int MinItems = ExpandingHighlightBlockValidation.MinItems;

        [CultureSpecific]
        [ListItems(MinItems, MaxItems,
            ErrorMessage = "'Expanding highlight items detail' must contain 3 or 4 items.")]
        public virtual IList<ExpandingHighlightItemBlock> ExpandingHighlightItems { get; set; }

        [SelectOne(SelectionFactoryType = typeof(ExpandingIndexSelectFactory))]
        public virtual int ActiveIndex { get; set; }

        public override void SetDefaultValues(ContentType contentType)
        {
            base.SetDefaultValues(contentType);
            ActiveIndex = 1;
        }
    }

    public class ExpandingIndexSelectFactory : ISelectionFactory
    {
        public IEnumerable<ISelectItem> GetSelections(ExtendedMetadata metadata)
        {
            return Enumerable.Range(1, ExpandingHighlightBlock.MaxItems)
                .Select(index => new SelectItem {Text = index.ToString(), Value = index});
        }
    }

    [ContentType(DisplayName = "Expanding highlight item block", GUID = "1b8d98ba-c7f8-4907-a499-24c195d71179",
        Description = "",
        Order = 40,
        GroupName = Global.TypeGroupNames.Content, AvailableInEditMode = false)]
    public class ExpandingHighlightItemBlock : SiteBlockData
    {
        [Required]
        [CultureSpecific]
        [Display(Order = 100)]
        public virtual string Title { get; set; }

        [CultureSpecific]
        [Display(Order = 200)]
        public virtual string SubTitle { get; set; }

        [UIHint(UIHint.Textarea)]
        [CultureSpecific]
        [Display(Order = 300)]
        public virtual string Description { get; set; }

        [Required]
        [CultureSpecific]
        [Display(Order = 400)]
        public virtual LinkItem Link { get; set; }

        [Required]
        [UIHint(Qbank.Connector.Core.Web.UIHint.QBankMedia)]
        [CultureSpecific]
        [Display(Order = 500)]
        public virtual ContentReference Image { get; set; }

        [CultureSpecific]
        [Display(Order = 600)]
        [Required]
        public virtual string ImageAltText { get; set; }
    }
}