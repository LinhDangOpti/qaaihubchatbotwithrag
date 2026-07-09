namespace Ericsson.Core.Services.ContentsUpdate.Models.Bases;

public abstract class BaseInternalLinkUpdateInfo : BaseUpdateInfo
{
    public bool IsBrokenLink { get; protected set; }
}