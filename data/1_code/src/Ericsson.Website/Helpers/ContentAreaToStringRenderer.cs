using EPiServer;
using EPiServer.Core;
using EPiServer.Web;
using EPiServer.Web.Mvc.Html;
using Ericsson.Core.Models.Interfaces;
using Ericsson.Core.Models.Pages.Abstractions;
using Ericsson.Core.Models.ViewModels.Pages;
using Ericsson.Core.Services.Interfaces.ContentAreaToStringRenderers;
using Ericsson.Website.Controllers.Pages;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Mvc.ViewEngines;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.AspNetCore.Routing;
using System.IO;
using Ericsson.Core.Helpers;

namespace Ericsson.Website.Helpers
{
    /// <summary>
    /// Create string from blocks' name in content area
    /// </summary>
    public class ContentAreaToStringRenderer : IContentAreaToStringRenderer
    {
        private readonly ContentAreaRenderer _contentAreaRenderer;
        private readonly IContentRepository _contentRepository;
        private readonly HtmlHelper _htmlHelper;
        private readonly ViewFinder _viewFinder;
        private readonly ITempDataProvider _tempDataProvider;

        public ContentAreaToStringRenderer(
            ContentAreaRenderer contentAreaRenderer,
            IContentRepository contentRepository,
            HtmlHelper htmlHelper,
            ViewFinder viewFinder,
            ITempDataProvider tempDataProvider)
        {
            _contentAreaRenderer = contentAreaRenderer;
            _contentRepository = contentRepository;
            _htmlHelper = htmlHelper;
            _viewFinder = viewFinder;
            _tempDataProvider = tempDataProvider;
        }

        public string Render(ContentArea contentArea)
        {
            string result = null;
            var viewModel = CreatePageTypesViewModel(SiteDefinition.Current.StartPage);
            var viewDataDictionary = new ViewDataDictionary(new EmptyModelMetadataProvider(), new ModelStateDictionary())
            {
                Model = viewModel,
            };

            var controller = new StartPageController();
            var controllerName = nameof(StartPageController).Replace("Controller", string.Empty);

            var routeData = new RouteData();
            routeData.Values.Add("Action", "Index");
            routeData.Values.Add("controller", controllerName);

            _viewFinder.Find("~/Views/Pages/StartPage.cshtml", true, out ActionContext actionContext, out ViewEngineResult viewResult);
            using (var stringWriter = new StringWriter())
            {
                var viewContext = new ViewContext(actionContext, viewResult.View, viewDataDictionary, new TempDataDictionary(actionContext.HttpContext, _tempDataProvider), stringWriter, new HtmlHelperOptions());
                _htmlHelper.Contextualize(viewContext);
                _contentAreaRenderer.Render(_htmlHelper, contentArea);
                result = stringWriter.ToString();
            }

            //Parse all url in string to friendly url
            var xhtmlString = new XhtmlString(result);
            result = xhtmlString.ConvertFriendlyUrlInXhtmlString();
            return result;
        }

        public IPageViewModel<PublicContentPage> CreatePageTypesViewModel(ContentReference contentReference)
        {
            var contentPage = _contentRepository.Get<PublicContentPage>(contentReference);
            return PageViewModel.Create(contentPage);
        }
    }
}
