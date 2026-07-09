import { Base64 } from 'js-base64';
import { Donut as EdsProductDonut } from './charts/donut/Donut';
import { getChartColorSchema } from './charts/common/utils';

const Donut = {
  charts: [],

  init() {
    const elements = Array.from(document.querySelectorAll('.donut-graph'));
    elements.forEach(async (element) => {
      // See ./charts/donut/Donut for documentation of props that can be used
      // And pass those in as data-attributes, for example data-showvalue, or data-data
      // data-data should be base64 encoded json or a URL to a json file
      // data-attributes are lowercase, no mather how you define them in the HTML
      const { data, showabsolutevalue, showvalue, isstatic, unit, format, colors} = element.dataset;
      
      let json = {};
      if (data.includes('http')) {
        const response = await fetch(data);
        json = await response.json();
      } else {
        json = JSON.parse(Base64.decode(data));
      }

      // colors
      const colorScheme = getChartColorSchema(colors, json.series);
      
      const chart = new EdsProductDonut({
        element,
        data: json,
        size: element.clientWidth,
        showAbsoluteValue: showabsolutevalue === 'true',
        showValue: showvalue === 'true',
        isStatic: isstatic === 'true',
        unit,
        format, // Reference https://github.com/d3/d3-format
        colorS: colorScheme,
      });
      chart.init();
      this.charts.push(chart);

      if(element.classList.contains('active-first-item')){
        element.getElementsByClassName('pill')[0].click();
      }
    });
  },

  destroy() {
    this.charts.forEach((chart) => chart.destroy());
  },
};

export default Donut;
