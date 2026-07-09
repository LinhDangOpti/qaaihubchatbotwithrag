using EPiBootstrapArea;
using EPiServer.Core;
using EPiServer.DataAbstraction;
using EPiServer.DataAnnotations;
using Ericsson.Core.Business.Attributes;
using Ericsson.Core.Models.Pages;
using Ericsson.Core.Services.Search;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using static Ericsson.Core.Global;

namespace Ericsson.Core.Models.Blocks
{
    [ContentType(DisplayName = "Search Block",
        GUID = "90e6fd8f-b7a6-4adb-83ba-60ae816cc847",
        Description = @"Used for adding a auto complete search box with filter based on choosen visible market,internal tags, content type, category tag and root folder",
        Order = 40,
        GroupName = TypeGroupNames.Specialized)]
    [DefaultDisplayOption(ContentAreaTags.HalfWidth)]
    [DefaultDisplayOptionForTag(RenderingTags.FeaturedTemplate, ContentAreaTags.HalfWidth)]
    [SiteImageUrl(StaticGraphicsFolderPath + "generic-search-autocomplete-block.jpg")]
    [Access(Roles = AuthorizationRoleGroup.AdminGroup)]
    public class GenericSearchBlock : SiteBlockData, IUsingFindTagFilter
    {
        #region Content Tab

        [Display(Name = "Root search",
            Description = "Contents to be searched must under this folder",
            GroupName = TabGroupNames.Content, Order = 100)]
        public virtual ContentReference SearchRoot { get; set; }

        [Display(Name = "Include sub folders",
            Description = "Checked for search all folder under root folder",
            GroupName = TabGroupNames.Content, Order = 150)]
        public virtual bool IncludeSubfolder { get; set; }

        [Display(Name = "Use page name as search parameter", Order = 250, GroupName = TabGroupNames.Content)]
        public virtual bool UsingNameForSearch { get; set; }

        [Display(Name = "Number of items", GroupName = TabGroupNames.Content, Order = 300)]
        public virtual int NumberOfShowingItems { get; set; }

        [Display(Name = "Content type tag", GroupName = TabGroupNames.Content, Order = 400)]
        [AllowedTypes(typeof(TagPage))]
        [ContentTypeContainerReference]
        public virtual IList<ContentReference> ContentTypeTags { get; set; }

        [Display(Name = "Category tag", GroupName = TabGroupNames.Content, Order = 500)]
        [AllowedTypes(typeof(TagPage))]
        [CategoryContainerReference]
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
        public virtual IList<ContentReference> InternalTags { get; set; }

        [CultureSpecific]
        [Display(Name = "Search label", Order = 900, GroupName = TabGroupNames.Content)]
        public virtual string SearchLabel { get; set; }

        #endregion

        #region Hidden

        [ScaffoldColumn(false)]
        [CultureSpecific]
        public virtual bool UsingTitleForSearch { get; set; }

        [ScaffoldColumn(false)]
        [CultureSpecific]
        public virtual int NumberOfItems { get; set; }

        #endregion
        public override void SetDefaultValues(ContentType contentType)
        {
            SearchLabel = "Search";
            NumberOfShowingItems = 10;
            IncludeSubfolder = true;
            base.SetDefaultValues(contentType);
        }
    }
}