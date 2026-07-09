using EPiServer.Core;
using EPiServer.Web;
using Ericsson.Core.Models.Pages;
using System.Collections.Generic;

namespace Ericsson.Core.Services.Interfaces.Configuration
{
    public interface ISettingRepository
    {
        /// <summary>
        /// Gets the current site definition.
        /// </summary>
        SiteDefinition CurrentSite { get; }

        /// <summary>
        /// Gets the name of the current site.
        /// </summary>
        string CurrentSiteName { get; }

        /// <summary>
        /// Gets the current site setting page. Warning: This method will throw exception if HttpContext is not available.
        /// Avoid using this method, unless you are sure that it is not going to be called in a background thread.
        /// </summary>
        /// <exception cref="SiteSettingsPageNotFoundException"></exception>
        SiteSettingsPage SiteSettings { get; }

        /// <summary>
        /// Gets settings for a specific site
        /// </summary>
        /// <exception cref="SiteSettingsPageNotFoundException"></exception>
        SiteSettingsPage GetSiteSettingsForSite(ContentReference startPageLink);

        /// <summary>
        /// Get site setting of global site (5)
        /// </summary>
        /// <returns></returns>
        public SiteSettingsPage GetGlobalSiteSettings();

        /// <summary>
        /// Gets settings for a specific content
        /// </summary>
        /// <exception cref="SiteSettingsPageNotFoundException"></exception>
        /// <exception cref="StartPageNotFoundException"></exception>
        SiteSettingsPage GetSiteSettingsForContent(ContentReference content);

        /// <summary>
        /// Gets the current site host URL.
        /// </summary>
        string SiteUrl { get; }

        /// <summary>
        /// Gets the current site startpage.
        /// </summary>
        StartPage StartPage { get; }

        string GetApiGatewayRedirectUrl();
    }
}