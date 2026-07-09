using EPiServer.Core;
using Ericsson.Core.Services.ContentsUpdate.Models.Bases;

namespace Ericsson.Core.Services.ContentsUpdate.Models.Externals;

public class ReplaceExternalInfo : BaseExternalLinkUpdateInfo, IReplaceInfo, IExternalInfo
{
    public ReplaceExternalInfo(ContentReference contentReference, string fromLink, string toLink, ReplacementMode replacementMode)
    {
        ReplacementMode = replacementMode;
        ContentLink = contentReference;
        FromLink = fromLink;
        ToLink = toLink;
    }
}