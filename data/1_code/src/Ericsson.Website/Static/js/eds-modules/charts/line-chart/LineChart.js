/**
 * @file Component to create line chart
 */

import * as d3 from 'd3';

import { Stage } from '../common/Stage';
import { Axis } from '../common/Axis';
import { GeneralLegend } from '../common/GeneralLegend';
import { GeneralTooltip } from '../common/GeneralTooltip';
import { ColorScale } from '../common/ColorScale';
import { Format } from '../common/Format';
import { EmptyState } from '../../empty-state/EmptyState';
import { hasValues, toggleChartVisibility } from '../common/utils';

export class LineChart {

  /**
   * Setup chart properties
   * @param {Object} props - The properties to initialize the stage
   * @param {Object} props.data - The data necessary to draw the chart
   * @param {HTMLElement} props.element - The DOM element to append the chart
   * @param {number} [props.height] - The height of the chart
   * @param {Object} [props.margin] - The top, right, bottom and left margins
   * @param {number} [props.margin.top] - The top margin
   * @param {number} [props.margin.right] - The right margin
   * @param {number} [props.margin.bottom] - The bottom margin
   * @param {number} [props.margin.left] - The left margin
   * @param {Object[]} [props.thresholds] - Thresholds that can be added to a chart
   * @param {number} [props.thresholds[].moreThan] - Sets the positive threshold
   * @param {number} [props.thresholds[].lessThan] - Sets the negative threshold
   * @param {string} [props.thresholds[].color] - Threshold color (green, red)
   * @param {Object} [props.y] - Y axis properties
   * @param {boolean} [props.y.startFromZero] - If Y axis starts on zero
   * @param {boolean} [props.y.isLogarithmic] - If Y axis is logarithmic
   * @param {string} [props.y.unit] - The Y axis unit
   * @param {string} [props.y.tickFormat] - The Y axis tick format
   * @param {Object} [props.x] - X axis properties
   * @param {boolean} [props.x.isTime] - If X axis is time-based
   * @param {string} [props.x.unit] - The X axis unit
   * @param {string} [props.x.tickFormat] - The X axis tick format
   * @param {Object} [props.format] - Format used for line chart data manipulation
   * @param {string} [props.format.input] - Format used to parse the data input
   * @param {Object} [props.tooltip] - Tooltip properties
   * @param {boolean} [props.tooltip.isHidden] - Hide the tooltip
   * @param {Object} [props.tooltip.format] - Format necessary for representing data
   * @param {string} [props.tooltip.format.title] - Time specific format (see D3 formats)
   * @param {string} [props.tooltip.format.value] - Number specific format (see D3 formats)
   * @param {string} [props.interpolation.name] - Specify the interpolator to use for this chart.
   * @param {string} [props.interpolation.value] - Optional interpolator parameter.
   * @param {boolean} [props.hasLiveData] - Enables sliding animation used  for live data only
   * @param {Object} [props.error] - Empty state settings
   */

