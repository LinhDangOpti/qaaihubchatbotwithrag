using EPiServer.Core;
using EPiServer.DataAbstraction;
using EPiServer.DataAnnotations;
using Ericsson.Core.Models.Pages.Abstractions;
using System.ComponentModel.DataAnnotations;
using Ericsson.Core.Business.Attributes;
using Ericsson.Core.Models.Blocks;
using Ericsson.Core.Models.Blocks.Quote;
using Ericsson.Core.Models.Interfaces;
using static Ericsson.Core.Global;
using System.Collections.Generic;

namespace Ericsson.Core.Models.Pages
{
    [ContentType(DisplayName = "Tag", GUID = "35ef0b95-500a-49b4-8c24-c9228ebcacdc",
        Description = "Tag used for categorizing content",
        Order = 60,
        GroupName = TypeGroupNames.Specialized)]
    [SiteImageUrl(StaticGraphicsFolderPath + "tag-page.jpg")]
    public class TagPage : PublicContentPage, IListingPage
    {
        [Display(GroupName = TabGroupNames.Content, Order = 300, Name = "Preamble")]
        public override string Preamble { get; set; }

        [Display(GroupName = TabGroupNames.Content, Order = 400, Name = "Main body")]
        [XhtmlStringNotAllowedBlockTypesForListPageTypes]
        public override XhtmlString MainBody { get; set; }

        [Display(Name = "Editorial highlights", GroupName = TabGroupNames.Content, Order = 500)]
        [AllowedTypes(typeof(PublicContentPage))]
        [MaxItems(5)]
        public virtual ContentArea FeaturedBlogs { get; set; }

        #region hidden Properties

        [ScaffoldColumn(false)]
        public override ContentReference CanonicalLink { get; set; }

        #endregion

        public override void SetDefaultValues(ContentType contentType)
        {
            base.SetDefaultValues(contentType);
            VisibleInMenu = false;
            SearchEngineVisibility = RobotConfiguration.NoindexNofollow;
        }

        public IList<string> ParametersToKeep => new List<string>() { "Page" };
        public IList<string> FollowParameters => new List<string>() { "Page" };
    }
}