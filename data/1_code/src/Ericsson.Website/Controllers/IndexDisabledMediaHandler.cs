using EPiServer.Core;
using EPiServer.Framework.DataAnnotations;
using EPiServer.Framework.Web;
using EPiServer.ServiceLocation;
using EPiServer.Web.Routing;
using EPiServer.Web.Routing.Matching.Blobs;
using EPiServer.Web.Routing.Matching.Blobs.Internal;
using Ericsson.Configuration;
using Ericsson.Core;
using Ericsson.Core.Models.Interfaces;
using Ericsson.Website.Extensions;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Ericsson.Core.Helpers;

namespace Ericsson.Website.Controllers
{

    [TemplateDescriptor(Inherited = true, TemplateTypeCategory = TemplateTypeCategories.HttpHandler, ModelType = typeof(MediaData))]
    public class IndexDisabledMediaHandler : DefaultMediaEndpoint
    {
        public IndexDisabledMediaHandler(CustomBlobHandler blobHttpHandler) : base(blobHttpHandler)
        {

        }
    }

    [ServiceConfiguration(Lifecycle = ServiceInstanceScope.Singleton)]
    public class CustomBlobHandler : IBlobHttpHandler
    {
        private const string _xRobotTag = "X-Robots-Tag";
        private readonly IBlobHttpHandler _blobHttpHandler;
        public IContentRouteHelper RouteHelperContainer { get; set; }
        private readonly GeneralConfiguration _generalConfiguration;

        public CustomBlobHandler(IBlobHttpHandler blobHttpHandler,
                                 IContentRouteHelper routeHelperContainer,
                                 GeneralConfiguration generalConfiguration)
        {
            _blobHttpHandler = blobHttpHandler;
            RouteHelperContainer = routeHelperContainer;
            _generalConfiguration = generalConfiguration;
        }

        public Task Invoke(HttpContext httpContext)
        {
            var currentHostName = httpContext.Request.Host.ToString();
            var visibleHostnames = _generalConfiguration.VisibleHostnamePart?.ToLowerInvariant();
            var lstVisibleHosts = new List<string>();

            if (!string.IsNullOrWhiteSpace(visibleHostnames))
                lstVisibleHosts.AddRange(visibleHostnames.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries));

            if (!_generalConfiguration.IsProductionEnvironment || !lstVisibleHosts.Contains(currentHostName))
            {
                httpContext.DisableIndexing();
                return _blobHttpHandler.Invoke(httpContext);
            }

            var excelMimeTypes = Global.ExcelFileExtension.ExcelExtensions.Select(MimeTypeHelper.GetMimeTypeForFileExtension).ToList();
            
            if (RouteHelperContainer.Content is IMediaSearchEngineSetting searchEngineSetting
                && excelMimeTypes.Contains(searchEngineSetting.MimeType))
            {
                httpContext.Response.Headers.Add(_xRobotTag, searchEngineSetting.SearchEngineVisibility);
            }
            else
            {
                httpContext.DisableIndexing();
            }

            return _blobHttpHandler.Invoke(httpContext);
        }
    }


}
