using System.Collections.Generic;
using Newtonsoft.Json;

namespace Ericsson.Core.Models.ViewModels.Blocks.Chart
{
    public class GraphData
    {
        [JsonProperty("common")]
        public List<string> Common { get; set; }

        [JsonProperty("series")]
        public List<GraphSeries> Series { get; set; }
    }

    public class BubbleGraphData : GraphData
    {
        [JsonProperty("series")]
        public new List<BubbleGraphSeries> Series { get; set; }
    }

    public class BarGraphData : GraphData
    {
        [JsonProperty("series")]
        public new List<BarGraphSeries> Series { get; set; }
    }
}