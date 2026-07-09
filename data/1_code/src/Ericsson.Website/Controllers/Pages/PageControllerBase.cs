using EPiServer;
using EPiServer.ServiceLocation;
using EPiServer.Web.Mvc;
using EPiServer.Web.Routing;
using Ericsson.Core.Business;
using Ericsson.Core.Models.Pages.Abstractions;
using Ericsson.Core.Models.ViewModels.Layouts;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.OpenIdConnect;
using Microsoft.AspNetCore.Mvc;

namespace Ericsson.Website.Controllers.Pages
{
    /// <summary>
    /// All controllers that renders pages should inherit from this class so that we can 
    /// apply action filters, such as for output caching site wide, should we want to.
    /// </summary>
    public abstract class PageControllerBase<T> : PageController<T>, IModifyLayout
        where T : SitePageData
    {
        protected UrlResolver urlResolver = ServiceLocator.Current.GetInstance<UrlResolver>();
        protected IContentRepository contentRepository = ServiceLocator.Current.GetInstance<IContentRepository>();

        /// <summary>
        /// Signs out the current user and redirects to the Index action of the same controller.
        /// </summary>
        /// <remarks>
        /// There's a log out link in the footer which should redirect the user to the same page. 
        /// As we don't have a specific user/account/login controller but rely on the login URL for 
        /// forms authentication for login functionality we add an action for logging out to all
        /// controllers inheriting from this class.
        /// </remarks>
        public ActionResult Logout()
        {
            return SignOut(
                new AuthenticationProperties { RedirectUri = Url.Action("Index") },
                CookieAuthenticationDefaults.AuthenticationScheme,
                OpenIdConnectDefaults.AuthenticationScheme);
        }

        public virtual void ModifyLayout(LayoutModel layoutModel, PublicContentPage currentPage)
        {
            var page = PageContext.Page as SitePageData;
            if (page != null)
            {
                //layoutModel.HideHeader = page.HideSiteHeader;
                //layoutModel.HideFooter = page.HideSiteFooter;
            }
        }
    }
}