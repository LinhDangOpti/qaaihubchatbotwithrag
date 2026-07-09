using EPiServer.Core;

namespace Ericsson.Core.Services.Interfaces.TinyMce;

/// <summary>
/// This service used to process tiny mce content
/// </summary>
public interface ITinyMceProcessService
{
    XhtmlString ProcessTinyMceContent(XhtmlString mainBody);
}