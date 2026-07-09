using System.Runtime.Serialization;
using System.Text.Json.Serialization;

namespace Ericsson.Core.Models;

[JsonConverter(typeof(JsonStringEnumConverter))]
public enum QuerySourceType
{
    [EnumMember(Value = nameof(None))]
    None,
    [EnumMember(Value = nameof(Find))]
    Find,
    [EnumMember(Value = nameof(Cache))]
    Cache
}