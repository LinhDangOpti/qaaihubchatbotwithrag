using EPiServer.ServiceLocation;
using Ericsson.Core.Services.Interfaces.Configuration;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.DependencyInjection;
using Ericsson.Core.WebApi.Interfaces;

namespace Ericsson.Core.Business.Attributes
{
    public class ValidateCaptchaAttribute : ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            var settingRepo = filterContext.HttpContext.RequestServices.GetService<ISettingRepository>();
            if (settingRepo != null)
            {
                var siteSettings = settingRepo.SiteSettings;

                var captchaResponse = filterContext.HttpContext.Request.Form["cf-turnstile-response"];

                if (string.IsNullOrWhiteSpace(captchaResponse)) AddErrorAndRedirectToGetAction(filterContext);

                var apiHelper = ServiceLocator.Current.GetInstance<IApiHelper>();

                var validateResult = apiHelper.ValidateCaptcha(Global.CaptchaVerifyEndpoint, siteSettings.ReCaptchaSecretKey, captchaResponse);

                if (validateResult is not { Success: true }) AddErrorAndRedirectToGetAction(filterContext);
            }

            base.OnActionExecuting(filterContext);
        }

        private static void AddErrorAndRedirectToGetAction(ActionExecutingContext filterContext)
        {
            if (filterContext.Controller is Controller controller)
            {
                controller.TempData["InvalidCaptcha"] = "Invalid Captcha!";
                filterContext.Result = new RedirectToRouteResult(filterContext.RouteData.Values);
            }
        }
    }
}