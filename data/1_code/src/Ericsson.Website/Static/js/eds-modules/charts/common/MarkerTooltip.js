/**
 * @deprecated since version 3.11.0
 */

import { Format } from './Format';
import { Tooltip } from './Tooltip';

export class MarkerTooltip {

  /**
   * Common identifiers scale component
   * @param {Object} props - The properties of the identifier scale
   * @param {Object} props.chart - The chart the marker tooltip will be associated with
   * @param {string} props.format - The format for the values of the marker set
   * @param {Object} props.identifierScale - The identifier scale used for the marker set
   * @param {Object} props.colorScale - The color scale used for the marker set
   */
  constructor(props) {
    this.chart = props.chart;
    this.format = {
      ...props.format
    };
    this.identifierScale = props.identifierScale || null;
    this.colorScale = props.colorScale || null;
    this.tooltipLabels = {
      start: 'Start',
      end: 'End',
      interval: 'Interval',
      ...props.tooltipLabels,
      units: this._getDefaultUnits(props)
    };
    this.tooltip = null;
  }

  _getDefaultUnits(props) {
    const inherited = props.tooltipLabels ? props.tooltipLabels.units : {};
    return {
      days: 'd',
      hours: 'h',
      minutes: 'm',
      seconds: 's',
      ...inherited
    };
  }

  /**
   * Initialise the marker tooltip
   * @public
   */
  init() {
    this.tooltip = this._getTooltip();
    if (this.tooltip.hoverClass === 'dot-hover') {
      this.hoverClass = 'dot-hover';
    } else {
      this.tooltip.hoverClass = this._addHoverClass('marker-hover');
      this.tooltip.init();
      this.hoverClass = 'marker-hover';
    }

    this.tooltipBox = this.tooltip.tooltip || this.tooltip.dom.tooltip;
  }

  /**
   * Retrieve the original tooltip instance from the chart
   * @return {Object} - A tooltip instance
   */
  _getTooltip() {
    if (typeof this.chart.tooltipBox !== 'undefined'){
      return this.chart.tooltipBox;
    } else if(typeof this.chart.tooltip !== 'undefined') {
      return this.chart.tooltip;
    } else {
      return new Tooltip({
        element: this.chart.element,
        data: this.chart.data
      });
    }
  }

  /**
   * Add a hover class to the already existing hover classes
   * @param {string} newClass - The new class to add as a hover class
   * @return {Array} - A collection of hover classes
   * @private
   */
  _addHoverClass(newClass) {
    const hoverClasses = this._toArray(this.tooltip.hoverClass);
    hoverClasses.push(newClass);
    return hoverClasses;
  }

  /**
   * Convert a value to an array with the value as it's first member
   * @param {*} value - The value to convert to an array
   * @return {Array} - An array with value as it's first member
   * @private
   */
  _toArray(value) {
    return [].concat(value);
  }

  /**
   * Update the contents of the tooltip
   * @param {Object} data - The data of an individual marker
   * @param {boolean} hide - Whether to hide or not the marker tooltip
   * @public
   */
  updateTooltip(data, hide) {
    const selection = this.tooltipBox
      .selectAll('.data-marker')
      .classed('empty', !hide);

    const bound = selection
      .data(
        [data],
        d => d.id
      );

    const enter = bound.enter();

    const dataMarker = enter
      .append('div')
      .classed('data-marker', true)
      .classed('content', true);

    const title = dataMarker
      .append('div')
      .classed('title', true);

    this._addIdentifier(title, data);

    title
      .append('span')
      .classed('uni-title', true)
      .text(data.name);

    const item = dataMarker
      .append('div')
      .classed('item', true);

    item
      .append('span')
      .classed('key', true)
      .text(this.tooltipLabels.start);

    item
      .append('span')
      .classed('value', true)
      .text(this._formatTime(data.start, data.axis));

    this._end(dataMarker, data);
    this._interval(dataMarker, data);
    this._info(dataMarker, data);

    const content = this.tooltip.content || this.tooltip.dom.content;
    content
      .classed('empty', hide);

    bound
      .exit()
      .remove();
  }

  _addIdentifier(selection, data) {
    return selection
      .append('svg')
      .attr('width', 16)
      .attr('height', 16)
      .attr('viewBox', '-4 -4 8 8')
      .append('path')
      .attr('class', `identifier ${this._identifier(data)}`)
      .attr('d', this._draw(data));
  }

