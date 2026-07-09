using EPiServer;
using EPiServer.Core;
using EPiServer.DataAbstraction;
using EPiServer.Find.Cms;
using EPiServer.Web.Routing;
using Ericsson.Core.Business.Extensions;
using Microsoft.AspNetCore.Http;
using System.Linq;
using System.Threading.Tasks;

namespace Ericsson.Infrastructure.Middleware
{
    /// <summary>
    /// Redirect to custom 404 page when encounter errors
    /// </summary>
    public class Custom404HandlerMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILanguageBranchRepository _languageBranchRepository;
        private readonly IUrlResolver _urlResolver;

        public Custom404HandlerMiddleware(RequestDelegate next, ILanguageBranchRepository languageBranchRepository, IUrlResolver urlResolver)
        {
            _next = next;
            _languageBranchRepository = languageBranchRepository;
            _urlResolver = urlResolver;
        }

        public async Task Invoke(HttpContext context)
        {
            await _next(context);
            if (context.Response.StatusCode == 404)
            {
                // Page is not found, we need to find other language versions of the page.
                string newUrl;

                HandleRequest(context.Request.Path.ToString(), out newUrl);

                if (!string.IsNullOrEmpty(newUrl))
                {
                    context.RedirectPermanent(newUrl);
                }
            }
        }

        public virtual void HandleRequest(string notFoundPath, out string foundRedirect)
        {
            // Get list of enable languages
            var enabledLanguages = _languageBranchRepository.ListEnabled();

            var segments = notFoundPath.Split('/');

            var requestedCulture = segments[1]; //404 requested language version

            foundRedirect = null;

            // Find available language version of page if any.
            if (enabledLanguages.Any() && enabledLanguages.FirstOrDefault(i => i.URLSegment == requestedCulture) != null)
            {
                foreach (var language in enabledLanguages)
                {
                    segments[1] = language.URLSegment; //change language of url segment to the enabled language

                    var newLocalPath = string.Join("/", segments);

                    var content = _urlResolver.Route(new UrlBuilder(newLocalPath)) as PageData;

                    if (content != null)
                    {
                        var masterLanguage = content.MasterLanguage;

                        var masterLanguageBranch = enabledLanguages.FirstOrDefault(i => i.Culture.Name == masterLanguage.Name);

                        segments[1] = masterLanguageBranch.URLSegment;

                        // Determine if the notfound is caused by requesting non-existing language version, or caused by something else.
                        // Check the published language versions of the content, if they already include the requested version, the 404 is caused by something else
                        var publishedLanguages = content.PublishedInLanguage();
                        if (publishedLanguages != null && !publishedLanguages.ContainsKey(requestedCulture))
                        {
                            foundRedirect = string.Join("/", segments);
                        }

                        break;
                    }
                }
            }
        }
    }
}
