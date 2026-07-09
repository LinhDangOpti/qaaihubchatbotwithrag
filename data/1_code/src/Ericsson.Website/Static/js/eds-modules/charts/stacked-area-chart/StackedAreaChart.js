/**
 * @file Component to create line chart
 */

import * as d3 from 'd3';

import { Stage } from '../common/Stage';
import { Axis } from '../common/Axis';
import { GeneralTooltip } from '../common/GeneralTooltip';
import { Legend } from '../common/Legend';
import { ColorScale } from '../common/ColorScale';
import { Format } from '../common/Format';
import { EmptyState } from '../../empty-state/EmptyState';

import { hasValues, toggleChartVisibility } from '../common/utils';

export class StackedAreaChart {

  /**
   * Setup chart properties
   * @param {Object} props - The properties to initialize the stacked area chart
   * @param {Object} props.data - The data necessary to draw the chart
   * @param {HTMLElement} props.element - The DOM element that will contain the chart
   * @param {Object} [props.format] - Format used for stacked chart data manipulation
   * @param {string} [props.format.input] - Format used to parse the data input
   * @param {number} [props.height] - The height of the chart in px
   * @param {Object} [props.margin] - The top, right, bottom and left margins in px
   * @param {number} [props.margin.top] - The top margin in px
   * @param {number} [props.margin.right] - The right margin in px
   * @param {number} [props.margin.bottom] - The bottom margin in px
   * @param {number} [props.margin.left] - The left margin in px
   * @param {boolean} [props.showTotal] - Show the sum of all series for each point in the common on the tooltip
   * @param {Object} [props.tooltip] - Tooltip properties
   * @param {boolean} [props.tooltip.isHidden] - Hide the tooltip
   * @param {Object} [props.tooltip.format] - Format necessary for representing data
   * @param {string} [props.tooltip.format.title] - Time specific format (see D3 formats)
   * @param {string} [props.tooltip.format.value] - Number specific format (see D3 formats)
   * @param {Object} [props.x] - x-axis properties
   * @param {boolean} [props.x.scaleType] - The type of scale used for the x-axis
   * @param {string} [props.x.tickFormat] - The x-axis tick format
   * @param {string} [props.x.unit] - The x-axis unit
   * @param {Object} [props.y] - Y axis properties
   * @param {number} [props.y.decimalOffset] - Adjust the decimal position of the units
   * @param {boolean} [props.y.isPercentage] - Show values in y-axis as percentages
   * @param {string} [props.y.unit] - The Y axis unit
   * @param {string} [props.y.tickFormat] - The Y axis tick format
   * @param {Object} [props.error] - Empty state settings
   */

  constructor(props) {
    this.data = props.data;
    this.element = props.element;
    this.colorScheme = props.colorS;

    this.format = {
      input: props.format,
      ...props.format
    };

    this.height = props.height || 250;
    this.margin = {
      top: 25,
      right: 25,
      bottom: 35,
      left: 35,
      ...props.margin
    };

    this.showTotal = props.showTotal || true;

    this.tooltip = {
      format: {
        title: null,
        value: props.y.isPercentage ? '.2f' : ''
      },
      isHidden: false,
      ...props.tooltip
    };

    this.legendProps = {
      isHidden: false,
      ...props.legend
    };

    this.x = {
      scaleType: props.x.scaleType,
      unit: '',
      ...props.x
    };

    this.y = {
      decimalOffset: 0,
      isPercentage: props.y.isPercentage,
      unit: null,
      ...props.y
    };

    this.emptyState = props.error || null;

    this.colorScale = props.colorScale || this._newColorScale();

    // params
    this.animationSpeed = 500;
    this.axisPadding = 8;
    this.fontSize = 14;
    this.id = Date.now();
    if (this.y.unit || this._showPercentage()) {
      this.margin.top += this.fontSize + this.axisPadding;
    }
    if (this.x.unit) {
      this.margin.bottom += this.fontSize + this.axisPadding;
    }

    this.isNegative = true;
  }

  /**
   * Creates a new ColorScale using the chart data
   * @return - A new ColorScale
   */
  _newColorScale() {
    const colorScale = new ColorScale({
      data: this.data,
      colors: this.colorScheme
    });
    colorScale.init();
    return colorScale;
  }

  /**
   * Determine if default percentage label should be shown
   * @return {boolean} - A boolean representing whether default percentage label should be shown
   * @private
   */
  _showPercentage() {
    return this.y.unit === null && this.y.isPercentage;
  }

  /**
   * Initialize the chart
   * @public
   */
  init() {
    this._parseData();
    this._createCommonComponents();

    this.element.classList.add('stacked-area-container');
    this.stage.onResize(this._render.bind(this));
    this.canvas = this.stage.getCanvas();

    this._render();
  }

