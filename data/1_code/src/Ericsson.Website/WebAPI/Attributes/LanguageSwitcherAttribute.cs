using System;
using EPiServer.Core;
using EPiServer.Globalization;
using EPiServer.ServiceLocation;
using Ericsson.Core.Helpers;
using Ericsson.Core.Services.Interfaces.Logging;
using Microsoft.AspNetCore.Mvc.Filters;

namespace Ericsson.Website.WebAPI.Attributes
{
    [AttributeUsage(AttributeTargets.Class)]
    public class LanguageSwitcherAttribute : ActionFilterAttribute
    {
        private IContentLanguageAccessor _contentLanguageAccessor;
        public const string LanguageParam = "lang";

        public override void OnActionExecuting(ActionExecutingContext context)
        {
            try
            {
                _contentLanguageAccessor = ServiceLocator.Current.GetInstance<IContentLanguageAccessor>();
                if (context.HttpContext.Request.Query.TryGetValue(LanguageParam, out var lang)
                    && !ContentLanguage.PreferredCulture.Name.Equals(lang, StringComparison.InvariantCultureIgnoreCase))
                {
                    _contentLanguageAccessor.SetPreferredCulture(lang);

                }
            }
            catch (Exception e)
            {
                ServiceLocator.Current.GetInstance<IWebsiteLogger>().Error(e, "switch language fail");
            }
            base.OnActionExecuting(context);
        }
    }
}