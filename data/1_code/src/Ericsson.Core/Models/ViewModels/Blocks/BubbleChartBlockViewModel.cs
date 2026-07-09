using System.Collections.Generic;
using Ericsson.Core.Models.Blocks;

namespace Ericsson.Core.Models.ViewModels.Blocks
{
    public class BubbleChartBlockViewModel : BlockViewModel<BubbleChartBlock>
    {
        public BubbleChartBlockViewModel(BubbleChartBlock currentBlock) : base(currentBlock)
        {
        }

        public List<string> ChartColors { get; set; }

        public bool IsScatterPlot { get; set; }
    }
}