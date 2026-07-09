using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Ericsson.Core.Models.Blocks;
using Ericsson.Core.Models.ViewModels.Blocks;
using Ericsson.Core.Models.ViewModels.Blocks.Chart;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace Ericsson.Website.Controllers.Blocks
{
    public class AreaChartBlockComponent : AsyncBlockComponentBase<AreaChartBlock>
    {
        protected override Task<IViewComponentResult> InvokeComponentAsync(AreaChartBlock currentContent)
        {
            var viewModel = new AreaChartBlockViewModel(currentContent)
            {
                ChartColors = new List<string>()
            };

            string decodedString = Encoding.UTF8.GetString(Convert.FromBase64String(currentContent.InputChartParametersBase64));

            GraphData data = JsonConvert.DeserializeObject<GraphData>(decodedString);

            if (data != null)
            {
                viewModel.DateFormat = data.Common[0];

                foreach (var series in data.Series)
                {
                    viewModel.ChartColors.Add(series.Color);
                }
            }

            return base.ViewComponentResultAsync(currentContent, viewModel);
        }
    }
}