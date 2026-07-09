using System;
using EPiServer.Core;
using Ericsson.Core.Services.ContentsUpdate.Models.Bases;

namespace Ericsson.Core.Services.ContentsUpdate.Models.Internals;

public class ReplaceInternalInfo : BaseInternalLinkUpdateInfo, IReplaceInfo, IInternalInfo
{
    public ReplaceInternalInfo(ContentReference updateContentLink, Guid fromContentGuid, Guid toContentGuid)
    {
        ContentLink = updateContentLink;
        FromContentGuid = fromContentGuid;
        ToContentGuid = toContentGuid;
        var toContent = GetContent(ToContentGuid);

        ToContent = toContent ?? throw new Exception("Target content can not be null");
        FromContent = GetContent(FromContentGuid);

        IsBrokenLink = FromContent == null;
    }

    public Guid FromContentGuid { get; private set; }
    public Guid ToContentGuid { get; private set; }


    public IContent? FromContent { get; }

    public IContent ToContent { get; }
}