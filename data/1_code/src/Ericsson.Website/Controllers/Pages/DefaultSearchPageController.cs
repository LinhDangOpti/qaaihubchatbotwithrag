using EPiServer.Forms.Core.Data.Internal;
using Ericsson.Configuration;
using Ericsson.Core.Business;
using Ericsson.Core.Helpers;
using Ericsson.Core.Models.Pages;
using Ericsson.Core.Models.ViewModels.Pages;
using Ericsson.Core.Services.Interfaces.Logging;
using Ericsson.Core.WebApi.Interfaces;
using Ericsson.GstSearch;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Ericsson.Website.Controllers.Pages
{
    /// <summary>
    /// Controller for Default Search Page
    /// </summary>
    /// <seealso cref="DefaultSearchPage" />
    public class DefaultSearchPageController : PublicPageControllerBase<DefaultSearchPage>
    {
        private readonly IWebsiteLogger _websiteLogger;
        private readonly IHttpClientHelper<Core.WebApi.ClientTypes.Ebiz> _httpClientHelper;
        private readonly EbusinessConfiguration _ebusinessConfiguration;

        public DefaultSearchPageController(IWebsiteLogger websiteLogger, IHttpClientHelper<Core.WebApi.ClientTypes.Ebiz> httpClientHelper, EbusinessConfiguration ebusinessConfiguration)
        {
            _websiteLogger = websiteLogger;
            _httpClientHelper = httpClientHelper;
            _ebusinessConfiguration = ebusinessConfiguration;
        }

        [CacheControlFilter]
        public ActionResult Index(DefaultSearchPage currentPage)
        {
            var model = new PageViewModel<DefaultSearchPage>(currentPage);
            if (currentPage.SearchProvider == typeof(GstSearchProvider).FullName)
            {
                var userApps = GetUserApplications();
                ViewBag.AllEbizApplications = userApps;
                return View("GstSearchpage", model);
            }

            return View("DefaultSearchpage", model);
        }

        /// <summary>
        /// Gets the user applications (all) from Ebiz API.
        /// </summary>
        /// <returns></returns>
        private IEnumerable<Core.WebApi.Models.Service.Application> GetUserApplications()
        {
            var applications = new List<Core.WebApi.Models.Service.Application>();

            // This list is available only if user is logged in
            if (HttpContext.User.Identity.IsAuthenticated)
            {
                // Check if there is a cached list in user's session, if it has, return it.
                if (HttpContext.Session.Get<List<Core.WebApi.Models.Service.Application>>("AllEbizApplications") is List<Core.WebApi.Models.Service.Application> allApps)
                {
                    return allApps;
                }

                // Execute Ebiz API to retrieve all user's applications
                var username = BusinessPortalApiHelper.EncryptForUri(HttpContext.User.Identity.Name, _ebusinessConfiguration.EncryptionKey);
                var apiConfig = BusinessPortalApiHelper.GetApiConfiguration(ApiServices.AllApplicationListFeed);
                apiConfig.RequestUri = string.Format(apiConfig.BaseAddress, username);

                try
                {
                    var data = Task.Run(async () =>
                        await _httpClientHelper.Get<Core.WebApi.Models.Service.Application[]>(apiConfig)
                    ).Result;
                    if (data != null)
                        applications.AddRange(data);
                    HttpContext.Session.Set("AllEbizApplications", applications);
                }
                catch (Exception ex)
                {
                    _websiteLogger.Error(ex, $"Cannot retrieve all application list for user: {HttpContext.User.Identity.Name}");
                }
            }

            return applications;
        }
    }
}