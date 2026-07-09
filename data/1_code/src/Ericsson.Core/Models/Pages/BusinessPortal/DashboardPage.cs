using System.ComponentModel.DataAnnotations;
using EPiServer.Core;
using EPiServer.DataAnnotations;
using Ericsson.Core.Models.Pages.Abstractions;
using static Ericsson.Core.Global;

namespace Ericsson.Core.Models.Pages.BusinessPortal
{
    [ContentType(DisplayName = "eBusiness Portal - Dashboard", GUID = "CB3F6CF8-66E9-4A5F-89CF-067BC351CC85",
        Order = 25,
        GroupName = TypeGroupNames.BusinessPortal)]
    [SiteImageUrl(StaticGraphicsFolderPath + "default-icon.png")]
    public class DashboardPage : PublicContentPage
    {
        [CultureSpecific]
        [Display(Name = "Content Area 1", Order = 10, GroupName = TabGroupNames.Content)]
        public virtual ContentArea ContentArea1 { get; set; }

        [CultureSpecific]
        [Display(Name = "Content Area 2", Order = 20, GroupName = TabGroupNames.Content)]
        public virtual ContentArea ContentArea2 { get; set; }

        [CultureSpecific]
        [Display(Name = "Content Area 3", Order = 30, GroupName = TabGroupNames.Content)]
        public virtual ContentArea ContentArea3 { get; set; }

        [CultureSpecific]
        [Display(Name = "Content Area 4", Order = 40, GroupName = TabGroupNames.Content)]
        public virtual ContentArea ContentArea4 { get; set; }

        #region Hidden Property

        [ScaffoldColumn(false)]
        public override string Heading { get; set; }

        [ScaffoldColumn(false)]
        public override string Preamble { get; set; }

        [ScaffoldColumn(false)]
        public override XhtmlString MainBody { get; set; }

        #endregion
    }
}