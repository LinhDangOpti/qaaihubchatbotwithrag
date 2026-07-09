using Ericsson.Core.Models.Blocks;
using Ericsson.Core.Models.ViewModels.Blocks;
using Ericsson.Core.Models.ViewModels.Blocks.Chart;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace Ericsson.Website.Controllers.Blocks
{
    public class BarChartBlockComponent : AsyncBlockComponentBase<BarChartBlock>
    {
        protected override Task<IViewComponentResult> InvokeComponentAsync(BarChartBlock currentContent)
        {
            var viewModel = new BarChartBlockViewModel(currentContent)
            {
                ChartColors = []
            };

            var decodedString = Encoding.UTF8.GetString(Convert.FromBase64String(currentContent.InputChartParametersBase64));

            var data = JsonConvert.DeserializeObject<BarGraphData>(decodedString);

            if (!currentContent.IsStacked)
            {
                if (data.Series.Count > 1)
                {
                    viewModel.IsGroupedChart = true;

                    if (data.Common.Count == 1)
                    {
                        viewModel.ChartHeight = 16 * data.Series.Count + 60;
                    }
                    else
                    {
                        viewModel.ChartHeight = (16 * data.Series.Count + 32) * data.Common.Count + 24;
                    }
                }
                else
                {
                    viewModel.ChartHeight = data.Common.Count * 48 + 32;
                }
            }
            else
            {
                viewModel.ChartHeight = data.Common.Count * 64 + 28;
            }

            foreach (var series in data.Series)
            {
                viewModel.ChartColors.Add(series.Color);
            }

            return base.ViewComponentResultAsync(currentContent, viewModel);
        }
    }
}