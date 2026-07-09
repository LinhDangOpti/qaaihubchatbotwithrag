import * as d3 from 'd3';

export class Format {

  /**
   * Returns date/time formatter
   * Bu default using 'dd Mon YYYY' formatting (locale en-US)
   * @param {String} stringFormat - format specifier according to d3-time-format
   */
  static formatTime(stringFormat) {
    const format = stringFormat || '%d %B %Y';
    return d3.timeFormat(format);
  }

  /**
   * Returns number formatter
   * Bu default using ',' grouped thousands separator (locale en-US)
   * @param {String} stringFormat - format specifier according to d3-format
   */
  static formatNumber(stringFormat) {
    // const format = stringFormat || '.2r';
    const format = stringFormat || ',';
    return d3.format(format);
  }

  /**
   * Returns a function that will be passed to axis.tickFormat()
   * If specifier is empty string '' will display values without formatting
   * If specifier is null or undefined, this will return null
   * which fallbacks to default formatting (locale en-US)
   * @param {String} specifier - format specifier according to d3-format or d3-time-format list
   * @param {Boolean} isTime - format specifier type (time or number)
   */
  static formatAxis(specifier, isTime = false) {
    if (specifier === '' || specifier) {
      return isTime ? d3.timeFormat(specifier) : d3.format(specifier);
    }
  }  
  
  /**
  * Returns a dynamic time formatter, defaults to D3 dynamic format.
  *
  * The conditional formatting as well as the specifiers are based on the default d3 time
  * scales implementation for creating human readable ticks.
  *
  * @param {Object} [inputFormat] - Replace with each property the default D3 formatting for a specific time interval
  *
  * @returns {function} A d3 time formatter function.
  */
 static formatTimeAxis(inputFormat) {
   const formatMillisecond = inputFormat && inputFormat.millisecond ?
     d3.timeFormat(inputFormat.millisecond) : d3.timeFormat('.%L');
   const formatSecond = inputFormat && inputFormat.second ? d3.timeFormat(inputFormat.second) : d3.timeFormat(':%S');
   const formatMinute = inputFormat && inputFormat.minute ? d3.timeFormat(inputFormat.minute) : d3.timeFormat('%I:%M');
   const formatHour = inputFormat && inputFormat.hour ? d3.timeFormat(inputFormat.hour) : d3.timeFormat('%I %p');
   const formatDay = inputFormat && inputFormat.day ? d3.timeFormat(inputFormat.day) : d3.timeFormat('%a %d');
   const formatWeek = inputFormat && inputFormat.week ? d3.timeFormat(inputFormat.week) : d3.timeFormat('%b %d');
   const formatMonth = inputFormat && inputFormat.month ? d3.timeFormat(inputFormat.month) : d3.timeFormat('%B');
   const formatYear = inputFormat && inputFormat.year ? d3.timeFormat(inputFormat.year) : d3.timeFormat('%Y');

   return (date) => {
     if (d3.timeSecond(date) < date) return formatMillisecond(date);
     else if (d3.timeMinute(date) < date) return formatSecond(date);
     else if (d3.timeHour(date) < date) return formatMinute(date);
     else if (d3.timeDay(date) < date) return formatHour(date);
     else if (d3.timeMonth(date) < date) return d3.timeWeek(date) < date ? formatDay(date) : formatWeek(date);
     else if (d3.timeYear(date) < date) return formatMonth(date);
     else return formatYear(date);
   };
 }
}
