using EPiBootstrapArea;
using EPiServer.DataAnnotations;
using System.ComponentModel.DataAnnotations;
using EPiServer.Web;
using static Ericsson.Core.Global;
using EPiServer.Core;
using Ericsson.Core.Business.Attributes;
using Ericsson.Core.Models.Pages;
using System.Collections.Generic;
using EPiServer.DataAbstraction;

namespace Ericsson.Core.Models.Blocks;

[ContentType(
    GUID = "F1D83A7E-DBF9-429C-872C-B738036449D6",
    Order = 15,
    GroupName = TypeGroupNames.Listing)]
[SiteImageUrl(StaticGraphicsFolderPath + "generic-feed-block.png")]
[DefaultDisplayOption(ContentAreaTags.HalfWidth)]
public class EventBlock : SiteBlockData
{
    [UIHint("LargeTextBox")]
    [CultureSpecific]
    [Display(Name = "Heading", Order = 100, GroupName = TabGroupNames.Content)]
    public virtual string Heading { get; set; }

    [CultureSpecific]
    [UIHint(UIHint.Textarea)]
    [Display(Name = "Preamble", GroupName = TabGroupNames.Content, Order = 200)]
    public virtual string Preamble { get; set; }

    [CultureSpecific]
    [Display(Name = "Number of items", GroupName = TabGroupNames.Content, Order = 300)]
    public virtual int NumberOfItems { get; set; }

    [CultureSpecific]
    [Display(Name = "Category tag", GroupName = TabGroupNames.Content, Order = 400)]
    [AllowedTypes(typeof(TagPage))]
    [CategoryContainerReference]
    [TagRestriction(IsCategoryTagAllowed = true)]
    public virtual IList<ContentReference> CategoryTags { get; set; }

    [CultureSpecific]
    [Display(Name = "Market tag", Order = 500, GroupName = TabGroupNames.Content)]
    [AllowedTypes(typeof(MarketTagPage))]
    [MarketContainerReference]
    public virtual IList<ContentReference> MarketTags { get; set; }

    [CultureSpecific]
    [Display(Name = "Internal tag", Order = 600, GroupName = TabGroupNames.Content)]
    [AllowedTypes(typeof(TagPage))]
    [InternalTagContainerReference]
    [TagRestriction(IsInternalTagAllowed = true)]
    public virtual IList<ContentReference> InternalTags { get; set; }

    #region hidden

    public override bool ShouldRender => NumberOfItems > 0;

    #endregion

    public override void SetDefaultValues(ContentType contentType)
    {
        base.SetDefaultValues(contentType);
        NumberOfItems = 5;
    }
}