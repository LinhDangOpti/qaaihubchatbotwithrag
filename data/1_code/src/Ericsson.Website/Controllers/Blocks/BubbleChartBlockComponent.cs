using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Ericsson.Core.Models.Blocks;
using Ericsson.Core.Models.ViewModels.Blocks;
using Ericsson.Core.Models.ViewModels.Blocks.Chart;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace Ericsson.Website.Controllers.Blocks
{
    public class BubbleChartBlockComponent : AsyncBlockComponentBase<BubbleChartBlock>
    {
        protected override Task<IViewComponentResult> InvokeComponentAsync(BubbleChartBlock currentContent)
        {
            var viewModel = new BubbleChartBlockViewModel(currentContent)
            {
                ChartColors = new List<string>()
            };

            var decodedString = Encoding.UTF8.GetString(Convert.FromBase64String(currentContent.InputChartParametersBase64));
            
            var data = JsonConvert.DeserializeObject<BubbleGraphData>(decodedString);
            
            if (data != null)
            {
                foreach (var series in data.Series)
                {
                    viewModel.ChartColors.Add(series.Color);
                }
                
                foreach (var series in data.Series.Reverse<BubbleGraphSeries>())
                {
                    viewModel.IsScatterPlot = !series.Values.Reverse<BubbleGraphValue>().Any(i => i.R.HasValue);
                }
            }

            return base.ViewComponentResultAsync(currentContent, viewModel);
        }
    }
}