using System.Collections.Generic;
using EPiServer.Core;
using EPiServer.DataAccess;

namespace Ericsson.Core.Models.Apis.Contents;

public class PatchContentDetail
{
    public ContentReference ContentId { get; set; }

    public string LanguageCode { get; set; }

    public SaveAction SaveAction { get; set; } = SaveAction.Patch;

    public bool KeepModifiedDate { get; set; }

    public IDictionary<string, string> Properties { get; set; }
}