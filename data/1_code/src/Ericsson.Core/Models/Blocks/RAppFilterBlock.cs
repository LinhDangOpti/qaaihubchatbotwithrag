using EPiServer.Core;
using EPiServer.DataAnnotations;

namespace Ericsson.Core.Models.Blocks;

/// <summary>
/// Item used to store rApp filter in Product Page. eg: "Ready for Trial: Yes".
/// </summary>
[ContentType(AvailableInEditMode = false, GUID = "D6C56B71-29C9-4952-9CD6-3AA64ED16FCF")] 
public class RAppFilterBlock : BlockData
{
    public virtual string Filter { get; set; }

    public virtual string Value { get; set; }
}