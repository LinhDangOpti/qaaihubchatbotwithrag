/**
 * @file Module to create Bubble Chart.
 * @requires d3
 * @requires Stage
 * @requires Axis
 * @requires GeneralLegend
 * @requires ColorScale
 * @requires GeneralTooltip
 */

import * as d3 from 'd3';
import { Stage } from '../common/Stage';
import { Axis } from '../common/Axis';
import { ColorScale } from '../common/ColorScale';
import { GeneralLegend } from '../common/GeneralLegend';
import { GeneralTooltip } from '../common/GeneralTooltip';
import { Format } from '../common/Format';
import { EmptyState } from '../../empty-state/EmptyState';

import { regressionLinear } from '../common/regression';
import { hasValues, toggleChartVisibility } from '../common/utils';

/**
 * Class representing a bubble chart.
 * @requires d3
 * @requires Stage
 * @requires Axis
 * @requires GeneralLegend
 * @requires ColorScale
 * @requires GeneralTooltip
 */
export class BubbleChart {

  /**
   * Create a chart.
   * @param {Object} props - The properties to initialize the stage.
   * @param {Object} props.data - The data necessary to draw the chart.
   * @param {HTMLElement} props.element - The DOM element to append the chart.
   * @param {number} [props.height] - The height of the chart.
   * @param {Object} [props.margin] - The top, right, bottom and left margins.
   * @param {number} [props.margin.top] - The top margin.
   * @param {number} [props.margin.right] - The right margin.
   * @param {number} [props.margin.bottom] - The bottom margin.
   * @param {number} [props.margin.left] - The left margin.
   * @param {string} [props.x] - The X axis properties.
   * @param {string} [props.x.unit] - The unit of the X axis.
   * @param {string} [props.x.tickFormat] - Format used for X axis (see D3 formats).
   * @param {boolean} [props.x.startFromZero] - If X axis starts on zero.
   * @param {boolean} [props.x.isLogarithmic] - If X axis is logarithmic.
   * @param {string} [props.y] - The Y axis properties.
   * @param {boolean} [props.y.min] - Y axis min value
   * @param {boolean} [props.y.max] - Y axis min value
   * @param {string} [props.y.unit] - The unit of the Y axis.
   * @param {string} [props.y.tickFormat] - Format used for Y axis (see D3 formats).
   * @param {boolean} [props.y.startFromZero] - If Y axis starts on zero.
   * @param {boolean} [props.y.isLogarithmic] - If Y axis is logarithmic.
   * @param {string} [props.r] - The R axis properties.
   * @param {string} [props.r.tickFormat] - Format used for R axis (see D3 formats).
   * @param {Object} [props.tooltip] - Tooltip properties.
   * @param {string} [props.diameter.min] - Min diameter or circle.
   * @param {string} [props.diameter.max] - Max diameter or circle.
   * @param {Object} [props.trendline] - The trendline properties.
   * @param {boolean} [props.trendline.show] - If trendline should be displayed.
   * @param {string} [props.trendline.type] - The type of trendline (currently only 'linear').
   * @param {boolean} [props.legend.isHidden] - If true, the legend becomes hidden.
   * @param {Object} [props.error] - Empty state settings.
   */
  constructor(props) {
    this.data = props.data;
    this.element = props.element;
    this.colorScheme = props.colorS;
    this.margin = {
      left: 48,
      right: 24,
      top: 24,
      bottom: 32,
      ...props.margin
    };
    this.height = props.height || 250;
    this.trendline = { show: false, type: 'linear', ...props.trendline };
    this.x = { unit: '', startFromZero: false, isLogarithmic: false, ...props.x };
    this.y = { unit: '', startFromZero: false, isLogarithmic: false, ...props.y };
    this.r = { unit: '', min: 14, max: 64, ...props.r };

    this.colorScale = props.colorScale || this._newColorScale();

    this.tooltip = {
      format: {
        title: null,
        value: ','
      },
      ...props.tooltip
    };

    this.legendProps = {
      isHidden: false,
      ...props.legend
    };

    this.axisPadding = 8;
    this.fontSize = 14;
    this.animationSpeed = 400;

    this.yScale = null;
    this.xScale = null;

    // Default dot diameter 14x14, same as icon in legend pill. Maximum dot diameter 64x64
    this.diameter = { min: 14, max: 64, ...props.diameter};
    this.radiusMin = this.diameter.min > 2 ? this.diameter.min / 2 : 1;
    this.radiusMinHover = Math.max(this.radiusMin, 1);
    this.radiusMax = this.diameter.max < 320 ? this.diameter.max / 2 : 160;
    // this.radiusMax = +(this.height * 0.1).toFixed(); - alternative

    if (this.radiusMax < this.radiusMin) this.radiusMax = this.radiusMin;

    if (this.y.unit || this.r.unit) {
      this.margin.top += this.fontSize + this.axisPadding;
    }

    if (this.x.unit) {
      this.margin.bottom += this.fontSize + this.axisPadding;
    }

    this.emptyState = props.error || null;

    this.id = Date.now();

    this.values = [];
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
    this.canvas.classed('bubble-chart', true);

    // this._reorderColorScale();
    this._initLegend();
    if(!this.tooltip.isHidden){
      this._initTooltip();
    } 
    this._initEmptyState();

    this.draw();
  }

