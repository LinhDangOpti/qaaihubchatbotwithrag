using System.Collections.Generic;
using Ericsson.Core.Models.Blocks;

namespace Ericsson.Core.Models.ViewModels.Blocks
{
    public class AreaChartBlockViewModel : BlockViewModel<AreaChartBlock>
    {
        public AreaChartBlockViewModel(AreaChartBlock currentBlock) : base(currentBlock)
        {
        }

        public List<string> ChartColors { get; set; }

        public string DateFormat { get; set; }
            
    }
}