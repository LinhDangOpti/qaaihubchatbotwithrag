using System.Linq;
using EPiServer.Cms.UI.Admin.Tools.Internal;
using EPiServer.DataAbstraction;
using EPiServer.ServiceLocation;
using EPiServer.Web.Routing;
using Ericsson.Core.Models.Interfaces;
using Ericsson.Core.Models.Pages.Abstractions;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace Ericsson.Core.Business
{
    /// <summary>
    /// Intercepts actions with view models of type IPageViewModel and populates the view models
    /// Layout and Section properties.
    /// </summary>
    /// <remarks>
    /// This filter frees controllers for pages from having to care about common context needed by layouts
    /// and other page framework components allowing the controllers to focus on the specifics for the page types
    /// and actions that they handle. 
    /// </remarks>
    public class PageContextActionFilter : IResultFilter
    {
        private readonly PageViewContextFactory _contextFactory;

        public PageContextActionFilter(PageViewContextFactory contextFactory)
        {
            _contextFactory = contextFactory;
        }

        public void OnResultExecuting(ResultExecutingContext filterContext)
        {
            if (filterContext.Controller is Controller controller)
            {
                if (controller.ViewData.Model is IPageViewModel<PublicContentPage> viewModel)
                {
                    var currentPageLink = filterContext.HttpContext.GetContentLink();
                    var layoutModel = viewModel.Layout ?? _contextFactory.CreateLayoutModel(currentPageLink, filterContext.HttpContext);

                    if (filterContext.Controller is IModifyLayout layoutController)
                    {
                        layoutController.ModifyLayout(layoutModel, viewModel.CurrentPage);
                    }

                    viewModel.Layout = layoutModel;

                    if (viewModel.Section == null)
                    {
                        viewModel.Section = _contextFactory.GetSection(currentPageLink);
                    }

                    viewModel.MetaData = _contextFactory.CreateMetaDataModel(viewModel.CurrentPage, filterContext.HttpContext);
                }
                else if (filterContext.Controller is ConvertContentTypesController)
                {
                    ModifyConvertPageTypeResponse(filterContext);
                }
            }
            
        }

        public void OnResultExecuted(ResultExecutedContext filterContext)
        {
            // It's not necessary to set the no-cache, no-store here anymore as all of the page controllers are marked with [CacheControlResourceFilter]
            // and it would set no-cache, no-store in its own OnResultExecuted.
        }

        private void ModifyConvertPageTypeResponse(ResultExecutingContext filterContext)
        {
            if (filterContext.Result is not JsonResult {Value: GetContentTypesResponse contentTypesResponse})
            {
                return;
            }

            if (contentTypesResponse.AvailableContentTypes == null)
            {
                return;
            }
            var contentTypeRepository =
                filterContext.HttpContext.RequestServices.GetInstance<IContentTypeRepository>();
            var pageTypes = contentTypeRepository.List().ToList();
            foreach (var convertTypeDropdownValue in contentTypesResponse.AvailableContentTypes)
            {
                var foundPageType =
                    pageTypes.FirstOrDefault(p => p.ID.ToString() == convertTypeDropdownValue.Value);
                if (foundPageType == null)
                {
                    continue; 
                }

                convertTypeDropdownValue.Label = foundPageType.LocalizedName;
            }

            contentTypesResponse.AvailableContentTypes =
                contentTypesResponse.AvailableContentTypes.OrderBy(_ => _.Label);
        }
    }
}