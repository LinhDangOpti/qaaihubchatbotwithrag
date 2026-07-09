#nullable enable
using System;
using EPiServer;
using EPiServer.Core;
using EPiServer.ServiceLocation;

namespace Ericsson.Core.Services.ContentsUpdate.Models.Bases;

public abstract class BaseUpdateInfo : IUpdateInfo
{
    protected IContentRepository ContentRepository = ServiceLocator.Current.GetInstance<IContentRepository>();
    public ContentReference ContentLink { get; protected set; }

    public IContent? GetContent(Guid contentId)
    {
        var repository = ServiceLocator.Current.GetInstance<IContentRepository>();
        if (repository.TryGet<IContent>(contentId, out var content))
        {
            return content;
        }

        return null;
    }
}


public interface IInternalInfo
{
}

public interface IExternalInfo
{
}

public interface IUpdateInfo
{
    public ContentReference ContentLink { get; }
}

public interface IRemoveInfo : IUpdateInfo
{
}

public interface IReplaceInfo : IUpdateInfo
{
}

public enum UpdateStatus
{
    None,
    Success,
    Failure,
}