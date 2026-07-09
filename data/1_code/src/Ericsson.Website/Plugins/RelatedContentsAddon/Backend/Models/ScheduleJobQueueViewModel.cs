using System;
using System.Collections.Generic;
using EPiServer.Core;
using Ericsson.Core.Models.UpdateContentReferences;
using Ericsson.Core.Services.ContentsUpdate.Models.Bases;

namespace Ericsson.Website.Plugins.RelatedContentsAddon.Backend.Models;

public class ScheduleJobQueueViewModel
{
    public List<UpdateRequestModel> JobQueueDetailViewModels { get; set; }

    public DateTime NextRun { get; set; }
}

public class JobUpdateRequestModel : UpdateRequestModel
{
    public string CreatedBy { get; set; }

    public DateTime CreatedDate { get; set; }
}

public class ScheduleJobQueueDetailViewModel
{
    public string Name { get; set; }

    public string CreatedBy { get; set; }

    public DateTime CreatedDate { get; set; }

    public object ReplaceFrom { get; set; }

    public object ReplaceTo { get; set; }

    public List<ContentReference> ContentIds { get; set; }

    public bool ForceUpdate { get; set; }

    public List<string> IgnoreValidationErrorIds { get; set; }
}

public interface IScheduleJobQueue
{
    public string CreatedBy { get; set; }

    public DateTime CreatedDate { get; set; }
}

public class ScheduleJobQueueDetailExternalViewModel : ReplaceExternalLinkModel, IScheduleJobQueue
{
    public string CreatedBy { get; set; }
    public DateTime CreatedDate { get; set; }
}

public class ScheduleJobQueueDetailInternalViewModel : ReplaceInternalLinkModel, IScheduleJobQueue
{
    public new Guid ReplaceFrom { get; set; }

    public new Guid ReplaceTo { get; set; }
    public string CreatedBy { get; set; }
    public DateTime CreatedDate { get; set; }
}