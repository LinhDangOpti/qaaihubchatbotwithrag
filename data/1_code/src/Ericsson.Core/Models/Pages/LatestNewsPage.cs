using EPiServer.Core;
using EPiServer.DataAnnotations;
using Ericsson.Core.Models.Pages.Abstractions;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using EPiServer;
using Ericsson.Core.Business.Attributes;
using Ericsson.Core.Models.Interfaces;

namespace Ericsson.Core.Models.Pages
{
    [ContentType(DisplayName = "Latest news", GUID = "2cdfc852-cf34-8ed5-ab7c-0a56235c8bbd", Description = "Provides listing for news & press releases",
        Order = 25,
        GroupName = Global.TypeGroupNames.Listing)]
    [SiteImageUrl(Global.StaticGraphicsFolderPath + "document-icon.png")]
    public class LatestNewsPage : PublicContentPage, IListingPage, IShareLinksPage
    {
        #region Content Tab

        [CultureSpecific]
        [Display(Name = "Subscribe to press releases", Order = 200, GroupName = Global.TabGroupNames.Content,
            Description = "Fetched page will be linked to 'Subscribe to press releases' link on frontend.")]
        public virtual Url SubscribeToPressReleases { get; set; }

        #endregion

        #region hidden properties

        [ScaffoldColumn(false)]
        [NotShowInTranslationView]
        public override string Preamble { get; set; }

        [ScaffoldColumn(false)]
        [NotShowInTranslationView]
        public override XhtmlString MainBody { get; set; }

        [ScaffoldColumn(false)]
        public override PageReference ContentTypeTag { get; set; }

        [ScaffoldColumn(false)]
        public override IList<ContentReference> MarketVisible { get; set; }

        [ScaffoldColumn(false)]
        public override bool ShowLeftMenu { get; set; }

        [ScaffoldColumn(false)]
        public override bool ShowSectionTopMenuChild { get; set; }

        [ScaffoldColumn(false)]
        public override bool ShowSectionTopMenu { get; set; }

        [ScaffoldColumn(false)]
        public override bool HideInThisSubMenu { get; set; }

        [ScaffoldColumn(false)]
        public override bool ShowSubPagesInTopMenu { get; set; }

        [ScaffoldColumn(false)]
        public override ContentReference CanonicalLink { get; set; }


        #endregion

        public IList<string> ParametersToKeep => new List<string>() { "PageNum"};
        public IList<string> FollowParameters => new List<string>() { "PageNum" };
    }
}