using System.Collections.Generic;
using Ericsson.Core.Models.Blocks;

namespace Ericsson.Core.Models.ViewModels.Blocks
{
    public class LineChartBlockViewModel : BlockViewModel<LineChartBlock>
    {
        public LineChartBlockViewModel(LineChartBlock currentBlock) : base(currentBlock)
        {
        }

        public List<string> ChartColors { get; set; }

        public string DateFormat { get; set; }
            
    }
}