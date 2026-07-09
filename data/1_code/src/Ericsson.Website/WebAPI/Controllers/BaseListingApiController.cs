using EPiServer;
using EPiServer.ServiceLocation;
using Ericsson.Core.Models.Pages;
using Ericsson.Core.Services.Interfaces.Configuration;
using Ericsson.Website.WebAPI.Attributes;
using Ericsson.Website.WebApi.Controllers;

namespace Ericsson.Website.WebAPI.Controllers
{
    [LanguageSwitcher]
    public abstract class BaseListingApiController : BaseApiController
    {
        protected readonly IContentRepository ContentRepository = ServiceLocator.Current.GetInstance<IContentRepository>();
        protected readonly ISettingRepository SettingRepository = ServiceLocator.Current.GetInstance<ISettingRepository>();

        protected SiteSettingsPage SettingsPage => SettingRepository.SiteSettings;
    }
}
