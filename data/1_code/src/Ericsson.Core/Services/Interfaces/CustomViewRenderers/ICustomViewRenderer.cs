using System.Threading.Tasks;

namespace Ericsson.Core.Services.Interfaces.CustomViewRenderers
{
    public interface ICustomViewRenderer
    {
        Task<string> RenderToStringAsync<TModel>(string viewName, TModel model, bool isPartial = false);
    }
}
