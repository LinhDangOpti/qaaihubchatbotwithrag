#nullable enable
using System;
using EPiServer.Core;
using Ericsson.Core.Services.ContentsUpdate.Models.Bases;

namespace Ericsson.Core.Services.ContentsUpdate.Models.Internals;

public class RemoveInternalInfo : BaseInternalLinkUpdateInfo, IRemoveInfo, IInternalInfo
{
    public RemoveInternalInfo(ContentReference updateContentLink, Guid removedContentGuid)
    {
        ContentLink = updateContentLink;
        RemovedContentGuid = removedContentGuid;
        RemovedContent = GetContent(RemovedContentGuid);
        IsBrokenLink = RemovedContent == null;
    }

    public Guid RemovedContentGuid { get; }

    public IContent? RemovedContent { get; }
}