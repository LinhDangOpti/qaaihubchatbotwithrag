using System;
using System.Collections.Generic;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace Ericsson.Core.Helpers;

public class JsonHelper
{
    /// <summary>
    /// Convert input data to string or double value.
    /// Because of requirement, editor can enter number like this "xxx/xx/xx" into the cell of table.
    /// So, we should parse the data to string or double based on input value
    /// </summary>
    public class BarChartValueConverter : JsonConverter
    {
        public override bool CanConvert(Type objectType)
        {
            return objectType == typeof(List<object>);
        }

        public override object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer)
        {
            var values = new List<object>();
            
            var array = JArray.Load(reader);
            
            foreach (var item in array)
            {
                if (item.Type is JTokenType.Integer or JTokenType.Float)
                    values.Add(item.ToObject<double>());
                else
                    values.Add(item.ToObject<string>());
            }
            
            return values;
        }
        
        public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer)
        {
            var values = (List<object>)value;
            writer.WriteStartArray();

            foreach (var item in values)
            {
                if (item is string str && double.TryParse(str, out var num))
                    writer.WriteRawValue(num.ToString());
                else
                    writer.WriteValue(item);
            }

            writer.WriteEndArray();
        }
    }
}