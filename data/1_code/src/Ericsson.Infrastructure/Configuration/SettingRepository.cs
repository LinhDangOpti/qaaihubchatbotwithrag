using EPiServer;
using EPiServer.Core;
using EPiServer.Web;
using EPiServer.Web.Routing;
using Ericsson.Core.Models.Pages;
using Ericsson.Core.Services.Interfaces.Caching;
using Ericsson.Core.Services.Interfaces.Configuration;
using System.Linq;
using System.Threading;
using Ericsson.Core.Services.Implementations.Caching;
using Microsoft.AspNetCore.Http;

namespace Ericsson.Infrastructure.Configuration
{
    public class SettingRepository : ISettingRepository
    {
        private readonly IContentLoader _contentLoader;
        private readonly IWebsiteCache _websiteCache;
        private readonly ISiteDefinitionResolver _siteDefinitionResolver;
        
        /// <summary>
        /// Indicate global site start page content reference, we id hard-code it because it never change or almost no reason to change
        /// </summary>
        public readonly ContentReference GlobalStartPage = new(5);

        public SettingRepository(
            IContentLoader contentLoader,
            ISiteDefinitionResolver siteDefinitionResolver,
            ICachingProviderFactory cachingProviderFactory)
        {
            _contentLoader = contentLoader;
            _websiteCache = cachingProviderFactory.Create();
            _siteDefinitionResolver = siteDefinitionResolver;
        }
        #region Properties

        /// <summary>
        /// Gets the current site definition.
        /// </summary>
        /// <value>
        /// The current site definition.
        /// </value>
        public SiteDefinition CurrentSite => SiteDefinition.Current;

        /// <summary>
        /// Gets the name of the current site.
        /// </summary>
        public string CurrentSiteName => SiteDefinition.Current.Name;

        /// <summary>
        /// Gets the current site startpage.
        /// </summary>
        public StartPage StartPage
        {
            get
            {
                return ContentReference.StartPage.ID != 0 ? _contentLoader.Get<StartPage>(ContentReference.StartPage) : null;
            }
        }

        /// <summary>
        /// Gets the current site setting page. Warning: This method will throw exception if HttpContext is not available.
        /// Avoid using this method, unless you can sure that it is not going to be called from background thread.
        /// </summary>
        public SiteSettingsPage SiteSettings
        {
            get
            {
                var uiCurrentCulture = Thread.CurrentThread.CurrentCulture.ToString();
                var cachekey = $"SiteSettingsPage-{CurrentSiteName}-{uiCurrentCulture}";
                var siteSettingsPage = _websiteCache.Get(cachekey) as SiteSettingsPage;

                if (siteSettingsPage == null && StartPage != null)
                {
                    siteSettingsPage = GetSiteSettingsForSite(StartPage.ContentLink);
                    _websiteCache.Insert(cachekey, siteSettingsPage, _websiteCache.GetCacheEvictionPolicy());
                }

                if (siteSettingsPage == null)
                {
                    throw new SiteSettingsPageNotFoundException();
                }

                return siteSettingsPage;
            }
        }
        
        public SiteSettingsPage GetGlobalSiteSettings()
        {
            return GetSiteSettingsForSite(GlobalStartPage);

        }

        public SiteSettingsPage GetSiteSettingsForSite(ContentReference startPageLink)
        {
            var siteSettingsPage = _contentLoader.GetChildren<SiteSettingsPage>(startPageLink,
                new LoaderOptions().Add(LanguageLoaderOption.FallbackWithMaster())).FirstOrDefault();
            if (siteSettingsPage == null)
            {
                throw new SiteSettingsPageNotFoundException();
            }

            return siteSettingsPage;
        }

        public SiteSettingsPage GetSiteSettingsForContent(ContentReference content)
        {
            // Get site definition of current content
            var site = _siteDefinitionResolver.GetByContent(content, true);
            if (ContentReference.IsNullOrEmpty(site?.StartPage))
            {
                throw new StartPageNotFoundException(site);
            }

            return GetSiteSettingsForSite(site.StartPage);
        }

        public string GetApiGatewayRedirectUrl()
        {
            if (SiteSettings == null)
            {
                return null;
            }

            return SiteSettings.ApiGatewayDownRedirectUrl != null && !SiteSettings.ApiGatewayDownRedirectUrl.IsEmpty()
                        ? UrlResolver.Current.GetUrl(new UrlBuilder(SiteSettings.ApiGatewayDownRedirectUrl.ToString()), ContextMode.Default) : null;
        }


        /// <summary>
        /// Gets the current site host URL.
        /// </summary>
        public string SiteUrl => SiteDefinition.Current.SiteUrl.ToString();

        #endregion

    }
}