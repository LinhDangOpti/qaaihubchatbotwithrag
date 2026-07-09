using System.Collections.Generic;
using Ericsson.Core.Helpers;
using Newtonsoft.Json;

namespace Ericsson.Core.Models.ViewModels.Blocks.Chart
{
    public class GraphSeries
    {
        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("values")]
        public List<double> Values { get; set; }

        [JsonProperty("color")]
        public string Color { get; set; }
    }

    public class BarGraphSeries : GraphSeries
    {
        [JsonProperty("values")]
        [JsonConverter(typeof(JsonHelper.BarChartValueConverter))]
        public new List<object> Values { get; set; }
    }
    
    public class BubbleGraphSeries : GraphSeries
    {
        [JsonProperty("values")]
        public new List<BubbleGraphValue> Values { get; set; }
    }
    
    public class BubbleGraphValue
    {
        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("x")]
        public double? X { get; set; }

        [JsonProperty("y")]
        public double? Y { get; set; }

        [JsonProperty("r")]
        public double? R { get; set; }
    }
}