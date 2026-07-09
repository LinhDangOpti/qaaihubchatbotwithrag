using System;
using System.Collections.Generic;
using EPiServer.Core;
using EPiServer.Data;
using EPiServer.Data.Dynamic;
using Ericsson.Core.Business;
using Ericsson.Core.Services.ContentsUpdate.Models.Bases;

namespace Ericsson.Core.Models.Dds;

[EPiServerDataStore(AutomaticallyCreateStore = true)]
public class LinkChangesConfigurationBase : IDynamicData
{
    public const string StoreName = "ReferenceChangesConfigurationTest";
    public List<ContentReference> RelatedContentReferences { get; set; } = new();
    public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
    public Identity Id { get; set; }
    public string ChangedBy { get; set; }

    public virtual ReplaceLinkType LinkType { get; set; }

    public List<string> IgnoreValidationErrorIds { get; set; } = new();

    public bool ForceUpdate { get; set; }

    public virtual string ReplaceFrom { get; set; }

    public virtual string ReplaceTo { get; set; }

    public LinkChangesConfigurationBase GetOriginTypeConfiguration()
    {
        if (LinkType == ReplaceLinkType.External)
        {
            return CreateInstance<ExternalLinkChangesConfiguration>();
        }

        return CreateInstance<InternalLinkChangesConfiguration>();
    }

    public T CreateInstance<T>() where T : LinkChangesConfigurationBase, new()
    {
        return new T
        {
            LinkType = LinkType,
            ChangedBy = ChangedBy,
            CreatedDate = CreatedDate,
            ForceUpdate = ForceUpdate,
            RelatedContentReferences = RelatedContentReferences,
            ReplaceFrom = ReplaceFrom,
            ReplaceTo = ReplaceTo,
            IgnoreValidationErrorIds = IgnoreValidationErrorIds,
            Id = Id
        };
    }
}

public class InternalLinkChangesConfiguration : LinkChangesConfigurationBase
{
    public Guid ReplaceToGuid
    {
        get => Guid.TryParse(base.ReplaceTo ?? string.Empty, out var result) ? result : Guid.Empty;
        set => base.ReplaceTo = value.ToString();
    }

    public Guid ReplaceFromGuid
    {
        get => Guid.TryParse(base.ReplaceFrom ?? string.Empty, out var result) ? result : Guid.Empty;
        set => base.ReplaceFrom = value.ToString();
    }
}

public class ExternalLinkChangesConfiguration : LinkChangesConfigurationBase
{
    public virtual ReplacementMode ReplacementMode { get; set; }
}