  /**
   * Format and sort data, set data-related instance variables
   * @param {Object} data - The data to be parsed
   * @param {ColorScale} colorScale - The colorScale to use on the chart
   * @private
   */
  _parseData(data) {
    this.data = data || this.data;
    this._parseDates();
    this._sortCommonData(this.data.common, this.x.scaleType);
    this.isNegative = this._isNegative();
    this.stackedData = this._stackData(this.data);
    this.stackedData.summary = this._getSummary(this.stackedData);
  }

  /**
   * Format and parse time data
   * @private
   */
  _parseDates() {
    if (this.x.scaleType === 'time') {
      this.data.common.forEach((date, i) => {
        if (!(date instanceof Date)) {
          const formatTitle = (this.format.input == '%H:%M-%d') ? '%H:%M' : this.format.input;
          let formatedDate = Format.formatTime(formatTitle)(new Date(date));
          if(date.indexOf('Q') !== -1 || this.format.input == "%H:%M" || this.format.input == "%H:%M-%d"){
            this.data.common[i] = d3.timeParse(this.format.input)(date);
          }else{
            this.data.common[i] = d3.timeParse(this.format.input)(formatedDate);
          } 
          this.data.common[i] = (this.data.common[i] == null) ? (new Date(date)) : this.data.common[i]
        }
      });
    }
  }

  /**
   * Sorts the common data in ascending order (with "time" or "linear" type scales)
   * @param {array} commonData - An array of common continuous data
   * @param {string} scaleType - The type of scale used for the common. "point" type scales remain unsorted.
   * @private
   */
  _sortCommonData(commonData, scaleType) {
    // Note: to perform the bisection correctly, the array must be ordered
    if (scaleType === 'time') {
      commonData.sort((a, b) =>
        new Date(a) - new Date(b)
      );
    } else if(scaleType === 'linear'){
      commonData.sort((a, b) => a - b);
    }
  }

  /**
   * Determine if the chart is negative or not
   * @return {boolean} - A boolean that indicates if the chart is negative
   * @private
   */
  _isNegative() {
    if(this.y.isPercentage) {
      return false;
    }
    if (this.data.series.length > 0) {
      const extreme = this.data.common.map((_, i) =>
        this._addColumn(this.data.series, i)
      ).reduce((a, b) => this._mostExtreme(a, b));
      return extreme < 0;
    }
    return this.isNegative;
  }

  /**
   * Add all values that occupy the same position ("column") in each series
   * @param {array} seriesArray - An array containing the data series
   * @param {number} column - The index of the column to be added
   * @param {number} limit - The index of the last series to be added
   * @return {number} - The sum of all values occupying the same position in each series
   * @private
   */
  _addColumn(seriesArray, column, limit) {
    return seriesArray.map((series) => series.values[column])
      .filter((_, i) => this._isWithinLimit(i, limit, seriesArray.length))
      .reduce((accumulator, value) => accumulator + Number(value), 0);
  }

  /**
   * Determine wheter an entry is within the limit based on the sign of the chart
   * @param {number} i - The index of the entry to be included
   * @param {number} limit - The index of the last entry to be included
   * @param {number} defaultLimit - A number representing a default limit for negative values
   * @return {boolean} - A boolean representing whether an entry is within the limit
   * @private
   */
  _isWithinLimit(i, limit, defaultLimit) {
    if (this.isNegative) {
      return i < this._useValueOrFallback(limit, defaultLimit);
    }
    return i > this._useValueOrFallback(limit, -1);
  }

  /**
   * Determine whether the value or the fallback value should be used
   * @param {number} value - The preferred value to use
   * @param {number} fallback - The value to be used if value is undefined
   * @return {number} - The value to be used
   * @private
   */
  _useValueOrFallback(value, fallback) {
    return value === undefined ? fallback : value;
  }

  /**
   * Determine the most extreme (i.e. most negative or most positive) of two values
   * @param {number} a - The first value
   * @param {number} b - The second value
   * @return {number} - The most extreme of the two values
   * @private
   */
  _mostExtreme(a, b) {
    if (Math.abs(a) > Math.abs(b)){
      return a;
    }
    return b;
  }

  /**
   * Generate a copy of the data with the values stacked
   * @param {Object} data - The data to be copied and stacked
   * @return {Object} - The copy of the data with the values stacked
   * @private
   */
  _stackData(data) {
    const stackedData = {};
    stackedData.series = data.series.map((series, i) =>
      this._stackSeries(series, i)
    );
    stackedData.common = data.common;
    return stackedData;
  }

