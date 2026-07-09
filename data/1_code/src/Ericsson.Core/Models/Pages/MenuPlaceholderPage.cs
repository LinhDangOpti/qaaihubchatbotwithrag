using EPiServer.DataAbstraction;
using EPiServer.DataAnnotations;
using Ericsson.Core.Models.Interfaces;
using Ericsson.Core.Models.Pages.Abstractions;
using System;
using System.ComponentModel.DataAnnotations;
using static Ericsson.Core.Global;

namespace Ericsson.Core.Models.Pages
{
    [ContentType(DisplayName = "Menu placeholder", GUID = "aa145221-eec2-49b4-ac23-6f52465621e3", Description = "Root node for the mega menu.",
        Order = 20,
        GroupName = TypeGroupNames.Navigation)]
    [SiteImageUrl(StaticGraphicsFolderPath + "placeholder-icon.png")]
    [AvailableContentTypes(Include = new Type[] { typeof(MenuItemPage) }, Exclude = new Type[] { typeof(MenuSubItemPage) })]
    public class MenuPlaceholderPage : SitePageData, IPlaceholder
    {
        [ScaffoldColumn(false)]
        public override bool IndexingDisabled { get; set; }

        [ScaffoldColumn(false)]
        public override bool ExcludeFromSiteMap { get; set; }
        public override void SetDefaultValues(ContentType contentType)
        {
            base.SetDefaultValues(contentType);
            IndexingDisabled = true;
            VisibleInMenu = false;
        }
    }
}