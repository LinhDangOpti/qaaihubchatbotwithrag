using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Abstractions;
using Microsoft.AspNetCore.Mvc.ViewEngines;
using Microsoft.AspNetCore.Routing;
using System;

namespace Ericsson.Website.Helpers
{
    public class ViewFinder
    {
        private readonly ICompositeViewEngine _compositeViewEngine;
        private readonly IWebHostEnvironment _hostingEnvironment;
        private readonly IServiceProvider _serviceProvider;

        public ViewFinder(
            ICompositeViewEngine compositeViewEngine,
            IWebHostEnvironment hostingEnvironment,
            IServiceProvider serviceProvider)
        {
            _compositeViewEngine = compositeViewEngine;
            _hostingEnvironment = hostingEnvironment;
            _serviceProvider = serviceProvider;
        }

        public void Find(string viewName, bool partial, out ActionContext actionContext, out ViewEngineResult viewResult)
        {
            var httpContext = new DefaultHttpContext { RequestServices = _serviceProvider };
            actionContext = new ActionContext(httpContext, new RouteData(), new ActionDescriptor());
            viewResult = _compositeViewEngine.GetView(_hostingEnvironment.WebRootPath, viewName, !partial);
            if (viewResult.Success == false)
            {
                throw new InvalidOperationException($"Could not find view: '{_hostingEnvironment.WebRootPath} > {viewName}.'");
            }
        }
    }
}