  /**
   * Generate a copy of a series with its values stacked
   * @param {Object} series - The series to be copied and stacked
   * @param {number} i - The index of the series to be copied and stacked
   * @return {Object} - The copy of the series with its values stacked
   * @private
   */
  _stackSeries(series, i) {
    const stackedSeries = {};
    stackedSeries.name = series.name;
    stackedSeries.values = [];
    stackedSeries.stack = series.values.map((v, j) => {
      const colSum = this._addColumn(this.data.series, j, i);
      const value = this._transform(v, j);
      const start = this._transform(colSum, j);
      const end = value + start;
      stackedSeries.values[j] = value;
      return [start, end];
    });
    return stackedSeries;
  }

  /**
   * Apply transformations to a value based on instance parameters
   * @param {number} value - The value to be transformed
   * @param {number} column - The index of the column that the value belongs to
   * @return {number} - A number, transformed according to parameters
   * @private
   */
  _transform(value, column) {
    const numberValue = Number(value);
    if(this.y.isPercentage) {
      return this._toPercent(numberValue, column);
    }
    if(this.y.decimalOffset !== 0) {
      return this._decimalOffset(numberValue);
    }
    return numberValue;
  }

  /**
   * Convert value to a percentage
   * @param {number} value - The value to be converted to a percentage
   * @param {number} column - The index of the column that the value belongs to
   * @return {number} - The value converted to a percentage of the sum of its column
   * @private
   */
  _toPercent(value, column){
    return (value * 100) / this._addColumn(this.data.series, column);
  }

  /**
   * Change the order of magnitude of the value (i.e. change the position of decimal point)
   * @param {number} value - The value that will have its order of magnitude changed
   * @return {number} - The value with the new order of magnitude
   * @private
   */
  _decimalOffset(value){
    return value * (Math.pow(10, this.y.decimalOffset));
  }

  /**
   * Generate a summary of the data (total, average, etc.)
   * @param {Object} data - The data from which to generate the summary
   * @return {Object} - The summary of the data
   * @private
   */
  _getSummary(data) {
    const summary = [];
    if(this.showTotal){
      summary.push(this._getTotal(data));
    }
    return summary;
  }

  /**
   * Generate the summary entry for the total
   * @param {Object} data - The data from which to generate the total
   * @return {Object} - An object representing the summary entry for the total
   * @private
   */
  _getTotal(data) {
    return {
      name: 'Total',
      values: this._getTotalValues(data)
    };
  }

  /**
   * Get the sum of all values belonging to each column
   * @param {Object} data - The data from which to generate the total
   * @return {Array} - An array containing the sum of all values belonging to each column
   * @private
   */
  _getTotalValues(data) {
    return data.series.length > 0 ? data.common.map((_, i) =>
      this._addColumn(data.series, i)
    ) : [];
  }

  /**
   * Create all the common components
   * @private
   */
  _createCommonComponents() {
    this.legend = this._createNewLegend();
    this.legend.init();

    this.stage = this._createNewStage();
    this.stage.init();

    this.tooltipBox = this._createNewTooltipBox();
    this.tooltipBox.init();

    this._createEmptyState();
  }

  /**
   * Create a new legend
   * @return {Legend} - A Legend instance
   * @private
   */
  _createNewLegend() {
    return new Legend({
      element: this.element,
      data: this.data,
      draw: this.draw.bind(this),
      hidden: this.legendProps.isHidden,
      highlight: this._highlight.bind(this),
      margin: {
        ...this.margin,
        left: 0
      },
      colorScale: this.colorScale
    });
  }

  /**
   * Highlight a series
   * @param {String} key - A key matching the series name
   * @private
   */
  _highlight(key) {
    const series = this.canvas.selectAll('.series');
    if (key) {
      series.classed('dim', d => d.name !== key);
    } else {
      series.classed('dim', false);
    }
  }

  /**
   * Create a new stage
   * @return {Stage} - A Stage instance
   * @private
   */
  _createNewStage() {
    return new Stage({
      element: this.element,
      margin: this.margin,
      height: this.height
    });
  }

  /**
   * Create a new tooltip
   * @return {GeneralTooltip} - A GeneralTooltip instance
   * @private
   */
  _createNewTooltipBox() {
    return new GeneralTooltip({
      element: this.element,
      hoverClass: 'mouse-area'
    });
  }

  _createEmptyState() {
    this.emptyStateBox = new EmptyState({
      element: this.element,
      height: this.element.offsetHeight,
      border: true,
      settings: this.emptyState
    });
    this.emptyStateBox.init();
  }

  /**
   * Determine if units should be shown
   * @return {boolean} - A boolean representing if units should be shown
   * @private
   */
  _showUnits() {
    return this.y.unit ? this.y.unit : '';
  }

