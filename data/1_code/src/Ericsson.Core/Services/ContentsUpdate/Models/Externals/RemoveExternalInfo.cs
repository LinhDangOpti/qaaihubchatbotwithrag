using System.Collections.Generic;
using Ericsson.Core.Services.ContentsUpdate.Models.Bases;

namespace Ericsson.Core.Services.ContentsUpdate.Models.Externals;

public class RemoveExternalInfo : BaseExternalLinkUpdateInfo, IRemoveInfo, IExternalInfo
{
    public IList<string> ExternalLinks { get; set; }
}