import { Base64 } from 'js-base64';
import { BubbleChart as EdsProductBubbleChart } from './charts/bubble-chart/BubbleChart';
import { getChartColorSchema } from './charts/common/utils';

const BubbleChart = {
  charts: [],

  init(){
    const elements = Array.from(document.querySelectorAll('.bubble-chart'));
    elements.forEach(async (element) => {
      const { data, height, xunit, xtickformat, xstartfromzero, yunit, ytickformat, ystartfromzero, runit, rtickformat, minbubblesize, maxbubblesize, hidetooltip, colors} = element.dataset;
      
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
          if(value.x == null || value.y == null || value.r == null){
            serie.values = serie.values.filter(item => item != value);
          }
        });
      });

      // get R values
      let rValues = [];
      for(const serie of json.series){
        for (const value of serie.values){
          rValues.push(value.r);
        }
      }

      // set min and max diameter
      const allEqual = arr => arr.every( v => v === arr[0]);
      let minD, maxD;
      if(allEqual(rValues)){
        minD = 14;
        maxD = 14;
      }else{
        minD = (!minbubblesize == "" && minbubblesize > 0) ? Number(minbubblesize) : 14;
        maxD = (!maxbubblesize == "" && minbubblesize > 0) ? Number(maxbubblesize): 64;
      }

      // colors
      const colorScheme = getChartColorSchema(colors, json.series);

      const chart = new EdsProductBubbleChart({
        element,
        data: json,
        height: Number(height),
        colorS: colorScheme,
        x: {
          unit: xunit,
          tickFormat: xtickformat,
          startFromZero: (xstartfromzero === "true"),
          isLogarithmic: false,
        },
        y: {
          unit: yunit,
          tickFormat: ytickformat,
          startFromZero: (ystartfromzero === "true"),
          isLogarithmic: false,
        },
        r: {
          unit: runit,
          tickFormat: rtickformat,
        },
        diameter: {
          min: minD,
          max: maxD

        },
        tooltip: {
          isHidden: (hidetooltip === "true")
        },
        trendline: {
          show: false
        }
      });
      chart.init();
      this.charts.push(chart);
    });
  },

  destroy() {
    this.charts.forEach((chart) => chart.destroy());
  }
 
};

export default BubbleChart;