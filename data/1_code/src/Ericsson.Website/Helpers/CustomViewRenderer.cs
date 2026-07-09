using Ericsson.Core.Services.Interfaces.CustomViewRenderers;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Mvc.ViewEngines;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using System.IO;
using System.Threading.Tasks;

namespace Ericsson.Website.Helpers
{
    public class CustomViewRenderer : ICustomViewRenderer
    {
        private readonly ITempDataProvider _tempDataProvider;
        private readonly ViewFinder _viewFinder;

        public CustomViewRenderer(
            ITempDataProvider tempDataProvider,
            ViewFinder viewFinder)
        {
            _tempDataProvider = tempDataProvider;
            _viewFinder = viewFinder;
        }

        public async Task<string> RenderToStringAsync<TModel>(string viewName, TModel model, bool isPartial = false)
        {
            _viewFinder.Find(viewName, isPartial, out ActionContext actionContext, out ViewEngineResult viewResult);
            var viewDictionary = new ViewDataDictionary(new EmptyModelMetadataProvider(), new ModelStateDictionary())
            {
                Model = model,
            };

            using (var writer = new StringWriter())
            {
                var viewContext = new ViewContext(actionContext, viewResult.View, viewDictionary, new TempDataDictionary(actionContext.HttpContext, _tempDataProvider), writer, new HtmlHelperOptions());
                await viewResult.View.RenderAsync(viewContext);
                return writer.GetStringBuilder().ToString();
            }
        }
    }
}