  /**
   * Draw the chart based on data.
   * @public
   * @param {Object} data The data necessary to draw the chart.
   * @param {ColorScale} colorScale The colorScale to use on the chart.
   */
  draw(data, colorScale) {
    this.data = data || this.data;

    if (!this.legend.pills.length && !this.legendProps.isHidden) {
      d3.select(this.element).selectAll('.chart-legend').remove();

      this.colorScale = colorScale || this._newColorScale();
      this._initLegend();
    }

    this.width = this.stage.getCanvasWidth();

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

    // Order by size, so smaller circle placed on top of large ones
    this.values = this._getValues().sort((a,b) => b.r - a.r);

    this._createX();
    this._createY();
    this._createSizeLegend();

    if(!this.tooltip.isHidden){
      this._drawCrosshair();
    } 
    if (this.trendline.show) {
      this._drawTrendlines();
    }

    // Dots should be above crosshair for proper display of tooltip
    this._drawDots();
  }

  /**
   * No description.
   * @private
   */
  _reorderColorScale() {
    // Fix domain so colors order stays correct when values are sorted
    this.colorScale.colorScale.domain(this.data.series.map(s => s.name));
  }

  /**
   * Initialize legend.
   * @private
   */
  _initLegend() {
    this.legend = new GeneralLegend({
      element: this.element,
      draw: this.draw.bind(this),
      hidden: this.legendProps.isHidden,
      highlight: this._highlight.bind(this),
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
      hoverClass: ['dot-hover', 'trendline-hover']
    });
    this.tooltipBox.init();
  }

  /**
   * Initialize empty state.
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
   * Create X axis
   * @private
   */
  _createX() {
    let xMin = d3.min(this.values, (d) => d.x);
    let xValueMin = xMin;
    let xMax = d3.max(this.values, (d) => d.x);

    // Logarithmic scale can't start with 0
    if (this.x.startFromZero && !this.x.isLogarithmic) {
      xMin = xMin < 0 ? xMin : 0;
    }
    /*
     * Solution taken from stackoverflow
     * https://stackoverflow.com/questions/20960797
     */
    const xMinRange = 0;
    const xMaxRange = this.width;
    const radiusOnXScale = this.radiusMax - this.width * this.radiusMax / (this.width + this.radiusMax * 2);

    // Create temporary scale with extended range
    const xScaleTemp = this.x.isLogarithmic ? d3.scaleLog() : d3.scaleLinear();
    xScaleTemp
      .domain([xMin, xMax])
      .range([xMinRange + this.radiusMax, xMaxRange - this.radiusMax]);

    // Get new domain values
    xMin = Math.round(xScaleTemp.invert(xMinRange - radiusOnXScale) * 100) / 100;
    xMax = Math.round(xScaleTemp.invert(xMaxRange + radiusOnXScale) * 100) / 100;
    if(this.x.startFromZero && !this.x.isLogarithmic && xValueMin >= xScaleTemp.invert(this.radiusMax * 2)){
      xMin = 0;
    }

    // Create the scale with extended domain
    this.xScale = this.x.isLogarithmic ? d3.scaleLog() : d3.scaleLinear();
    this.xScale
      .domain([xMin, xMax])
      .range([xMinRange, xMaxRange])
      .nice();

    this.xAxis = new Axis({
      position: 'bottom',
      canvas: this.canvas,
      x: this.xScale,
      width: this.width,
      height: this.height,
      margin: this.margin,
      fontSize: this.fontSize,
      axisPadding: this.axisPadding,
      tickFormat: (d,i) => {
        if(d < 1 && d > -1){ return d }
        else{ return d3.format('~s')(d) }
      },
      unit: this.x.unit,
      hasDomain: true,
      hasGrid: true
    });
    this.xAxis.init();
  }


