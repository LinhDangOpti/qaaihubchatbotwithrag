import { Base64 } from 'js-base64';
import { HorizontalBarChart as EdsHorizontalBarChart } from './charts/bar-charts/HorizontalBarChart';
import { HorizontalBarChartGrouped as EdsHorizontalBarChartGrouped } from './charts/bar-charts/HorizontalBarChartGrouped';
import { HorizontalBarChartStacked as EdsHorizontalBarChartStacked } from './charts/bar-charts/HorizontalBarChartStacked';
import { getChartColorSchema } from './charts/common/utils';

const HorizontalBarGraph = {
  charts: [],

  init() {
    const elements = Array.from(document.querySelectorAll('.horizontal-bar-graph'));
    elements.forEach(async (element) => {
      // See ./charts/bar-charts/* for documentation of props that can be used
      // And pass those in as data-attributes, for example data-showvalue, or data-data
      // data-data should be base64 encoded json or a URL to a json file
      const { data, height, unit, grouped, stacked, colors, tooltip } = element.dataset;
      
      let ChartClass = EdsHorizontalBarChart;
      if(stacked == 'true'){
        ChartClass = EdsHorizontalBarChartStacked;
      }else if(grouped == 'true'){
        ChartClass = EdsHorizontalBarChartGrouped;
      }
      
      // colors
      let json = {},
          heightChart = height,
          setHeight = true;

      if (data.includes('http')) {
        const response = await fetch(data);
        json = await response.json();
      } else {
        json = JSON.parse(Base64.decode(data));
      }
      json.common = json.common.map((v, i, a) => {
          if (v === "" && setHeight) {
            if (stacked == 'true' || (stacked == 'false' && grouped == 'true' && json.series.length == 1)) heightChart = height * 0.75;
            setHeight = false;
          }
          return (v === "") ? ('z-empty-common-' + i) : v;
      });
      
      // colors
      const colorScheme = getChartColorSchema(colors, json.series);

      // tooltip
      let hasTooltip = (tooltip === "true");

      const chart = new ChartClass({
        element,
        data: json,
        x: { unit },
        height: Number.isNaN(height) ? undefined : Number(height),
        colorS: colorScheme,
        tooltip: {
          isHidden: !hasTooltip
        },
      });
      chart.init();
      this.charts.push(chart);
    });
  },

  destroy() {
    this.charts.forEach((chart) => chart.destroy());
  },
};

export default HorizontalBarGraph;
