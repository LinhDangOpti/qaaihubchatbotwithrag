using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;

namespace Ericsson.Core.Models.StructuredData;

public abstract class SchemaBase
{
    public abstract string Context { get; }

    public abstract string Type { get; }

    public override string ToString()
    {
        var serializerSettings = new JsonSerializerSettings
        {
            NullValueHandling = NullValueHandling.Ignore,
            ContractResolver = new CamelCasePropertyNamesContractResolver()
        };

        return JsonConvert.SerializeObject(this, serializerSettings)
            .Replace("\"context\"", "\"@context\"")
            .Replace("\"type\"", "\"@type\"")
            .Replace("\"id\"", "\"@id\"");
    }
}