  /**
   * Create Y axis
   * @private
   */
  _createY() {
    let yMin = d3.min(this.values, (d) => d.y);
    let yValueMin = yMin;
    let yMax = d3.max(this.values, (d) => d.y);

    // Logarithmic scale can't start with 0
    if (this.y.startFromZero && !this.y.isLogarithmic) {
      yMin = yMin < 0 ? yMin : 0;
    }

    /*
     * Solution taken from stackoverflow
     * https://stackoverflow.com/questions/20960797
     */
    const yMinRange = this.height;
    const yMaxRange = 0;
    const radiusOnYScale = this.radiusMax - this.height * this.radiusMax / (this.height + this.radiusMax * 2);

    // Create temporary scale with extended range
    const yScaleTemp = this.y.isLogarithmic ? d3.scaleLog() : d3.scaleLinear();
    yScaleTemp
      .domain([yMin, yMax])
      .range([yMinRange - this.radiusMax, yMaxRange + this.radiusMax]);

    // Get new domain values
    yMin = Math.round(yScaleTemp.invert(yMinRange + radiusOnYScale) * 100) / 100;
    yMax = Math.round(yScaleTemp.invert(yMaxRange - radiusOnYScale) * 100) / 100;
    if (this.y.startFromZero && !this.y.isLogarithmic && yValueMin >= yScaleTemp.invert(yMinRange - this.radiusMax * 2)) {
      yMin = 0;
    }

    // Create the scale with extended domain
    this.yScale = this.y.isLogarithmic ? d3.scaleLog() : d3.scaleLinear();
    this.yScale
      .domain([yMin, yMax])
      .range([yMinRange, yMaxRange])
      .nice();

    this.yAxis = new Axis({
      position: 'left',
      canvas: this.canvas,
      y: this.yScale,
      width: this.width,
      height: this.height,
      margin: this.margin,
      fontSize: this.fontSize,
      axisPadding: this.axisPadding,
      ticks: this.height / 80,
      tickFormat: (d,i) => {
        if(d < 1 && d > -1){ return d }
        else{ return d3.format('~s')(d) }
      },
      unit: this.y.unit,
      unitWidth: this.width / 2 + this.margin.left - this.fontSize - this.axisPadding - 16,
      hasDomain: true,
      hasGrid: true
    });
    this.yAxis.init();
  }

  /**
   * Legend for size of bubble
   * @private
   */
  _createSizeLegend() {
    const min = d3.min(this.values, d => d.r);
    const max = d3.max(this.values, d => d.r);
    const translateY = this.fontSize + this.axisPadding;

    const sizeLegend = this.canvas.select('.size-legend').empty() ?
      this.canvas.append('g').classed('size-legend', true) :
      this.canvas.select('.size-legend');

    // Same as Y label position
    sizeLegend.attr('transform', `translate(${this.width}, -${this.fontSize + this.axisPadding})`);

    sizeLegend.select('text').remove();

    const text = sizeLegend.append('text').attr('text-anchor', 'end');

    // const icon = text.append('tspan')
    //   .attr('class', 'icon icon-circle-dashed')
    //   .attr('font-size', '16px');

    // Use content value of ':before' because icon code can change
    // icon.text((getComputedStyle(icon.nodes()[0], ':before').content).slice(1, -1));

    text.append('tspan')
      .attr('dx', '8')
      .attr('dy', '0')
      .text(this.r.unit ? `R value = ${this.r.unit}` : '')
      .call(this._unitTextEllipsis, this.width / 2 + this.margin.right - translateY - 16);

    // text.append('tspan')
    //   .attr('dx', '16')
    //   .text(`Min: ${min ? Format.formatNumber(this.r.tickFormat)(min) : '-'}`);

    // text.append('tspan')
    //   .attr('dx', '16')
    //   .text(`Max: ${max ? Format.formatNumber(this.r.tickFormat)(max) : '-'}`);
  }