  /**
   * Render the chart
   * @public
   */
  _render() {
    this.width = this.stage.getCanvasWidth();

    toggleChartVisibility(this.element, hasValues(this.data));

    /**
     * X axis
     */
    this.xScale = this._getXScale();
    const xAxis = this._getXAxis();
    xAxis.init();
    this._rotateXTickFormat();

    /**
     * Y axis
     */
    this.yScale = this._getYScale();
    const yAxis = this._getYAxis();
    yAxis.init();

    const seriesGroup = this._getSeriesGroup();

    // Enter
    this._enter(seriesGroup);

    // Update
    this._update();

    // Exit
    this._exit(seriesGroup);

    /**
     * Tooltip & hovering
     */
    this._initTooltip();

    this._saveOldState();
  }

  /**
   * Get x-axis scaling function
   * @return {function} - A d3 scaling function for the x-axis
   * @private
   */
  _getXScale() {
    switch (this.x.scaleType) {
      case 'linear':
        return d3.scaleLinear()
          .domain(d3.extent(this.data.common))
          .range([0, this.width]);
      case 'point':
        return d3.scalePoint()
          .domain(this.data.common)
          .range([0, this.width]);
      default:
        return d3.scaleTime()
          .domain(d3.extent(this.data.common))
          .range([0, this.width]);
    }
  }

  /**
   * Generate the x-axis
   * @return {Axis} - An Axis instance for the x-axis
   * @private
   */


  _getXAxis() {
    const tickCount = (this.data.common.length < (this.width / 150)) ? this.data.common.length : parseInt(this.width) / 150;
    return new Axis({
      position: 'bottom',
      canvas: this.canvas,
      x: this.xScale,
      width: this.width,
      height: this.height,
      margin: this.margin,
      fontSize: 14,
      axisPadding: 8,
      hasDomain: true,
      unit: this.x.unit,
      tickFormat: this._getXTickFormat(),
      ticks: tickCount,
      animationSpeed: this.animationSpeed
    });
  }

  /**
   * Get x-axis tick format
   * @return {function} - A d3 formating function for the x-axis
   * @private
   */
  _getXTickFormat() {
    if (this.x.tickFormat){
      if(this.x.scaleType === 'time') {
        return d3.timeFormat((this.format.input == '%H:%M-%d') ? '%H:%M' : this.format.input);
      }
      return d3.format(this.x.tickFormat);
    }
  }
  _rotateXTickFormat(){
    if(this.x.scaleType == 'point'){
      const maxPerItem = this.width / this.data.common.length,
            maxLengthCommon = this.data.common.reduce((acc, cur) => acc.length > cur.length ? acc : cur, '').length * 6.8,
            tick = d3.select(this.element).selectAll('.bottom.axis .tick text'),
            svg = d3.select(this.element).select('svg'),
            unit = d3.select(this.element).select('.bottom.axis .unit'),
            width = this.width + this.stage.margin.right + this.stage.margin.left,
            height = this.stage.height + this.stage.margin.top + this.stage.margin.bottom;
      if(maxPerItem < maxLengthCommon){
        const alpha = parseInt(Math.acos(maxPerItem / maxLengthCommon) * 180 / 3.14),
          labelHeight = parseInt(Math.sqrt(Math.pow(maxLengthCommon, 2) - Math.pow(maxPerItem, 2)));
        let translateX = (alpha < 30) ? -12 : 4,
          translateY = (alpha > 45) ? 4 : 0;
        if(alpha > 45) translateX = 12;
        tick.style('text-anchor', 'start').attr('transform', 'translate(' + translateX + ', ' + translateY + ') rotate(' + alpha + ')');
        svg.attr('height', height + labelHeight + 4);
        svg.attr('width', width + window.innerWidth * 0.05);
        unit.attr('transform', 'translate(0,' + (labelHeight + 4) + ')');
      }else{
        tick.style('text-anchor', null).attr('transform', null);
        svg.attr('height', height);
        svg.attr('width', width);
        unit.attr('transform', null);
      }
    }

  }

  /**
   * Get y-axis scaling function
   * @return {function} - A d3 scaling function for the y-axis
   * @private
   */
  _getYScale() {
    return d3.scaleLinear()
      .domain([this._getMin(), this._getMax()])
      .nice()
      .range([this.height, 0]);
  }

  /**
   * Get the minimum value for the y-axis
   * @return {number} - The minimum value in the stack
   * @private
   */
  _getMin() {
    const min = 
      d3.min(
        this.stackedData.series,
        d => d3.min(d.stack,
          value => Math.min(value[0], value[1])
        )
      )
    
    return parseFloat(min.toFixed(5));
  }

  /**
   * Get the maximum value for the y-axis
   * @return {number} - The maximum value in the stack
   * @private
   */
  _getMax() {
    const max = 
      d3.max(
        this.stackedData.series,
        d => d3.max(d.stack, value => Math.max(value[0], value[1]))
      )
    
    return parseFloat(max.toFixed(5));
  }

