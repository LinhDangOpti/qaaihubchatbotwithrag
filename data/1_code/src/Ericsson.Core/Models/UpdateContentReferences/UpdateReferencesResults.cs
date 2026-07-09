using System;
using System.Collections.Generic;
using EPiServer.Core;
using EPiServer.Data;
using Ericsson.Core.Business;
using Ericsson.Core.Models.Dds;
using Ericsson.Core.Services.ContentsUpdate.Models.UpdateResults;

namespace Ericsson.Core.Models.UpdateContentReferences;

public class UpdateReferencesResults
{
    public IList<UpdateContentInfo> UpdateInfos { get; set; } = new List<UpdateContentInfo>();

    public string DownloadUrl { get; set; } = string.Empty;

    public string ChangedBy { get; set; } = string.Empty;

    public DateTime ChangedOn { get; set; }

    public IList<ValidationGroup> ValidationGroups { get; set; }

    public bool RunInScheduleJob { get; set; }

    public DateTime NextScheduleJobRun { get; set; } = DateTime.UtcNow;

    public string Message { get; set; } = string.Empty;

    public bool IsSuccess { get; set; }
}

public class UpdateReferencesResultsExtend : UpdateReferencesResults
{
    public List<DuplicateConfigError> DuplicateConfigErrors { get; set; } = [];
}

public class LinkChangesConfigurationModel
{
    public List<ContentReference> RelatedContentReferences { get; set; } = new();
    public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
    public string Id { get; set; }
    public string ChangedBy { get; set; }

    public virtual ReplaceLinkType LinkType { get; set; }

    public List<string> IgnoreValidationErrorIds { get; set; } = new();

    public bool ForceUpdate { get; set; }

    public virtual object ReplaceFrom { get; set; }

    public virtual object ReplaceTo { get; set; }
}

public class DuplicateConfigError
{
    public LinkChangesConfigurationModel LinkChangesConfiguration { get; set; }

    public List<ContentInfo> ContentInfos { get; set; } = [];
}

public class ContentInfo
{
    public string Name { get; set; }

    public string Id { get; set; }
}

public class ValidationGroup
{
    public int ContentTypeId { get; set; }

    public string ContentTypeName { get; set; }

    public List<ValidationErrorExtend> Errors { get; set; } = new();
}