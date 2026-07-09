using EPiServer.ServiceLocation;
using Ericsson.Core.Models.Pages;
using Ericsson.Core.Services.Interfaces.Configuration;

namespace Ericsson.Core.Helpers;

public static class SiteSettingHelpers
{
    public static ISettingRepository SettingRepository = ServiceLocator.Current.GetInstance<ISettingRepository>();
    public static SiteSettingsPage CurrentSiteSetting => SettingRepository.SiteSettings;
}