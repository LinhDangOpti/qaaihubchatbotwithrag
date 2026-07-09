using System;
using Newtonsoft.Json;

namespace Ericsson.Core.Models.UpdateContentReferences;

public class UpdateRequestInfo
{
    public string JsonData { get; set; } = string.Empty;

    public string Type { get; set; } = string.Empty;

    public void SetData(object data)
    {
        JsonData = JsonConvert.SerializeObject(data);
        Type = data.GetType().FullName;
    }

    public object GetData()
    {
        try
        {
            if (string.IsNullOrEmpty(JsonData))
            {
                return null;
            }

            var type = System.Type.GetType(Type);
            return type == null ? null : JsonConvert.DeserializeObject(JsonData, type);
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            return null;
        }
    }
}