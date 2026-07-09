import { Base64 } from 'js-base64';
import { ScatterPlot as EdsProductScatterPlot } from './charts/scatter-plot/ScatterPlot';
import { getChartColorSchema } from './charts/common/utils';

const ScatterPlot = {
  charts: [],

  init(){
    const elements = Array.from(document.querySelectorAll('.scatter-plot'));
    elements.forEach(async (element) => {
      const { data, height, xunit, xtickformat, yunit, ytickformat, hidetooltip, colors} = element.dataset;
      
      // data
      let json = {};
      if (data.includes('http')) {
        const response = await fetch(data);
        json = await response.json();
      } else {
        json = JSON.parse(Base64.decode(data));
      }

      json.series.forEach((serie, i) => {
        serie.values.forEach((value, i) => {
          if(value.x == null || value.y == null){
            serie.values = serie.values.filter(item => item != value);
          }
        });
      });

      // colors
      const colorScheme = getChartColorSchema(colors, json.series);

      const chart = new EdsProductScatterPlot({
        element,
        data: json,
        height: Number(height),
        colorS: colorScheme,
        x: { unit: xunit, startFromZero: true },
        y: { unit: yunit, startFromZero: true },
        tooltip: { isHidden: (hidetooltip === "true") }
      });
      chart.init();
      this.charts.push(chart);
    });
  },

  destroy() {
    this.charts.forEach((chart) => chart.destroy());
  }
 
};

export default ScatterPlot;