#nullable enable
using System;
using Ericsson.Core.Models.Pages.Abstractions;

namespace Ericsson.Core.Models.ViewModels.Entities.RecentlyChangedContents;

public class UpdateModifiedDateInfo
{
    public long Id { get; set; }
    public DateTime ModifiedDateUtc { get; set; }
    public DateTime VersionSavedTimeUtc { get; set; }

    public string? ModifiedBlockId { get; set; }

    public PublicContentPage UpdatePage { get; set; } = null!;

    public bool IsChangeByBlock()
    {
        return !string.IsNullOrWhiteSpace(ModifiedBlockId);
    }

    public bool UpdatePageIsOutDated()
    {
        return UpdatePage.Saved.ToUniversalTime() < VersionSavedTimeUtc;
    }

    public override string ToString()
    {
        var pageData = $"page: {UpdatePage.Name} - {UpdatePage.ContentLink} - {UpdatePage.Saved}";
        if (!string.IsNullOrWhiteSpace(ModifiedBlockId))
        {
            pageData += $" - block id {ModifiedBlockId}";
        }

        return $"{pageData} - expected saved: {ModifiedDateUtc}";
    }
}