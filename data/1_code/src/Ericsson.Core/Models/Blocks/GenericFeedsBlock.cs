using EPiBootstrapArea;
using EPiServer;
using EPiServer.Core;
using EPiServer.DataAbstraction;
using EPiServer.DataAnnotations;
using EPiServer.Web;
using Ericsson.Core.Business.Attributes;
using Ericsson.Core.Models.Pages;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using EPiServer.SpecializedProperties;
using Ericsson.Core.Business.EditorDescriptors;
using Ericsson.Core.Models.Interfaces;
using static Ericsson.Core.Global;

namespace Ericsson.Core.Models.Blocks
{
    [ContentType(DisplayName = "Generic feeds", GUID = "62EC5841-B43E-25ED-DEF2-254761A98541",
        Description = "Used for adding a feed that fetches based on choosen content type and category tag. ",
        Order = 20,
        GroupName = TypeGroupNames.Listing)]
    [SiteImageUrl(StaticGraphicsFolderPath + "generic-feed-block.png")]
    [DefaultDisplayOption(ContentAreaTags.HalfWidth)]
    [DefaultDisplayOptionForTag(RenderingTags.FeaturedTemplate, ContentAreaTags.HalfWidth)]
    public class GenericFeedsBlock : SiteBlockData, IHasWordCloud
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
        [Display(GroupName = TabGroupNames.Content, Order = 250)]
        public virtual bool ShowListingPreamble { get; set; }

        [CultureSpecific]
        [Display(Name = "Number of items", GroupName = TabGroupNames.Content, Order = 300)]
        public virtual int NumberOfItems { get; set; }

        [CultureSpecific]
        [Display(Name = "Content type tag", GroupName = TabGroupNames.Content, Order = 400)]
        [AllowedTypes(typeof(TagPage))]
        [ContentTypeContainerReference]
        [TagRestriction(IsContentTypeTagAllowed = true)]
        public virtual IList<ContentReference> ContentTypeTags { get; set; }

        [CultureSpecific]
        [Display(Name = "Category tag", GroupName = TabGroupNames.Content, Order = 500)]
        [AllowedTypes(typeof(TagPage))]
        [CategoryContainerReference]
        [TagRestriction(IsCategoryTagAllowed = true)]
        public virtual IList<ContentReference> CategoryTags { get; set; }

        [CultureSpecific]
        [Display(Name = "Market tag", Order = 600, GroupName = TabGroupNames.Content)]
        [AllowedTypes(typeof(MarketTagPage))]
        [MarketContainerReference]
        public virtual IList<ContentReference> MarketTags { get; set; }

        [CultureSpecific]
        [Display(Name = "Internal tag", Order = 700, GroupName = TabGroupNames.Content)]
        [AllowedTypes(typeof(TagPage))]
        [InternalTagContainerReference]
        [TagRestriction(IsInternalTagAllowed = true)]
        public virtual IList<ContentReference> InternalTags { get; set; }

        [UIHint(MediumTextBoxEditorDescriptor.MediumTextBox)]
        [CultureSpecific]
        [Display(Name = "Button link", Order = 800, Description = "Fetch internal page/media or add email address/URL for a link", GroupName = TabGroupNames.Content)]
        public virtual Url ButtonLink { get; set; }

        [UIHint(MediumTextBoxEditorDescriptor.MediumTextBox)]
        [CultureSpecific]
        [Display(Order = 900, GroupName = TabGroupNames.Content)]
        [StringLength(35)]
        public virtual string ButtonText { get; set; }
        
        [CultureSpecific]
        [Display(Name = "Word ranking", GroupName = TabGroupNames.Content, Order = 9000)]
        [BackingType(typeof(PropertyStringList))]
        [UIHint("SeparatedString")]
        public virtual IEnumerable<string> WordCloudList { get; set; }

        /// <summary>
        /// Sets the default property values on the content data.
        /// </summary>
        /// <param name="contentType">Type of the content.</param>
        /// <remarks>
        /// Override this method if you want to set custom default values.
        /// </remarks>
        public override void SetDefaultValues(ContentType contentType)
        {
            base.SetDefaultValues(contentType);
            NumberOfItems = 5;
            ShowListingPreamble = false;
        }

    }
}