  /**
   * Prevent unit text collapse to each other
   * @private
   */

  _unitTextEllipsis(text, width) {
    const characters = text.text().split("").reverse();
    let character, characterGroup = [];
    while (character = characters.pop()) {
      characterGroup.push(character);
      text.text(characterGroup.join(""));
      if (text.node().getComputedTextLength() > width) {
        characterGroup.push('...');
        text.text(characterGroup.join(""));
        break;
      }
    }
  }

  /**
   * Returns merged array of values.
   * @private
   * @return {{name: string, x: number, y: number, r: number, series: string}[]} Array of objects
   */
  _getValues() {
    let data = [];
    if (this.filteredData.series) {
      data = [].concat(...this.filteredData.series.map(ser => ser.values.map(val => ({...val, series: ser.name}))));
    }
    return data;
  }

  /**
   * Draw dots.
   * @private
   */
  _drawDots() {
    const rScale = d3.scaleSqrt()
      .domain(d3.extent(this.values.map(d => d.r)))
      .range([ this.radiusMin, this.radiusMax]);

    const dotsContainer = this.canvas.select('.dots').empty() ?
      this.canvas.append('g').classed('dots', true) :
      this.canvas.select('.dots');

    const dotGroups = dotsContainer
      .selectAll('.dot-group')
      .data(this.values, (d) => d.name)
      .attr('class', d => 'dot-group ' + this.colorScale.get()(d.series));

    // Enter new elements presented in new data
    const dotGroupsEnter = dotGroups
      .enter()
      .append('g')
      .attr('class', d => 'dot-group ' + this.colorScale.get()(d.series));

    dotGroupsEnter
      .append('circle')
      .attr('class', d => 'dot')
      .style('pointer-events', 'none')
      // .attr('class', d => 'dot ' + this.colorScale.get()(d.series))
      .attr('cx', d => this.xScale(d.x))
      .attr('cy', d => this.yScale(d.y))
      .attr('r',  0)
      .transition()
      .duration(this.animationSpeed)
      .attr('r',  d => rScale(d.r));

    dotGroupsEnter
      .append('circle')
      .attr('class', 'dot-hover')
      .attr('cx', d => this.xScale(d.x))
      .attr('cy', d => this.yScale(d.y))
      .attr('r', d => Math.max(this.radiusMinHover, rScale(d.r)))
      .attr('fill', 'blue')
      .attr('opacity', 0)
      .on('mouseover', (event, group) => {
        const all = dotsContainer.selectAll('.dot');

        /**
         * | Dot name           |
         * | __________________ |
         * | () Series          |
         * | x unit       dot.x |
         * | y unit       dot.y |
         * | r unit       dot.r |
         * |                    |
         *  --------------------
         */
        this.tooltipBox.update([
          {
            line: true,
            values: [
              { value: group.name },
              { value: '' }
            ]
          },
          {
            values: [
              {
                icon: ['icon', 'icon-alarm-level6', this.colorScale.get()(group.series)].join(' '),
                value: group.series
              },
              { value: '' }
            ]
          },
          {
            values: [
              { value: this.x.unit },
              { value: Format.formatNumber(this.tooltip.format.value)(group.x), bold: true }
            ]
          },
          {
            values: [
              { value: this.y.unit },
              { value: Format.formatNumber(this.tooltip.format.value)(group.y), bold: true }
            ]
          },
          {
            values: [
              { value: this.r.unit },
              { value: Format.formatNumber(this.tooltip.format.value)(group.r), bold: true }
            ]
          }
        ]);

        all.attr('opacity', '.2');
        this.canvas.selectAll('.trendline').attr('opacity', '.2');

        d3.select(d3.select(event.currentTarget.parentNode).selectAll('.dot').nodes()[0]).attr('opacity', 1);

        // Show crosshair intersecting dot center, text is hidden
        this.crosshair.select('.crosshair-line-x')
          .attr('x1', this.xScale(group.x)).attr('y1', 0)
          .attr('x2', this.xScale(group.x)).attr('y2', this.height);

        this.crosshair.select('.crosshair-line-y')
          .attr('x1', 0).attr('y1', this.yScale(group.y))
          .attr('x2', this.width).attr('y2', this.yScale(group.y));

        this.crosshair.attr('opacity', 1);
        this.crosshair.select('.crosshair-text').attr('opacity', 0);
      })
      .on('mouseout', () => {
        const all = dotsContainer.selectAll('.dot');
        all.attr('opacity', '1');
        this.canvas.selectAll('.trendline').attr('opacity', '1');

        // Hide crosshair
        this.crosshair.attr('opacity', 0);
        this.crosshair.select('.crosshair-text').attr('opacity', 1);
      });

    // Update old elements presented in new data
    dotGroups
      .select('.dot')
      .transition()
      .duration(this.animationSpeed)
      .attr('cx', d => this.xScale(d.x))
      .attr('cy', d => this.yScale(d.y))
      .attr('r',  d => rScale(d.r));

    dotGroups
      .select('.dot-hover')
      .transition()
      .duration(this.animationSpeed)
      .attr('cx', d => this.xScale(d.x))
      .attr('cy', d => this.yScale(d.y))
      .attr('r',  d => rScale(d.r));

    // Exit old elements not presented in new data
    dotGroups.exit().remove();
  }

