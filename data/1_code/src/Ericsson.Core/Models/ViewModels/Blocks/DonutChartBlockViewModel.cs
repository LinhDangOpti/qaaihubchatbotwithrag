using System.Collections.Generic;
using Ericsson.Core.Models.Blocks;

namespace Ericsson.Core.Models.ViewModels.Blocks
{
    public class DonutChartBlockViewModel : BlockViewModel<DonutChartBlock>
    {
        public DonutChartBlockViewModel(DonutChartBlock currentBlock) : base(currentBlock)
        {
        }

        public List<string> ChartColors { get; set; }
    }
}