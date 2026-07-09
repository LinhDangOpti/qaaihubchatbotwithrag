using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json.Serialization;

namespace Ericsson.Core.WebApi.Models
{
    public class CamelJsonResult : JsonResult
    {
        public CamelJsonResult(object value) : base(value)
        {
            SerializerSettings = new Newtonsoft.Json.JsonSerializerSettings()
            {
                ContractResolver = new CamelCasePropertyNamesContractResolver()
            };
        }

        public CamelJsonResult(object value, object serializerSettings) : base(value, serializerSettings)
        {
        }
    }
}