  /**
   * Draw trend line.
   * @private
   */
  _drawTrendlines() {
    // Create a clip path
    let clipPath = this.canvas.select('defs');

    if (clipPath.empty()) {
      clipPath = this.canvas.append('defs');
      clipPath.append('clipPath')
        .attr('id', this.id)
        .append('rect')
        .classed('clip-rectangle', true)
        .attr('y', -1);
    }

    clipPath
      .select('rect')
      .attr('width', this.width)
      .attr('height', this.height + 1);

    const xMin = d3.min(this.values, (val) => val.x);
    const xMax = d3.max(this.values, (val) => val.x);
    const trendData = [];

    this.filteredData.series.forEach((series) => {
      const coeff = regressionLinear(series.values);
      if (coeff.length) {
        trendData.push({
          name: series.name,
          a: coeff[0],
          b: coeff[1],
          rSquared: coeff[2],
          coords: [xMin, coeff[0] * xMin + coeff[1], xMax, coeff[0] * xMax + coeff[1]]
        });
      }
    });

    const trendsContainer = this.canvas.select('.trendlines').empty() ?
      this.canvas.append('g')
        .classed('trendlines', true)
        .attr('clip-path', `url(#${this.id})`) :
      this.canvas.select('.trendlines');

    const trendGroups = trendsContainer
      .selectAll('.trendline-group')
      .data(trendData, d => d.name);

    const trendGroupsEnter = trendGroups
      .enter()
      .append('g')
      .attr('class', 'trendline-group');

    trendGroupsEnter
      .append('line')
      .attr('class', (d) => `trendline ${this.colorScale.get()(d.name)}`)
      .attr('stroke-width', 1)
      .attr('x1', (d) => this.xScale(d.coords[0]))
      .attr('y1', (d) => this.yScale(d.coords[1]))
      .attr('x2', (d) => this.xScale(d.coords[2]))
      .attr('y2', (d) => this.yScale(d.coords[3]));

    trendGroupsEnter
      .append('line')
      .attr('class', 'trendline-hover')
      .attr('x1', (d) => this.xScale(d.coords[0]))
      .attr('y1', (d) => this.yScale(d.coords[1]))
      .attr('x2', (d) => this.xScale(d.coords[2]))
      .attr('y2', (d) => this.yScale(d.coords[3]))
      .attr('stroke', 'blue')
      .attr('stroke-width', 8)
      .attr('opacity', 0)
      .on('mouseover', (_event, d) => {
        // Linear regression equation: y = ax + b
        this.tooltipBox.update([
          {
            line: true,
            values: [
              { value: 'Linear trend' },
              { value: '' }
            ]
          },
          {
            values: [
              {
                icon: ['icon', 'icon-alarm-level6', this.colorScale.get()(d.name)].join(' '),
                value: d.name
              },
              { value: '' }
            ]
          },
          {
            values: [
              { value: `y = ${d['a'].toFixed(3)} x ${d['b'] >= 0 ? '+': '-'} ${Math.abs(d['b'].toFixed(3))}` },
              { value: '' }
            ]
          },
          {
            values: [
              { value: 'R-squared' },
              { value: d['rSquared'].toFixed(3), bold: true }
            ]
          }
        ]);

        // Highlight trend line and corresponding dots
        this.canvas.selectAll('.dot').each((dd, i, selection) => {
          d3.select(selection[i]).attr('opacity', dd.series === d.name ? '1' : '.2');
        });
        this.canvas.selectAll('.trendline').each((dd, i, selection) => {
          d3.select(selection[i]).attr('opacity', dd.name === d.name ? '1' : '.2');
        });

      })
      .on('mouseout', () => {
        this.canvas.selectAll('.dot').attr('opacity', '1');
        this.canvas.selectAll('.trendline').attr('opacity', '1');
      });

    trendGroups
      .select('.trendline')
      .transition()
      .duration(this.animationSpeed)
      .attr('x1', (d) => this.xScale(d.coords[0]))
      .attr('y1', (d) => this.yScale(d.coords[1]))
      .attr('x2', (d) => this.xScale(d.coords[2]))
      .attr('y2', (d) => this.yScale(d.coords[3]));

    trendGroups
      .select('.trendline-hover')
      .transition()
      .duration(this.animationSpeed)
      .attr('x1', (d) => this.xScale(d.coords[0]))
      .attr('y1', (d) => this.yScale(d.coords[1]))
      .attr('x2', (d) => this.xScale(d.coords[2]))
      .attr('y2', (d) => this.yScale(d.coords[3]));

    trendGroups.exit().remove();
  }

