namespace Ericsson.Core.Services.ContentsUpdate.Models.Bases;

public abstract class BaseExternalLinkUpdateInfo : BaseUpdateInfo
{
    public string FromLink { get; set; }

    public string ToLink { get; set; }

    
    public ReplacementMode ReplacementMode { get; set; }

    public bool IsStartWiths => ReplacementMode == ReplacementMode.StartsWith;
    
    public bool IsMatchUrlPathOnly => ReplacementMode == ReplacementMode.MatchUrlPathOnly;
    
    public bool IsFullMatch => ReplacementMode == ReplacementMode.FullMatch;
}

public enum ReplacementMode
{
    StartsWith = 0,
    FullMatch = 1,
    MatchUrlPathOnly = 2
}