  /**
   * Generate y-axis
   * @return {Axis} - An Axis instance for the y-axis
   * @private
   */
  _getYAxis() {
    return new Axis({
      position: 'left',
      canvas: this.canvas,
      y: this.yScale,
      width: this.width,
      height: this.height,
      margin: this.margin,
      fontSize: 14,
      axisPadding: 6,
      hasDomain: false,
      ticks: this.height / 60,
      tickFormat: this._getYTickFormat(),
      unit: this._showPercentage() ? 'Percent (%)' : this.y.unit
    });
  }

  /**
   * Get y-axis tick format
   * @return {function} - A d3 formating function for the y-axis
   * @private
   */
  _getYTickFormat() {
    if (this.y.tickFormat) {
      return d3.format(this.y.tickFormat);
    }
  }

  /**
   * Select or generate series group and select all series
   * @return {Object} - A d3 selection containing the series-group
   * @private
   */
  _getSeriesGroup() {
    const stackedAreaChart = this.canvas.classed('stacked-area-chart', true);
    return this._selectOrAppend(
      stackedAreaChart,
      'series-group',
      'g',
      { 'clip-path': `url(#${this.id})` }
    )
      .selectAll('.series')
      .data(
        this.stackedData.series,
        d => d.name
      );
  }

  /**
   * Select an element or append it if it does not exist
   * @param {Object} element - A d3 selection containing the parent of the element to select or append
   * @param {string} className - The class name of the element to select or append
   * @param {string} type - The type of element to append if it is not found. Defaults to "g".
   * @param {Object} attributes - Any additional attributes to append to the element if it is not found
   * @return {Object} - A d3 selection containing the element to be selected or appended
   * @private
   */
  _selectOrAppend(element, className, type = 'g', attributes = {}) {
    if(element.select(`.${className}`).empty()) {
      return this._attrs(
        element.append(type)
          .classed(className, true),
        attributes
      );
    }
    return element.select(`.${className}`);
  }

  /**
   * Add attributes to an element and return the element
   * @param {Object} element - A d3 selection containing the element which the attributes will be appended to
   * @param {Object} attributes - An object representing the attributes to append
   * @return {Object} - A d3 selection containing the element with the appended attributes
   * @private
   */
  _attrs(element, attributes) {
    for (const key in attributes) {
      if (Object.prototype.hasOwnProperty.call(attributes, key)) {
        element.attr(key, attributes[key]);
      }
    }
    return element;
  }

  /**
   * Append a series group and paths to the enter selection
   * @param {Object} seriesGroup - A d3 selection containing the series-group
   * @private
   */
  _enter(seriesGroup) {
    const enter = seriesGroup.enter();
    const series = this._appendSeries(enter);

    ['fill', 'line'].forEach(type => {
      this._appendPathAndUpdate(series, type);
      seriesGroup.merge(series).select(`.${type}`);
    });
  }

  /**
   * Append a group to each series
   * @param {Element} seriesGroup - An element representing the series-group
   * @return {Object} - A d3 selection containing an SVG group for each series
   * @private
   */
  _appendSeries(seriesGroup) {
    return seriesGroup
      .append('g')
      .classed('series', true)
      .attr('name', d => d.name);
  }

  /**
   * Append a path to a series and update its data and class
   * @param {Object} series - An element representing a series
   * @param {string} type - A string representing the type of path
   * @return {Object} - A d3 selection containing a new path
   * @private
   */
  _appendPathAndUpdate(series, type) {
    const path = series.append('path');
    const mode = this._getEnterMode();
    return this._updateDataAndClass(path, type, mode);
  }

  /**
   * Get the configuration for Enter mode
   * @return {Object} - An object containing the configuration for the enter mode
   * @private
   */
  _getEnterMode() {
    return {
      scaleX: this.xScale,
      scaleY: this.oldYScale === undefined ? this.yScale : this.oldYScale,
      expand: this.oldYScale === undefined
    };
  }

  /**
   * Add data and class to a path
   * @param {Object} path - A d3 selection to which the data and class will be added
   * @param {string} type - The type of path, possible values are 'fill' and 'line'
   * @param {Object} mode - The mode configuration for the data manipulation function
   */
  _updateDataAndClass(path, type, mode) {
    const dataFunction = this._getDataFunction(type);
    const dataPath = this._addData(path, dataFunction(mode));
    return this._addClass(dataPath, type);
  }

  /**
   * Retrieve the data function relevant to the type of path
   * @param {string} type - The type of path
   * @return {function} - A d3 function to convert data into SVG paths
   * @private
   */
  _getDataFunction(type) {
    const dataFunction = type === 'fill' ? this._area : this._line;
    return dataFunction.bind(this);
  }