  /**
   * Draw crosshair.
   * @private
   */
  _drawCrosshair() {
    this.crosshair = this.canvas.select('.crosshair');

    if (this.crosshair.empty()) {
      this.crosshair = this.canvas.append('g')
        .attr('class', 'crosshair');

      this.crosshair.append('line')
        .attr('class', 'crosshair-line-x');

      this.crosshair.append('line')
        .attr('class', 'crosshair-line-y');

      this.crosshair.append('text')
        .attr('class', 'crosshair-text');
    }

    // Mouse area should be above crosshair for proper mouseenter / mouseleave
    this.mouseArea = this.canvas.select('.mouse-area').empty() ?
      this.canvas.append('svg:rect').classed('mouse-area', true) :
      this.canvas.select('.mouse-area');

    this.mouseArea
      .attr('width', this.width)
      .attr('height', this.height)
      .attr('fill', 'blue')
      .attr('opacity', '0')
      .attr('pointer-events', 'all')
      .on('mouseenter', () => this.crosshair.attr('opacity', 1))
      .on('mouseleave', () => this.crosshair.attr('opacity', 0))
      .on('mousemove', (event) => this._onMousemove.bind(this)(event));
  }

  /**
   * Handle mouse move over `.mouse-area`.
   * @private
   */
  _onMousemove(event) {
    const mouse = d3.pointer(event);
    const mouseX = this.xScale.invert(mouse[0]);
    const mouseY = this.yScale.invert(mouse[1]);

    this.crosshair.select('.crosshair-line-x')
      .attr('x1', mouse[0]).attr('y1', 0)
      .attr('x2', mouse[0]).attr('y2', this.height);

    this.crosshair.select('.crosshair-line-y')
      .attr('x1', 0).attr('y1', mouse[1])
      .attr('x2', this.width).attr('y2', mouse[1]);

    this.crosshair.select('.crosshair-text')
      .attr('x', mouse[0] + 3)
      .attr('y', mouse[1] - 4)
      .text(`${mouseX.toFixed(2)}, ${mouseY.toFixed(2)}`);
  }

  /**
   * Highlight one common element in all series.
   * @private
   * @param {String} key The key matching the common element.
   */
  _highlight(key) {
    const dots = this.canvas.selectAll('.dot');
    const trendlines = this.canvas.selectAll('.trendline');

    if (key) {
      dots.attr('opacity', d => d.series === key ? '1' : '.2');
      trendlines.attr('opacity', d => d.name === key ? '1' : '.2');
    } else {
      dots.attr('opacity', '1');
      trendlines.attr('opacity', '1');
    }
  }

  /**
   * Destroy the chart and associated events.
   * @public
   */
  destroy() {

  }
}
