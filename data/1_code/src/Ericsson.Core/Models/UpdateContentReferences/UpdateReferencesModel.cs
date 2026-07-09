using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using EPiServer.Cms.Shell.UI.Rest.Models;
using EPiServer.Core;
using Ericsson.Core.Business;
using Ericsson.Core.Services.ContentsUpdate.Models.Bases;

namespace Ericsson.Core.Models.UpdateContentReferences;

public class UpdateRequestModel
{
    public ContentReference[] ContentIds { get; set; }
    public ReplaceLinkType LinkType { get; set; }

    public bool ForceUpdate { get; set; }

    public List<string> IgnoreValidationErrorIds { get; set; }

    public bool IsTest { get; set; }

    public object From { get; set; }

    public object To { get; set; }
}

public class QueryInternalRelatedParams
{
    public ContentReference ContentId { get; set; }

    public ContentReference RootId { get; set; }

    public int PageSize { get; set; } = 200;

    public int PageNumber { get; set; } = 1;
}

public class QueryExternalRelatedParams
{
    [Url] public string Url { get; set; }

    public ReplacementMode ReplacementMode { get; set; }

    public ContentReference RootId { get; set; }

    public int PageSize { get; set; } = 200;

    public int PageNumber { get; set; } = 1;
}

public class ReplaceInternalLinkModel : UpdateRequestModel
{
    public new Guid From { get; set; }

    public new Guid To { get; set; }
}

public class ReplaceExternalLinkModel : UpdateRequestModel
{
    [Url] public new string From { get; set; }

    [Url] public new string To { get; set; }

    public ReplacementMode ReplacementMode { get; set; }
}

public interface IReplaceLinkTestBaseModel
{
    public bool RunInScheduleJob { get; set; }
}

public class ReplaceExternalLinkTestModel : ReplaceExternalLinkModel, IReplaceLinkTestBaseModel
{
    public bool RunInScheduleJob { get; set; }
}

public class ReplaceInternalLinkTestModel : ReplaceInternalLinkModel, IReplaceLinkTestBaseModel
{
    public bool RunInScheduleJob { get; set; }
}

public class RelatedInfoModel : ContentReferenceModel
{
    public int ContentTypeId { get; set; }

    public string ContentTypeName { get; set; }
    
    public bool IsExternal { get; set; }
    
    public string SiteName { get; set; }
}