  constructor(props) {
    this.data = props.data;
    this.element = props.element;
    this.colorScheme = props.colorS;
    this.height = props.height || 250;
    this.dateType = props.format;
    this.isTime = props.isTime;
    this.limit = props.limit || null;
    this.margin = {
      top: 25,
      bottom: 35,
      right: 37,
      left: 37,
      ...props.margin
    };

    this.thresholds = props.thresholds;
    this.y = {
      startFromZero: true,
      isLogarithmic: false,
      unit: '',
      ...props.y
    };

    this.x = {
      isTime: this.isTime,
      unit: '',
      ...props.x
    };

    this.limit = {
      minX: props.minX,
      maxX: props.maxX,
      minY: props.minY,
      maxY: props.maxY
    }

    this.format = {
      input: this.dateType,
      ...props.format
    };

    this.timeFormat = props.xTimeFormat;

    this.tooltip = {
      format: {
        title: this.dateType,
        value: ','
      },
      ...props.tooltip
    };

    this.interpolation = {
      showMarkers: false,
      name: undefined,
      value: undefined,
      ...props.interpolation
    };

    this.hasLiveData = props.hasLiveData || false;
    this.colorScale = props.colorScale || this._newColorScale();

    // params
    this.axisPadding = 8;
    this.fontSize = 14;
    this.id = Date.now();
    this.firstDrawFlag = true;
    this.animationSpeed = 100;
    if (this.y.unit) {
      this.margin.top += this.fontSize + this.axisPadding;
    }
    if (this.x.unit) {
      this.margin.bottom += this.fontSize + this.axisPadding;
    }
    this.emptyState = props.error || null;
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
   * Initialize the chart
   * @public
   */

  init() {
    this.stage = new Stage({
      element: this.element,
      margin: this.margin,
      height: this.height
    });
    this.stage.init();
    this.stage.onResize(this.draw.bind(this));

    this.canvas = this.stage.getCanvas();

    this._initLegend();
    this._initTooltip();
    this._initEmptyState();

    this._sortCommonData(this.data.common, this.x.isTime);
    this.draw();
  }

  /**
   * Destroy the chart and associated events.
   * @public
   */

  destroy() {
    this.stage.destroy();
  }

  /**
   * Initialize legend.
   * @private
   */
  _initLegend() {
    this.legend = new GeneralLegend({
      element: this.element,
      draw: this.draw.bind(this),
      highlight: this._highlight.bind(this),
      margin: {
        ...this.margin,
        left: 0
      },
      colorScale: this.colorScale
    });
    this.legend.init();
    this.legend.update(this.data.series.map(d => ({ name: d.name })));
  }

  /**
   * Initialize tooltip.
   * @private
   */
  _initTooltip() {
    this.tooltipBox = new GeneralTooltip({
      element: this.element,
      hoverClass: 'mouse-area'
    });

    this.tooltipBox.init();
  }

  /**
   * Initialize empty state
   * @private
   */
  _initEmptyState() {
    this.emptyStateBox = new EmptyState({
      element: this.element,
      height: this.element.offsetHeight,
      border: true,
      settings: this.emptyState
    });
    this.emptyStateBox.init();
  }

  /**
   * Draw the chart based on data
   * @param {Object[]} data - The data necessary to draw the chart
   * @param {ColorScale} colorScale - The colorScale to use on the chart
   */

  draw(data, colorScale) {
    this.data = data || this.data;
    /*
     * Remove common and its values if there are limitations on Xaxis
     */
    const minIndex = this.data.common.indexOf(this.limit.minX) > -1 
      ? this.data.common.indexOf(this.limit.minX) : 0;
    const maxIndex = this.data.common.indexOf(this.limit.maxX) > -1 
      ? this.data.common.indexOf(this.limit.maxX) : this.data.common.length - 1;

    if (this.data.common.indexOf(this.limit.minX) > -1 || this.data.common.indexOf(this.limit.maxX) > -1) {
      const limitedData = {
        series: this.data.series.map(series => ({
          name: series.name,
          values: series.values.slice(minIndex, maxIndex + 1)
        })),
        common: this.data.common.slice(minIndex, maxIndex + 1)
      }
      this.data = limitedData;
    }


    /*
     * This check is required for the case when chart was initiated with empty data
     * otherwise on second draw with actual data legend will still be without pills
     * and the chart will display empty state
     */
    if (!this.legend.pills.length) {
      d3.select(this.element).selectAll('.chart-legend').remove();

      this.colorScale = colorScale || this._newColorScale();
      this._initLegend();
      this._initTooltip();
    }

    toggleChartVisibility(this.element, hasValues(this.data));

    if (!hasValues(this.data)) {
      return;
    }

    if (data) {
      this.legend.update(this.data.series.map(d => ({ name: d.name })));
    }
    this.filteredData = {
      common: this.data.common,
      series: this.data.series
        .filter(d => this.legend.getFilter()[d.name] === true)
    };

    if (this.x.isTime) {
      this.filteredData.common.forEach((date, i) => {
        if (!(date instanceof Date)) {
          const formatedDate = Format.formatTime(this.format.input)(new Date(date));
          this.filteredData.common[i] = d3.timeParse(this.format.input)(date);
        }
      });
      // this.x.range.max = d3.timeParse(this.format.input)(this.x.range.max);
      // this.x.range.min = d3.timeParse(this.format.input)(this.x.range.min);
    }

    if (data || this.firstDrawFlag) {
      this._buildMissingValues();
    }

    this.width = this.stage.getCanvasWidth();

    /**
     * X axis
     */

    let distanceBetween2Points = 0;

    if(this.x.range){
      // Time scale: default (time series)
      this.xScale = d3.scaleTime()
        .domain([this.x.range.min, this.x.range.max])
        .range([0, this.width]);

      // Linear scale: not time series
      if (!this.x.isTime) {
        this.xScale = d3.scaleLinear()
          .domain([this.x.range.min, this.x.range.max])
          .range([0, this.width]);
      }
    } else {
      // Time scale: default (time series)
      this.xScale = d3.scaleTime()
        .domain(d3.extent(this.filteredData.common))
        .range([0, this.width]);

      // Linear scale: not time series
      if (!this.x.isTime) {
        this.xScale = d3.scaleLinear()
          .domain(d3.extent(this.filteredData.common))
          .range([0, this.width]);
      }
    }

    distanceBetween2Points = this.xScale(-this.filteredData.common[1]) - this.xScale(-this.filteredData.common[0]);

    if(this.x.range){
      if (!this.firstDrawFlag && this.hasLiveData && data !== undefined) {
        this.xScale
          .domain([this.x.range.min, this.x.range.max])
          .range([0, this.width - distanceBetween2Points]);
      }
    } else {
      if (!this.firstDrawFlag && this.hasLiveData && data !== undefined) {
        this.xScale
          .domain(d3.extent(this.filteredData.common))
          .range([0, this.width - distanceBetween2Points]);
      }
    }

    const tickCount = (this.data.common.length < (this.width / 120)) ? this.data.common.length : parseInt(this.width) / 120;

    const xAxis = new Axis({
      position: 'bottom',
      canvas: this.canvas,
      x: this.xScale,
      width: this.width,
      height: this.height,
      margin: 10,
      fontSize: 14,
      axisPadding: 8,
      hasDomain: true,
      unit: this.x.unit,
      tickFormat: this.isTime && this.timeFormat && this.timeFormat.enable ? 
        Format.formatTimeAxis(this.timeFormat) :
        Format.formatAxis(this.format.input, this.isTime),
      ticks: tickCount,
      animationSpeed: this.animationSpeed,
      unit: this.x.unit
    });

    // Init X axis & append to Canvas
    xAxis.init();

    /**
     * Y axis
     */
    // Linear scale: default (linear, start from zero or defined limit)
    let minValue = d3.min(this.filteredData.series, d => d3.min(d.values));
    let maxValue = d3.max(this.filteredData.series, d => d3.max(d.values));

    let minY = isNaN(this.limit['minY']) ? minValue : this.limit['minY'];
    let maxY = isNaN(this.limit['maxY']) ? maxValue : this.limit['maxY'];

    if (this.y.startFromZero & isNaN(this.limit['minY'])) {
      minY = minY < 0 ? minY : 0;
    }

    this.yScale = d3.scaleLinear()
      .domain([minY, maxY])
      .nice()
      .range([this.height, 0]);

    const tScale = d3.scaleLinear()
      .domain([minY, maxY])
      .nice()
      .range([0, 100]);

    //  Logarithmic scale
    if (this.y.isLogarithmic) {
      minY = d3.min(this.filteredData.series, d => d3.min(d.values));
      this.yScale = d3.scaleLog()
        .domain([minY, maxY])
        .nice()
        .range([this.height, 0]);
    }

    // Create new Y axis
    const yAxis = new Axis({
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
      thresholds: this.thresholds,
      // tickFormat: Format.formatAxis(this.y.tickFormat),
      // tickFormat: d3.format("~s"),
      // tickFormat: d3.formatPrefix(".1", 1e6),
      unit: this.y.unit
    });
    // Init Y axis & append to Canvas
    yAxis.init();

    /**
     * Value line (path)
     */
    // Default path: date information
    const isDefinedFunc = d => !isNaN(d) && d !== undefined && d !== null;
    const valueline = d3.line()
      .defined(isDefinedFunc)
      .x((d, i) => this.xScale(this.filteredData.common[i]))
      .y(d => this.yScale(d));


    if (this.interpolation.name) {
      switch (this.interpolation.name) {
        case 'curve-basis':
          valueline.curve(d3.curveBasis);
          break;
        case 'curve-basis-open':
          valueline.curve(d3.curveBasisOpen);
          break;
        case 'curve-bundle':
          valueline.curve(d3.curveBundle.beta(this.interpolation.value || 1));
          break;
        case 'curve-cardinal':
          valueline.curve(d3.curveCardinal.tension(this.interpolation.value || 0));
          break;
        case 'curve-cardinal-open':
          valueline.curve(d3.curveCardinalOpen.tension(this.interpolation.value || 0));
          break;
        case 'curve-catmull-rom':
          valueline.curve(d3.curveCatmullRom.alpha(this.interpolation.value || 0));
          break;
        case 'curve-catmull-rom-open':
          valueline.curve(d3.curveCatmullRomOpen.alpha(this.interpolation.value || 0));
          break;
        case 'curve-monotone-x':
          valueline.curve(d3.curveMonotoneX);
          break;
        case 'curve-natural':
          valueline.curve(d3.curveNatural);
          break;
        case 'curve-step':
          valueline.curve(d3.curveStep);
          break;
        case 'curve-step-after':
          valueline.curve(d3.curveStepAfter);
          break;
        case 'curve-step-before':
          valueline.curve(d3.curveStepBefore);
          break;
      }
    }

    const onTransition = () => {
      this.xScale
        .domain(d3.extent(this.filteredData.common))
        .range([0, this.width]);
      xAxis.draw();

      this.showTooltip(true);
    };

    // Append path to Canvas
    const lineChart = this.canvas.classed('line-chart', true);
    const clipPathID = (Math.random() + 1).toString(36).substring(7);
    
    d3.select(this.element).selectAll('defs').remove();

    const defs = this.canvas.append('defs');

    const lineClipPath = defs.append('clipPath')
      .attr('id', clipPathID) 
      .append('rect')
      .attr('width', this.width)
      .attr('height', this.height)
      .attr('x', '0')
      .attr('y', '0');

    const lineChartWrapper = lineChart.select('.line-wrapper').empty() 
      ? lineChart.append('g').classed('line-wrapper', true) 
      : lineChart.select('.line-wrapper');

    lineChartWrapper
      .attr('width', this.width)
      .attr('height', this.height)
      .attr('fill', 'transparent')
      .attr('overflow', 'hidden');

    const lines = lineChartWrapper.select('.line-group').empty() 
      ? lineChartWrapper.append('g')
        .classed('line-group', true)
        .selectAll('.line')
        .data(
          this.filteredData.series,
          d => d.name
        ) :
      lineChart.select('.line-group')
        .selectAll('.line')
        .data(
          this.filteredData.series,
          d => d.name
        );

    // Append path points.
    if (this.interpolation.showMarkers) {
      const pointGroupUpdate = lineChartWrapper.selectAll('.point-group')
        .data(this.filteredData.series.map(d => ({
          name: d.name,
          values: d.values.map((e, i) => {
            const currPoint = isDefinedFunc(e);
            const prevPoint = (i === 0) ? true : isDefinedFunc(d.values[i-1]);
            const nextPoint = (i === d.values.length-1) ? true : isDefinedFunc(d.values[i+1]);

            if (prevPoint && currPoint && nextPoint) {
              return e;
            }
            return null;
          })
        })), d => d.name);
      const pointGroupEnter = pointGroupUpdate
        .enter()
        .append('g')
        .attr('class', d => 'point-group ' + this.colorScale.get()(d.name));
      pointGroupUpdate.exit().remove();

      // Append path circles.
      const pointUpdate = pointGroupUpdate.merge(pointGroupEnter)
        .selectAll('circle')
        .data(d => d.values);
      pointUpdate
        .transition()
        .duration(this.animationSpeed)
        .attr('cx', (d, i) => this.xScale(this.filteredData.common[i]))
        .attr('cy', d => this.yScale(d))
        .attr('visibility', (d, i) => !isDefinedFunc(d, i) ? 'hidden' : null);
      pointUpdate
        .enter()
        .append('circle')
        .attr('r', 3)
        .attr('cx', (d, i) => this.xScale(this.filteredData.common[i]))
        .attr('cy', d => this.yScale(d))
        .attr('visibility', (d, i) => !isDefinedFunc(d, i) ? 'hidden' : null);
      pointUpdate.exit().remove();
    }

    // Enter
    lines
      .enter()
      .append('path')
      .attr("clip-path", `url(#${clipPathID})`)
      .attr('d', d => valueline(d.values))
      .attr('class', d => 'line ' + this.colorScale.get()(d.name))
      .attr('name', d => d.name);

    if (this.filteredData.series.length > 0) {
      // Update
      if (this.hasLiveData) {

        if (this.firstDrawFlag) {
          defs
            .append('clipPath')
            .attr('id', this.id)
            .append('rect')
            .classed('clip-rectangle', true)
            .attr('y', -1)
            .attr('width', this.width)
            .attr('height', this.height + 1);
        } else if (data !== undefined) {
          this.canvas.selectAll('.line')
            .attr('d', d => valueline(d.values))
            .attr("clip-path", `url(#${clipPathID})`)
            .attr('class', d => 'line ' + this.colorScale.get()(d.name))
            .attr('transform', null)
            .transition()
            .duration(this.animationSpeed)
            .on('start', onTransition)
            .attr('transform', `translate(${distanceBetween2Points})`);
        } else {
          this.canvas.selectAll('.line').interrupt();
          this.canvas.selectAll('.line')
            .attr('d', d => valueline(d.values))
            .attr("clip-path", `url(#${clipPathID})`)
            .attr('class', d => 'line ' + this.colorScale.get()(d.name))
            .attr('transform', null);

          this.canvas.select('.clip-rectangle')
            .attr('width', this.width);
        }
      } else {
        this.canvas.selectAll('.line')
          .transition()
          .duration(this.animationSpeed)
          .attr("clip-path", `url(#${clipPathID})`)
          .on('start', onTransition)
          .attr('d', d => valueline(d.values))
          .attr('class', d => 'line ' + this.colorScale.get()(d.name));
      }

    }

    // Exit
    lines.exit().remove();

    // Missing value markers.
    const missingValues = lineChart.select('.missing-value-group').empty() ?
      lineChart.append('g')
        .classed('missing-value-group', true) :
      lineChart.select('.missing-value-group');

    const missingSeriesUpdate = missingValues.selectAll('.missing-value')
      .data(this.missingValuesData);
    const missingSeriesEnter = missingSeriesUpdate.enter()
      .append('g')
      .classed('missing-value', true);
    missingSeriesUpdate.exit().remove();

    const missingSeries = missingSeriesUpdate.merge(missingSeriesEnter);

    const markersUpdate = missingSeries
      .selectAll('.missing')
      .data(d => d.points);
    const markersEnter = markersUpdate.enter()
      .append('line')
      .classed('missing', true);
    markersUpdate.exit().remove();

    markersUpdate.merge(markersEnter)
      .attr('class', d => 'missing ' + this.colorScale.get()(d.name))
      .transition()
      .duration(this.animationSpeed)
      .attr('x1', d => this.xScale(d.x))
      .attr('x2', d => this.xScale(d.x))
      .attr('y1', d => this.yScale(d.y) - 6)
      .attr('y2', d => this.yScale(d.y) + 6);


    // Threshold
    if (this.thresholds) {
      let minValue = 0;
      if (!this.y.startFromZero) {
        minValue = d3.min(this.filteredData.series, d => d3.min(d.values));
      }
      const maxValue = d3.max(this.filteredData.series, d => d3.max(d.values));
      const input = this.thresholds;
      const output = [];

      output.push({
        offset: tScale(minValue),
        color: 'line'
      });
      input.forEach(element => {
        output.push({
          offset: tScale(element.moreThan || element.lessThan),
          color: 'line'
        });
        output.push({
          offset: tScale(element.moreThan || element.lessThan),
          color: 'line'
        });
      });
      output.push({
        offset: tScale(maxValue),
        color: 'line'
      });

      output.sort((a, b) => a.offset - b.offset);
      output.forEach(element => {
        element.offset = element.offset + '%';
      });

      // LessThan
      const lessThanArray = input.filter((element) => {
        if (element.lessThan) {
          return element;
        }
      });
      if (lessThanArray.length > 0) {
        lessThanArray.sort((a, b) => a.lessThan - b.lessThan);
        let j = 0;
        for (let i = 0; i < lessThanArray.length; i += 1) {
          output[j].color = lessThanArray[i].color;
          output[j + 1].color = lessThanArray[i].color;
          j += 2;
        }
      }

      // MoreThan
      const moreThanArray = input.filter((element) => {
        if (element.moreThan) {
          return element;
        }
      });
      if (moreThanArray.length > 0) {
        moreThanArray.sort((a, b) => b.moreThan - a.moreThan);
        let j = output.length - 1;
        for (let i = 0; i < moreThanArray.length; i += 1) {
          output[j].color = moreThanArray[i].color;
          output[j - 1].color = moreThanArray[i].color;
          j -= 2;
        }
      }

      if (this.filteredData.series.length > 0) {
        this.canvas.append('linearGradient')
          .classed('linear-gradient', true)
          .attr('id', `gradient-${this.element.id}`)
          .attr('gradientUnits', 'userSpaceOnUse')
          .attr('x1', 0).attr('y1', this.height)
          .attr('x2', 0).attr('y2', 0)
          .selectAll('stop')
          .data(output)
          .enter()
          .append('stop')
          .attr('offset', function (d) {
            return d.offset;
          })
          .attr('stop-color', function (d) {
            return d.color;
          });

        // Paint the lines with threshold colors
        const pathLines = this.element.querySelectorAll('path.line');
        Array.from(pathLines).forEach(line => {
          line.setAttribute('style', `stroke: url(#gradient-${this.element.id})`);
        });
      }
    }

    /**
     * Tooltip & hovering
     */

    if (!this.tooltip.isHidden) {
      // Append: tooltip line
      this.tooltipLine = this.canvas.select('.tooltip-line').empty() ?
        this.canvas.append('path').classed('tooltip-line', true) :
        this.canvas.select('.tooltip-line');

      const circleClipPathID = (Math.random() + 1).toString(36).substring(7);

      const circleClipPath = defs.append('clipPath')
        .attr("id", circleClipPathID) 
        .append('rect')
        .attr('width', this.width + 12)
        .attr('height', this.height + 12)
        .attr('x', '-6')
        .attr('y', '-6');

      // Append: tooltip circles
      const circleWrapper = this.canvas.select('.circles-wrapper').empty() ?
        this.canvas.append('g').classed('circles-wrapper', true) :
        this.canvas.select('.circles-wrapper');

      circleWrapper
        .attr("clip-path", `url(#${circleClipPathID})`)
        .attr('fill', 'transparent')
        .attr('overflow', 'hidden');

      const circlesContainer = circleWrapper.select('.circles').empty() ?
        circleWrapper.append('g').classed('circles', true) :
        circleWrapper.select('.circles');

      const tooltipCirclesGroup = circlesContainer
        .selectAll('.tooltip-circle')
        .data(this.filteredData.series, d => d.name);

      tooltipCirclesGroup
        .enter()
        .append('circle')
        .attr('r', 3)
        .attr('opacity', 0)
        .attr('class', d => `tooltip-circle ${this.colorScale.get()(d.name)}`);

      // Append the mouse interaction area
      const mouseArea = this.canvas.select('.mouse-area').empty() ?
        this.canvas.append('svg:rect').classed('mouse-area', true) :
        this.canvas.select('.mouse-area');

      mouseArea
        .attr('width', this.width)
        .attr('height', this.height)
        .attr('fill', 'blue')
        .attr('opacity', 0)
        .attr('pointer-events', 'all');

      const _this = this;

      // Set even on mouse move
      mouseArea.on('touchmove mousemove', (event) => {
        _this.interruptTransition();
        _this.coord = d3.pointer(event);
        _this.showTooltip();
      });

      // Set even on mouse leave
      mouseArea.on('touchend mouseleave', function() {
        _this.coord = null;
        _this.hideTooltip();
      });

      tooltipCirclesGroup.exit().remove();
      
      lineClipPath.exit().remove();
      circleClipPath.exit().remove();
    }

    // end of draw
    this.firstDrawFlag = false;
  }

  /**
   * No description.
   * @private
   */
  _buildMissingValues() {
    const isDefinedFunc = d => !isNaN(d) && d !== undefined && d !== null;
    this.missingValuesData = this.filteredData.series.map(serie => {
      const newSerie = {
        points: []
      };

      for (let i = 0; i < serie.values.length; i += 1) {
        const prevValue = serie.values[i - 1];
        const currValue = serie.values[i];
        const nextValue = serie.values[i + 1];

        if (i === 0 && !isDefinedFunc(nextValue) && isDefinedFunc(currValue)) {
          newSerie.points.push({
            x: this.filteredData.common[i],
            y: currValue,
            name: serie.name
          });
          continue;
        } else if (i === (serie.values.length - 1) && !isDefinedFunc(prevValue) && isDefinedFunc(currValue)) {
          newSerie.points.push({
            x: this.filteredData.common[i],
            y: currValue,
            name: serie.name
          });
          continue;
        } else if (i === 0 || i === (serie.values.length - 1)) {
          continue;
        }

        if (
          !isDefinedFunc(prevValue) && isDefinedFunc(currValue) ||
          !isDefinedFunc(nextValue) && isDefinedFunc(currValue)
        ) {
          newSerie.points.push({
            x: this.filteredData.common[i],
            y: currValue,
            name: serie.name
          });
        }
      }
      return newSerie;
    });
  }

  /**
   * No description.
   * @private
   */
  showTooltip(isSmooth) {
    const $this = this;
    if (!this.coord) {
      return;
    }

    const isDefinedFunc = d => !isNaN(d) && d !== undefined && d !== null;

    const _this = this;
    const xCommon = this.filteredData.common.map(element => this.xScale(element));
    const midpoints = xCommon.map((v, i) => {
      if (i - 1 >= 0) {
        const result = v - ((v - xCommon[i-1]) / 2);
        return result;
      }
      return v;
    });
    // const xValue = x.invert(coord[0]);
    const iCommon = d3.bisect(midpoints, this.coord[0]) - 1;
    const xDistance = xCommon[iCommon] || 0;
    // const yDistance = y(this.data.series[0].values[iCommon]);

    if (iCommon > -1 && !this.tooltip.isHidden) {
      this.canvas.selectAll('.tooltip-circle')
        .attr('opacity', d => this.filteredData.series.filter(serie => serie.name === d.name).length < 1 ? 0 : 1)
        .each(function() {
          if (isSmooth) {
            d3.select(this)
              .transition(transition)
              .duration($this.animationSpeed)
              .attr('cx', xDistance)
              .attr('cy', d => _this.yScale(d.values[iCommon]));
          } else {
            d3.select(this)
              .attr('cx', xDistance)
              .attr('cy', d => _this.yScale(d.values[iCommon]));
          }
        });

      // Position tooltip-line
      this.tooltipLine
        .attr('opacity', 1)
        .attr('d', `M0,${0}L0,${this.height}`)
        .each(function() {
          if (isSmooth) {
            d3.select(this)
              .transition()
              .duration($this.animationSpeed)
              .attr('transform', `translate(${xDistance},0)`);
          } else {
            d3.select(this).attr('transform', `translate(${xDistance},0)`);
          }
        });

      // Update tooltip (next to the mouse)
      let xUnit;
      if (this.x.isTime) {
        const formatTitle = (this.format.input == '%H:%M-%d') ? '%H:%M' : this.format.input;
        xUnit = Format.formatTime(formatTitle)(this.filteredData.common[iCommon]);
      } else {
        const label = Format.formatNumber(this.tooltip.format.title)(this.filteredData.common[iCommon]);
        xUnit = this.filteredData.common[iCommon];
        // if (isNaN(label)) {
        //   xUnit = this.filteredData.common[iCommon];
        // } else {
        //   xUnit = this.x.unit + ' ' + label;
        // }
      }

      const valueFunc = d => {
        if (isDefinedFunc(d)) {
          return Format.formatNumber(this.tooltip.format.value)(d);
        }
        return 'NA';
      };

      this.tooltipBox.update(
        [
          {
            line: true,
            values: [
              { value: xUnit },
              { value: this.y.unit }
            ]
          },
          ...this.filteredData.series.map(d => ({
            values: [
              {
                icon: ['icon', 'icon-alarm-level6', this.colorScale.get()(d.name)].join(' '),
                value: d.name
              },
              {
                bold: true,
                value: valueFunc(d.values[iCommon])
              }
            ]
          }))
        ]
      );
    }
  }

  /**
   * No description.
   * @private
   */
  hideTooltip() {
    this.tooltipLine.attr('opacity', 0);
    this.canvas.selectAll('.tooltip-circle').attr('opacity', 0);
  }

  /**
   * No description.
   * @private
   */
  interruptTransition() {
    this.canvas.selectAll('.tooltip-circle').interrupt();
    this.tooltipLine.interrupt();
  }

  /**
   * Sorts the common data in increasing order (date or numerical)
   * @param {array} commonData - array of common continuous data
   * @param {boolean} isDate - specifies if the chart uses Date values
   * @private
   */

  _sortCommonData(commonData, isDate) {
    // Note: to perform the bisection correctly, the array must be ordered
    if (isDate) {
      commonData.sort((a, b) =>
        new Date(a) - new Date(b)
      );
    } else {
      commonData.sort((a, b) => a - b);
    }
  }

  /**
   * Highlight one common element in all series
   * @param {String} key - The key matching the common element
   * @private
   */

  _highlight(key) {
    const lines = this.canvas.selectAll('.line');
    if (key) {
      lines.attr('opacity', d => d.name === key ? '1' : '.2');
    } else {
      lines.attr('opacity', '1');
    }
  }

  /**
   * Sorts the input data array so that it can be used by the line chart.
   * @param {Object} data - The data object to store.
   * @param {boolean} isTime - If common array contains datetime objects.
   * @public
   */
  static sort(data, isTime = true) {
    const sortArray = [];
    data.common.forEach((common, i) => {
      const object = {
        common,
        values: []
      };
      data.series.forEach(serie => {
        object.values.push(serie.values[i]);
      });
      sortArray.push(object);
    });

    if (isTime) {
      sortArray.sort((a, b) => new Date(a.common) - new Date(b.common));
    } else {
      sortArray.sort((a, b) => a.common - b.common);
    }

    // Insert the data into the array again.
    sortArray.forEach((object, i) => {
      data.common[i] = object.common;
      data.series.forEach((serie, j) => data.series[j].values[i] = object.values[j]);
    });
  }

  /**
   * Recalculates the left margin of the chart if the width of the y-axis values are greater than the current margin.
   * @private
   * @param {number[]} yValues The y-axis tick values.
   * @return {boolean} True if the margins where updated otherwise false.
   */
  updateLeftMargin(yValues) {
    // Approximately width of a 14px font size character in Ericsson Hilda font
    const charWidth = 10;

    if(this.y.tickFormat || this.y.isTime) {
      const formatter = Format.formatAxis(this.y.tickFormat, this.y.isTime);
      yValues = yValues.map(value => formatter(value));
    }

    // Calculate the max amount of characters among the y-axis tick values
    const charLength = this.y.isLogarithmic ? 4 : Math.max(...yValues
      .map(value => value.toString().split(/[.,]/).join('').length)
    );

    // Calculate new margin
    const newMargin = charLength*charWidth + this.axisPadding;

    /**
     * Update the left margin of the chart and the dimensions of the
     * of the stage the current left margin doesn't match the dynamic margin
     */
    if(this.margin.left !== newMargin) {
      this.margin.left = newMargin;
      this.stage.updateChartDimensions(this.margin);

      return true;
    }
    return false;
  }
}
