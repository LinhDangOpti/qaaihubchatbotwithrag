using EPiServer.DataAbstraction;
using EPiServer.DataAnnotations;
using Ericsson.Core.Models.Interfaces;
using Ericsson.Core.Models.Pages.Abstractions;
using System.ComponentModel.DataAnnotations;
using static Ericsson.Core.Global;

namespace Ericsson.Core.Models.Pages
{
    [ContentType(DisplayName = "Placeholder", GUID = "aa279721-b4db-49b4-bb60-6f83860903e3", Description = "Non public page used to group other pages.",
        Order = 30,
        GroupName = TypeGroupNames.Specialized)]
    [SiteImageUrl(StaticGraphicsFolderPath + "placeholder-icon.png")]
    public class PlaceholderPage : SitePageData, IPlaceholder
    {
        [ScaffoldColumn(false)]
        public override bool IndexingDisabled
        {
            get => true;
            set { }
        }

        public override void SetDefaultValues(ContentType contentType)
        {
            base.SetDefaultValues(contentType);
            IndexingDisabled = true;
            VisibleInMenu = false;
        }

        [ScaffoldColumn(false)]
        public override bool ExcludeFromSiteMap { get; set; }
    }
}