  /**
   * Generate area function
   * @param {Object} mode - The mode configuration for the area function
   * @param {function} mode.scaleX - The scaling function for the x-axis
   * @param {function} mode.scaleY - The scaling function for the y-axis
   * @param {function} mode.expand - A value determining if the chart should be rendered expanded
   * @return {function} - A d3 area function
   * @private
   */
  _area({ scaleX, scaleY, expand }) {
    return d3.area()
      .x((_, i) => scaleX(this._getCommon()[i]))
      .y0(d => scaleY(this._getTargetVal(d, expand, 0)))
      .y1(d => scaleY(this._getTargetVal(d, expand)));
  }

  /**
   * Get the relevant common
   * @return {array} - An array containing the common values
   * @private
   */
  _getCommon() {
    return this.data.series.length > 0 ? this.data.common : this.oldCommon;
  }

  /**
   * Return the target value: an inferred percentage, a start (collapsed) or and end (expanded) value
   * @return {function} - The target value
   * @private
   */
  _getTargetVal(values, expand, index = expand) {
    if(this.y.isPercentage && !expand) {
      return this._calculateTargetPercentage(values);
    }
    return values[+index];
  }

  /**
   * Obtain the target percentage value of a transition
   * @param {Array} values - The start and end values to calculate the target percentage
   * @return {number} - The target percentage value of a transition
   * @private
   */
  _calculateTargetPercentage(values) {
    const result = (values[0] * 100) / (100 - (values[1] - values[0]));
    return isNaN(result) ? 0 : result;
  }

  /**
   * Generate line function
   * @param {Object} mode - The mode configuration for the line function
   * @param {function} mode.scaleX - The scaling function for the x-axis
   * @param {function} mode.scaleY - The scaling function for the y-axis
   * @param {function} mode.expand - A value determining if the chart should be rendered expanded
   * @return {function} - A d3 area function
   * @private
   */
  _line({ scaleX, scaleY, expand }) {
    return d3.line()
      .defined(d => !isNaN(d[+expand]))
      .x((_, i) => scaleX(this._getCommon()[i]))
      .y(d => scaleY(this._getTargetVal(d, expand)));
  }

  /**
   * Add data to a path
   * @param {Object} path - A d3 selection to which the data will be added
   * @param {function} dataFunction - A data function to convert the data to an SVG
   * @private
   */
  _addData(path, dataFunction) {
    return path
      .attr('d', d => dataFunction(d.stack));
  }

  /**
   * Add a class name to a path based on the type
   * @param {Object} path - A d3 selection to which the class will be added
   * @param {string} type - The type of path to be added as a class name
   * @private
   */
  _addClass(path, type) {
    return path
      .attr('class', d => `${type} ${this.colorScale.get()(d.name)}`);
  }

  /**
   * Add transition and update data on paths
   * @private
   */
  _update() {
    if (this.data.series.length > 0) {
      const mode = {
        scaleX: this.xScale,
        scaleY: this.yScale,
        expand: true
      };
      this._transitionAndUpdate(mode);
    }
  }

  /**
   * Add a transition and update the data on all paths within domain
   * @param {Object} mode - An object containing the mode configuration for the data manipulation function
   * @param {Object|HTMLElement} domain - A d3 selection or HTML element containing the fills and paths
   * @param {function} callback - A function to be executed once the transition is finished
   * @private
   */
  _transitionAndUpdate(mode, domain, callback) {
    ['fill', 'line'].forEach(type => {
      const path = this._selectPath(type, domain);
      const transitionPath = this._getTransition(path, callback);
      this._updateDataAndClass(transitionPath, type, mode);
    });
  }

  /**
   * Select all paths of a type within a domain
   * @param {string} type - The type of the paths to be selected
   * @param {Object|HTMLElement} domain - A d3 selection or HTML element containing the paths as descendants
   * @return {Object} - A d3 selection containing the paths
   * @private
   */
  _selectPath(type, domain = this.canvas) {
    return domain.selectAll(`.series .${type}`);
  }

  /**
   * Append a transition to a selection
   * @param {Object} selection - A d3 selection to which the transition will be appended
   * @param {function} callback - A function to be executed once the transition is finished
   * @return {Object} - A d3 transition selection
   * @private
   */
  _getTransition(selection, callback) {
    return selection
      .transition()
      .duration(this.animationSpeed)
      .on('end', callback);
  }

  /**
   * Add transition and update data of elements
   * @param {Object} seriesGroup - A d3 selection containing the series group
   * @private
   */
  _exit(seriesGroup) {
    const exit = seriesGroup.exit();
    const mode = this._getExitMode();
    this._transitionAndUpdate(mode, exit, () =>{
      exit.remove();
    });
  }

  /**
   * Get the configuration for Exit mode
   * @return {Object} - An object containing the configuration for the exit mode
   * @private
   */
  _getExitMode() {
    return {
      scaleX: this.data.series.length > 0 ? this.xScale : this.oldXScale,
      scaleY: this.data.series.length > 0 ? this.yScale : this.oldYScale,
      expand: false
    };
  }

