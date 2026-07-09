using System.Collections.Generic;
using Ericsson.Core.Models.Blocks;
using Newtonsoft.Json;

namespace Ericsson.Core.Models.ViewModels.Blocks
{
    public class BarChartBlockViewModel : BlockViewModel<BarChartBlock>
    {
        public BarChartBlockViewModel(BarChartBlock currentBlock) : base(currentBlock)
        {
        }

        public bool IsGroupedChart { get; set; }

        public List<string> ChartColors { get; set; }

        public int ChartHeight { get; set; }
    }
}