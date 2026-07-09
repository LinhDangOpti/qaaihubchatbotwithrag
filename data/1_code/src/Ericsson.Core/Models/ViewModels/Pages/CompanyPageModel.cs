using System;
using System.Collections.Generic;
using Ericsson.Core.Models.Pages;
using Ericsson.Core.Models.ViewModels.Pages.Marketplaces;
using Ericsson.Core.Services.Interfaces.Configuration;

namespace Ericsson.Core.Models.ViewModels.Pages
{
    public class CompanyPageModel : PageViewModel<CompanyPage>
    {
        public ICollection<BadgeViewModel> Badges { get; set; } = new HashSet<BadgeViewModel>();

        public string BadgeInformationUrl { get; set; }

        public ICollection<Tuple<string, string, int>> Catalogues { get; set; }

        public ISettingRepository SettingRepository { get; set; }

        public CompanyPageModel(CompanyPage currentPage) : base(currentPage)
        {
        }
    }
}