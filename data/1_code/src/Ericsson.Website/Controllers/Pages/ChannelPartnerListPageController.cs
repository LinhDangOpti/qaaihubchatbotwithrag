using System.Collections.Generic;
using System.Linq;
using EPiServer;
using EPiServer.Shell.ObjectEditing;
using Ericsson.Core.Business;
using Ericsson.Core.Business.Rendering;
using Ericsson.Core.Helpers;
using Ericsson.Core.Models.Pages;
using Ericsson.Core.Models.ViewModels.Pages;
using Ericsson.Core.Services.Interfaces.Configuration;
using Ericsson.Core.Services.Interfaces.Search;
using Microsoft.AspNetCore.Mvc;

namespace Ericsson.Website.Controllers.Pages
{
    public class ChannelPartnerListPageController : PublicPageControllerBase<ChannelPartnerListPage>
    {
        private readonly IFindHelper _findHelper;
        private readonly IContentRepository _contentRepository;
        private readonly ISettingRepository _settingRepository;

        public ChannelPartnerListPageController(IFindHelper findHelper, IContentRepository contentRepository, ISettingRepository settingRepository)
        {
            _findHelper = findHelper;
            _contentRepository = contentRepository;
            _settingRepository = settingRepository;
        }

        [CacheControlFilter]
        public ActionResult Index(ChannelPartnerListPage currentPage)
        {
            var partners = _findHelper.GetChannelPartners(string.Empty, string.Empty);

            var partnerCountries = partners.Select(x => x.Location).Distinct();

            ChannelPartnerListPageModel model = new ChannelPartnerListPageModel(currentPage)
            {
                Partners = partners,
                Locations = GetCountryListItems(partnerCountries).ToList(),
                ProductAreas = GetProductAreaListItems().ToList(),
            };

            return View($"{TemplateCoordinator.PagesFolder}{currentPage.PageTypeName}.cshtml", model);
        }

        private IEnumerable<SelectItem> GetProductAreaListItems()
        {
            var list = new List<SelectItem>();

            var container = _settingRepository.SiteSettings.ProductAreaTagContainer;

            if (container != null)
            {
                var pages = _contentRepository.GetChildren<SystemTagPage>(container);
                list.AddRange(pages.Select(page => new SelectItem { Text = page.Name, Value = page.Name }));
            }
            return list.OrderBy(i => i.Value);
        }

        private IEnumerable<SelectItem> GetCountryListItems(IEnumerable<string> partnerCountries)
        {
            return DataHelpers.GetCountrySelectItems().Where(x => partnerCountries.Contains(x.Value));
        }
    }
}