  /**
   * Initialize the tooltip
   * @private
   */
  _initTooltip() {
    if (!this.tooltip.isHidden) {
      this.xCommon = this._getXCommon();
      this.midpoints = this._getMidpoints(this.xCommon);

      this.tooltipLine = this._selectOrAppend(this.canvas, 'tooltip-line', 'path');

      const tooltipCirclesGroup = this._appendCirclesGroup();

      const mouseArea = this._appendMouseArea();
      this._addMouseEvents(mouseArea);

      tooltipCirclesGroup.exit().remove();
    }
  }

  /**
   * Calculate the pixel position of the points in the common
   * @return {Array} - An array containing the SVG x-position of each point in the common
   * @private
   */
  _getXCommon() {
    return this.data.common.map(element => this.xScale(element));
  }

  /**
   * Calculate the location of the points between each point of common in the x-axis
   * @param {Array} xCommon - An array containing the SVG x-position of each point in the common
   * @return {Array} - An array contianing the SVG x-position of each point between the points in the common
   * @private
   */
  _getMidpoints(xCommon) {
    return xCommon.map((v, i) => {
      if (i - 1 >= 0) {
        const result = v - ((v - xCommon[i-1]) / 2);
        return result;
      }
      return v;
    });
  }

  /**
   * Append the circles that will mark the positions of the values for each point in the common
   * @return {Object} - A d3 selection containing the circles that mark each data point
   * @private
   */
  _appendCirclesGroup(){
    const container = this._selectOrAppend(this.canvas, 'circles');
    return container
      .selectAll('.tooltip-circle')
      .data(this.stackedData.series, d => d.name)
      .enter()
      .append('circle')
      .attr('r', 3)
      .attr('opacity', 0)
      .attr('class', d => `tooltip-circle ${this.colorScale.get()(d.name)}`);
  }

  /**
   * Append a rectangle to the chart to catch mouse events
   * @return {Object} - A d3 selection containing the rectangle that will catch mouse events
   * @private
   */
  _appendMouseArea() {
    const mouseArea = this._selectOrAppend(this.canvas, 'mouse-area', 'svg:rect');
    return mouseArea
      .attr('width', this.width)
      .attr('height', this.height)
      .attr('fill', 'blue')
      .attr('opacity', 0)
      .attr('pointer-events', 'all');
  }

  /**
   * Add the mouse events to the mouse area
   * @param {Object} mouseArea - A d3 selection containing the mouse area
   * @private
   */
  _addMouseEvents(mouseArea) {
    const _this = this;

    mouseArea.on('touchmove mousemove', function(event, d) {
      _this._interruptTransition();
      _this.coord = d3.pointer(event, this);
      _this.showTooltip();
    }, {passive: true});

    mouseArea.on('touchend mouseleave', function(event, d) {
      _this.coord = null;
      _this.hideTooltip();
    }, {passive: true});
  }

  /**
   * Interrupt the transition of the tooltip circles and line
   * @private
   */
  _interruptTransition() {
    this.canvas.selectAll('.tooltip-circle').interrupt();
    this.tooltipLine.interrupt();
  }

  /**
   * Toggle the visibility of the tooltip elements and position them
   * @param {boolean} isSmooth - If set to true the positioning will have a smooth transition
   * @public
   */
  showTooltip(isSmooth) {
    if (!this.coord) {
      return;
    }

    const commonIndex = this._getCommonIndex();
    this.xPosition = this._getXPosition(commonIndex);

    if (commonIndex > -1 && !this.tooltip.isHidden) {
      this._positionTooltipCircles(commonIndex, isSmooth);
      this._positionTooltipLine(isSmooth);

      let xUnit;
      if (this.x.scaleType === 'time') {
        const formatTitle = (this.format.input == '%H:%M-%d') ? '%H:%M' : this.format.input;
        xUnit = Format.formatTime(formatTitle)(this.stackedData.common[commonIndex]);
      } else {
        const label = Format.formatNumber(this.tooltip.format.title)(this.stackedData.common[commonIndex]);
        if (isNaN(label)) {
          xUnit = this.stackedData.common[commonIndex];
        } else {
          xUnit = label + ' ' + this.x.unit;
        }
      }

      this.tooltipBox.update(
        [
          {
            line: true,
            values: [
              { value: xUnit },
              { value: this._showPercentage() ? '%' : this._showUnits() }
            ]
          },
          ...this.stackedData.series.map((ser, i) => ({
            values: [
              {
                icon: ['icon', 'icon-alarm-level6', this.colorScale.get()(ser.name)].join(' '),
                value: ser.name
              },
              {
                bold: true,
                value: Format.formatNumber(this.tooltip.format.value)(ser.values[commonIndex])
              }
            ],
            line: i === (this.stackedData.series.length - 1)
          })),
          {
            values: [
              { value: this.stackedData.summary[0].name },
              {
                bold: true,
                value: Format.formatNumber(this.tooltip.format.value)(this.stackedData.summary[0].values[commonIndex]) }
            ]
          }
        ]
      );
    }
  }