  /**
   * Generate the markup for the marker identifier
   * @param {Object} data - The data of an individual marker
   * @return {string} - A string containing the markup for the marker identifier
   * @private
   */
  _identifier(data){
    const color = this.colorScale.get()(data.name);
    const identifier = this._getIdentifierFunc(data);
    return `identifier ${color} ${identifier.name}`;
  }

  _draw(data) {
    const identifier = this._getIdentifierFunc(data);
    return identifier.draw();
  }

  /**
   * Retrieve the correct identifier function
   * @param {Object} data - The data of an individual marker
   * @return {function} - The correct identifier function
   * @private
   */
  _getIdentifierFunc(data){
    if(data.identifier){
      return {
        name: data.identifier,
        draw: this.identifierScale[data.identifier].bind(this.identifierScale)
      };
    }
    return this.identifierScale.get()(data.name);
  }

  /**
   * Generate the markup for the duration of the marker
   * @param {Object} data - The data of an individual marker
   * @return {string} - A string containing the markup for the duration of the marker
   * @private
   */
  _interval(selection, data) {
    if(data.end){
      const duration  = this._getInterval(data);
      if (duration) {
        const item = selection
          .append('div')
          .classed('item', true);

        item
          .append('span')
          .classed('key', true)
          .text(this.tooltipLabels.interval);

        item
          .append('span')
          .classed('value', true)
          .text(duration);

        return item;
      }
    }
    return null;
  }

  /**
   * Calculate the duration of the marker based on the start and end values
   * @param {Object} data - The data of an individual marker
   * @return {string} - A string containing the duration of the marker
   * @private
   */
  _getInterval(data) {
    const min  = Math.min(data.start, data.end);
    const max = Math.max(data.start, data.end);

    if (this._isTime(data.axis)) {
      const result = this._timeDifference(max, min);
      return this._timeToHuman(result);
    }
    const result = this._roundTo(max - min, 2);
    return isNaN(result) ? null : result;
  }

  _isTime(axis) {
    return this.chart[axis] &&
      (this.chart[axis].isTime || this.chart[axis].scaleType === 'time');
  }

  _timeDifference(a, b) {
    const timeA = new Date(a);
    const timeB = new Date(b);
    return timeA.getTime() - timeB.getTime();
  }

  /**
   * Convert an amount of time in milliseconds into a human-readable format
   * @param {number} milis - The amount of time in milliseconds
   * @return {string} - The amount of time in a human-readable format
   * @private
   */
  _timeToHuman(milis) {
    const { days, hours, minutes, seconds } = this.tooltipLabels.units;
    const time = [
      {
        value: Math.floor(milis / (24 * 60 * 60 * 1000)),
        symbol: days
      },
      {
        value: Math.floor(milis / (60 * 60 * 1000)) % 24,
        symbol: hours
      },
      {
        value: Math.floor(milis / (60 * 1000)) % 60,
        symbol: minutes
      },
      {
        value: (milis / 1000) % 60,
        symbol: seconds
      }
    ];

    const result = time
      .filter(unit => unit.value > 0)
      .map(unit => `${unit.value}${unit.symbol}`)
      .join(', ');

    return result;
  }

  _roundTo(value, places) {
    return Number(`${Math.round(Number(`${value}e${places}`))}e${places * -1}`);
  }

  /**
   * Format a date if the scale type is time
   * @param {*} value - The value to format
   * @return {*} - A formatted date or the original value if applicable
   * @private
   */
  _formatTime(value, axis) {
    const format = this.format[axis] || this.format.input;
    if(this._isTime(axis)) {
      return Format.formatTime(format || '%Y-%m-%d')(value);
    }
    return isNaN(value) ? value : Format.formatNumber(format)(value);
  }

  /**
   * Generate the markup for the end of the marker
   * @param {Object} data - The data of an individual marker
   * @return {string} - A string containing the markup for the end of the marker
   * @private
   */
  _end(selection, data) {
    if(data.end) {
      const item = selection
        .append('div')
        .classed('item', true);

      item
        .append('span')
        .text(this.tooltipLabels.end)
        .classed('key', true);

      item
        .append('span')
        .text(this._formatTime(data.end, data.axis))
        .classed('value', true);

      return item;
    }
    return null;
  }

  /**
   * Generate the markup for the marker additional info
   * @param {Object} data - The data of an individual marker
   * @return {string} - A string containing the markup for the marker additional info
   * @private
   */
  _info(selection, data) {
    if(data.info){
      return selection
        .append('div')
        .classed('marker-info', true)
        .html(data.info);
    }
  }

  /**
   * Remove the markup from the original tooltip
   * @public
   */
  destroy() {
    this.tooltip
      .select('.data-marker.content')
      .remove();
  }
}
