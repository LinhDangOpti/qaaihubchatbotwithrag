using EPiServer.Core;

namespace Ericsson.Core.Services.Interfaces.ContentAreaToStringRenderers
{
    public interface IContentAreaToStringRenderer
    {
        string Render(ContentArea contentArea);
    }
}