  /**
   * Get the index of the closest point in the common based on mouse position
   * @return {number} - The index of the closest common entry
   * @private
   */
  _getCommonIndex() {
    return d3.bisect(this.midpoints, this.coord[0]) - 1;
  }

  /**
   * Get the position on the x-axis for a given index of a point in the common
   * @param {number} commonIndex - The index of the point in the common
   * @return {number} - The position on the x-axis of the common entry referenced by the index
   * @private
   */
  _getXPosition(commonIndex) {
    return this.xCommon[commonIndex] || 0;
  }

  /**
   * Position the tooltip circles based on the point in the common closest to the mouse cursor
   * @param {number} commonIndex - The index of the point in the common closest to the cursor
   * @param {boolean} isSmooth - If set to true the positioning will have a smooth transition
   * @return {Object} - A d3 selection containing the circles that mark each data point
   * @private
   */
  _positionTooltipCircles(commonIndex, isSmooth) {
    return this._isTransition(
      this.canvas.selectAll('.tooltip-circle')
        .attr('opacity', d => this._isVisible(this.data.series, d))
      , isSmooth)
      .attr('cx', this.xPosition)
      .attr('cy', d => this.yScale(d.stack[commonIndex][1]));
  }

  /**
   * Add a transition to an element if isSmooth is set to true
   * @param {Object} element - A d3 selection containing the element to which the transition will be added
   * @param {boolean} isSmooth - Determines whether to add the transition or not
   * @return {Object} - A d3 selection containing the element with the transition or containing the original element
   * @private
   */
  _isTransition(element, isSmooth) {
    if(isSmooth) {
      return this._getTransition(element);
    }
    return element;
  }

  /**
   * Determine if a circle should be visible based on whether its series is active
   * @param {Array} activeSeries - A collection of the currently active series
   * @param {Object} current - An object representing the current series
   * @return {number} - A number representing the visibility of a the circle
   * @private
   */
  _isVisible(activeSeries, current) {
    return activeSeries.filter(series => series.name === current.name).length < 1 ? 0 : 1;
  }

  /**
   * Position the tooltip line based on the point in the common closest to the mouse cursor
   * @param {boolean} isSmooth - If set to true the positioning will have a smooth transition
   * @return {Onject[]} - A d3 selection containing the positioned tooltip line
   * @private
   */
  _positionTooltipLine(isSmooth) {
    return this._isTransition(
      this.tooltipLine
        .attr('opacity', 1)
        .attr('d', `M0,${0}L0,${this.height}`)
      , isSmooth)
      .attr('transform', `translate(${this.xPosition},0)`);
  }

  /**
   * Hide all tooltip elements
   * @public
   */
  hideTooltip() {
    this.tooltipLine.attr('opacity', 0);
    this.canvas.selectAll('.tooltip-circle').attr('opacity', 0);
  }

  /**
   * Save instance variables necessary for transition animations
   * @private
   */
  _saveOldState() {
    if (this.data.series.length > 0) {
      this.oldYScale = this.yScale;
      this.oldXScale = this.xScale;
      this.oldCommon = this.stackedData.common;
    }
  }

  /**
   * Parse and render the chart with new data
   * @param {Object} data - New data to be parsed and rendered
   * @param {ColorScale} colorScale - The colorScale to use on the chart
   * @public
   */
  draw(data, colorScale) {
    this._parseData(data);
    this._resetChart(colorScale);
    this._render();
  }

  /**
   * Reset the legend and color scale if chart was empty
   * @param {ColorScale} colorScale - The colorScale to use on the chart
   * @private
   */
  _resetChart(colorScale) {
    if (!this.legend.pills.length) {
      d3.select(this.element).selectAll('.chart-legend').remove();

      this.colorScale = colorScale || this._newColorScale();
      this.legend = this._createNewLegend();
      this.legend.init();
    }
  }

  /**
   * Update the properties of the chart, parse the data and render the chart
   * @param {props} props - The new properties of the chart. New data passed through this method is ignored
   * @public
   */
  update(props) {
    this._setProps(props);
    this._parseData();
    this._render();
  }

  /**
   * Set the properties of the chart after initialisation
   * @param {Object} props - An object containing the properties to set. New data passed through this methd is ignored
   * @private
   */
  _setProps(props) {
    for (const prop in props) {
      if (Object.prototype.hasOwnProperty.call(this, prop) && prop !== 'data') {
        this[prop] = props[prop];
      }
    }
  }

  /**
   * Remove all event listeners for the chart
   * @public
   */
  destroy() {
    this.stage.destroy();
  }
}
