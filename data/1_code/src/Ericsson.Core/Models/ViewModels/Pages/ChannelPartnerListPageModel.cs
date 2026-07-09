using System.Collections.Generic;
using EPiServer.Shell.ObjectEditing;
using Ericsson.Core.Models.Pages;

namespace Ericsson.Core.Models.ViewModels.Pages
{
    public class ChannelPartnerListPageModel : PageViewModel<ChannelPartnerListPage>
    {
        public IEnumerable<ChannelPartnerPage> Partners { get; set; }
        public IEnumerable<SelectItem> Locations { get; set; }
        public IEnumerable<SelectItem> ProductAreas { get; set; }
        public ChannelPartnerListPageModel(ChannelPartnerListPage currentPage) : base(currentPage)
        {
        }
    }
}