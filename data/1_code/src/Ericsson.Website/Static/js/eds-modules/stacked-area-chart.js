import { Base64 } from 'js-base64';
import { StackedAreaChart as EdsStackedAreaChart } from './charts/stacked-area-chart/StackedAreaChart';
import { getChartColorSchema } from './charts/common/utils';

const StackedAreaChart = {
  charts: [],

  init() {
    const elements = Array.from(document.querySelectorAll('.stacked-area-chart'));
    elements.forEach(async (element) => {
      const { data, height, unitx, scaletypex, unity, decimaloffsety, ispercentagey, colors, tooltip, datax} = element.dataset;
      
      let ChartClass = EdsStackedAreaChart;
      
      // data
      let json = {};
      if (data.includes('http')) {
        const response = await fetch(data);
        json = await response.json();
      } else {
        json = JSON.parse(Base64.decode(data));
      }

      // percentage
      let percentageY = (ispercentagey === 'true');

      // data format
      let tickFormatX = "",
          isTime = true,
          dateType = "%Y-%m-%d";
      if(datax !== undefined){
        const dateString = datax.replace(/\s+/g, '').toLowerCase();
        if(dateString.indexOf('q') !== -1){
          dateType = "Q%q %Y";
        }else if(dateString.length < 4){
          dateType = "";
          isTime = false;
        }else if(dateString.length == 4 && dateString.indexOf('-') !== -1){
          dateType = "%Y";
        }else if(dateString.length == 7 && dateString.indexOf('-') !== -1){
          dateType = "%Y-%m";
        }else if(dateString.length == 5 && dateString.indexOf(':') !== -1){
          dateType = "%H:%M";
        }else if(dateString.length == 8 && dateString.indexOf(':') !== -1 ){
          dateType = "%H:%M-%d";
        }
      }
      if(scaletypex === 'time') tickFormatX = dateType;
      
      // colors
      const colorScheme = getChartColorSchema(colors, json.series);

      // tooltip
      let hasTooltip = (tooltip === "true");

      // INIT
      const chart = new ChartClass({
        element,
        data: json,
        format: dateType,
        height: parseInt(height),
        margin: {
          top: 25,
          right: 40,
          bottom: 35,
          left: 40,
        },
        tooltip: {
          isHidden: !hasTooltip
        },
        x: {
          unit: unitx,
          tickFormat: tickFormatX,
          scaleType: scaletypex, // linear, point and time
        }, 
        y: {
          unit: unity,
          tickFormat: '',
          decimalOffset: decimaloffsety,
          isPercentage: percentageY,
        },
        colorS: colorScheme
      });
      chart.init();
      this.charts.push(chart);
    });
  },

  destroy() {
    this.charts.forEach((chart) => chart.destroy());
  },
};

export default StackedAreaChart;
