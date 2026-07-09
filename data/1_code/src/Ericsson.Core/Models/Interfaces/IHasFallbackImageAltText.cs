using EPiServer.Core;

namespace Ericsson.Core.Models.Interfaces
{
    public interface IHasFallbackImageAltText
    {
        bool NeedsFallbackAltText();
        ContentReference GetImageNeedsAltTextReference();
        void SetFallbackImageAltText(string altText);
    }
}
