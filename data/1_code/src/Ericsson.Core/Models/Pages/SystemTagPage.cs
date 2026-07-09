using EPiServer.Core;
using EPiServer.DataAnnotations;
using Ericsson.Core.Models.Pages.Abstractions;
using System.ComponentModel.DataAnnotations;
using static Ericsson.Core.Global;

namespace Ericsson.Core.Models.Pages
{
    [ContentType(DisplayName = "Channel partner product areas", GUID = "6f69acda-8d14-4669-9f32-3660ff4eb541",
        Description = "Tag page mainly used for filtering but not browsable, indexable or visible in sitemap.", 
        Order = 55,
        GroupName = TypeGroupNames.Specialized)]
    [AvailableContentTypes(Include = new[] { typeof(SystemTagPage) })]
    [SiteImageUrl(StaticGraphicsFolderPath + "system-tag-page.jpg")]
    public class SystemTagPage : SitePageData
    {
        public virtual PageReference Original { get; set; }

        public override bool VisibleInMenu
        {
            get => false;
        }

        public override bool IndexingDisabled
        {
            get => true;
            set { }
        }

        [ScaffoldColumn(false)]
        public override bool IncludeFeedbackToPage { get; set; }

    }
}