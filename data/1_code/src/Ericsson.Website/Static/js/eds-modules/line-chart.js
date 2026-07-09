import { Base64 } from 'js-base64';
import { LineChart as EdsProductLineChart } from './charts/line-chart/LineChart';
import { getChartColorSchema } from './charts/common/utils';

const LineChart = {
  charts: [],

  init() {
    const elements = Array.from(document.querySelectorAll('.multi-line-chart'));
    elements.forEach(async (element) => {
      const { data, height, unit, unitx, colors, fd, tooltip, mincommon, maxcommon, minvalue, maxvalue, xtimeformat} = element.dataset;
      
      // data
      let json = {};
      if (data.includes('http')) {
        const response = await fetch(data);
        json = await response.json();
      } else {
        json = JSON.parse(Base64.decode(data));
      }

      // colors
      const colorScheme = getChartColorSchema(colors, json.series);
      
      // time format
      const { format: dateType, isTime } = this.parseValueFormat(fd);
      if (!isTime) {
        json.common = json.common.map(Number);
      }

      // x axis time format
      const xTimeFormat = this.parseXTimeFormat(xtimeformat);

      // tooltip
      let hasTooltip = (tooltip === "true");

      // make chart
      const chart = new EdsProductLineChart({
        element,
        height: parseInt(height),
        x: { unit: unitx },
        y: { unit: unit },
        data: json,
        colorS: colorScheme,
        format: dateType,
        isTime: isTime,
        xTimeFormat: xTimeFormat,
        minX: isTime ? mincommon : parseFloat(mincommon),
        maxX: isTime ? maxcommon : parseFloat(maxcommon),
        minY: parseFloat(minvalue),
        maxY: parseFloat(maxvalue),
        tooltip: {
          isHidden: !hasTooltip
        },
      });
      
      chart.init();
      this.charts.push(chart);
    });
  },

  parseValueFormat(value){
    let isTime = true;
    let format = '';

    if (value) {
      const dateString = value.replace(/\s+/g, '').toLowerCase();
      if (dateString.indexOf('q') !== -1) {
        format = "Q%q %Y";
      } else if (dateString.length === 4 && (dateString.startsWith('1') || dateString.startsWith('2'))) {
        format = "%Y";
      } else if (dateString.length === 7 && dateString.indexOf('-') !== -1) {
        format = "%Y-%m";
      } else if (dateString.length === 10 && dateString.indexOf('-') !== -1) {
        format = "%Y-%m-%d";
      } else if (dateString.length === 5 && dateString.indexOf(':') !== -1) {
        format = "%H:%M";
      } else if (dateString.length === 8 && dateString.indexOf(':') !== -1) {
        format = "%H:%M-%d";
      } else {
        isTime = false;
        format = "";
      }
    }
    return { format, isTime };
  },

  parseXTimeFormat(format){
    if (!format) {
      return {
        day: null,
        week: null,
        month: null,
        year: null,
        enable: false
      };
    }
    const [day, month, year] = format.split(",");
    const result = {
      day: day || null,
      week: day || null,
      month: month || null,
      year: year || null,
    };

    if (day && !month && !year) {
      result.month = day;
      result.year = day;
    } 
    else if (day && month && !year) {
      result.year = month;
    } 
    else if (!day && month && !year) {
      result.day = month;
      result.year = month;
    } 
    else if (!day && month && year) {
      result.day = month;
    } 
    else if (day && !month && year) {
      result.month = year;
    } 
    else if (!day && !month && year) {
      result.day = year;
      result.year = year;
    }
    
    result.week = result.day,
   
    result.enable = Object.values(result).filter(v => v !== null || v !== "").length >= 1;
    return result;
  },

  destroy() {
    this.charts.forEach((chart) => chart.destroy());
  },
};

export default LineChart;