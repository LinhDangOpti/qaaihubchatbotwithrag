/**
 * @file Module to create Horizontal Bar Chart component.
 * @requires d3
 * @requires Stage
 * @requires Axis
 * @requires Legend
 * @requires ColorScale
 */

import * as d3 from 'd3';

import { Stage } from '../common/Stage';
import { Axis } from '../common/Axis';
import { Legend } from '../common/Legend';
import { ColorScale } from '../common/ColorScale';
import { EmptyState } from '../../empty-state/EmptyState';
import { Format } from '../common/Format';
import { hasValues, toggleChartVisibility } from '../common/utils';
import { Helper } from '../common/Helper';

/**
 * Class representing a horizontal bar chart.
 */
export class HorizontalBarChart {

  /**
   * Setup chart properties.
   * @param {Object} props - The properties to initialize the stage.
   * @param {Object} props.data - The data necessary to draw the chart.
   * @param {HTMLElement} props.element - The DOM element to append the chart.
   * @param {number} [props.height] - The height of the chart.
   * @param {Object} [props.margin] - The top, right, bottom and left margins.
   * @param {number} [props.margin.top] - The top margin.
   * @param {number} [props.margin.right] - The right margin.
   * @param {number} [props.margin.bottom] - The bottom margin.
   * @param {number} [props.margin.left] - The left margin.
   * @param {Object[]} [props.thresholds] - Thresholds that can be added to a chart.
   * @param {number} [props.thresholds[].moreThan] - Sets the positive threshold.
   * @param {number} [props.thresholds[].lessThan] - Sets the negative threshold.
   * @param {string} [props.thresholds[].color] - Threshold color (green, red).
   * @param {string} [props.x] - The X axis properties
   * @param {string} [props.x.unit] - The unit of the X axis
   * @param {string} [props.x.tickFormat] - The tick format for the X axis
   * @param {function} [props.onSelect] - A method to react to serie selections.
   * @param {Object} [props.error] - Empty state settings
   */

  constructor(props) {
    this.data = props.data;
    this.element = props.element;
    this.colorScheme = props.colorS;
    this.margin = {
      left: 12,
      right: 24,
      top: 16,
      bottom: 32,
      ...props.margin
    };

    this.height = props.height || 250;
    this.thresholds = props.thresholds;
    this.x = {
      unit: '',
      ...props.x
    };

    this.colorScale = props.colorScale || this._newColorScale();

    this.axisPadding = 8;
    this.fontSize = 14;
    this.barWidth = 12;
    this.animationSpeed = 400;

    if (this.thresholds) {
      this.margin.top += 8;
    }

    this.tooltip = {
      ...props.tooltip
    };

    if (this.x.unit) {
      this.margin.bottom += this.fontSize + this.axisPadding;
    }

    this.emptyState = props.error || null;
    this.onSelect = props.onSelect || (() => {});
    this.isHorizontal = true;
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
   * Initialize the chart.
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
    this._initEmptyState();

    this.draw();
  }

  /**
   * Destroy the chart and associated events.
   * @public
   */

  destroy() {
    this.stage.destroy();
  }

  _initLegend() {
    this.legend = new Legend({
      element: this.element,
      data: this.data,
      draw: this.draw.bind(this),
      margin: this.margin,
      colorScale: this.colorScale
    });
    this.legend.init();
  }

  /**
   * Initialize empty state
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
   * Draw the chart based on data.
   * @public
   * @param data - The data necessary to draw the chart.
   * @param {ColorScale} colorScale - The colorScale to use on the chart.
   */

  draw(data, colorScale) {
    this.data = data || this.data;

    if (!this.legend.pills.length) {
      d3.select(this.element).selectAll('.chart-legend').remove();

      this.colorScale = colorScale || this._newColorScale();
      this._initLegend();
    }

    this.data = this.legend.filter(this.data);
    this.width = this.stage.getCanvasWidth();

    toggleChartVisibility(this.element, hasValues(this.data));

    if (!hasValues(this.data)) {
      return;
    }

    this.yScale = d3.scaleBand()
      .domain(this.data.common)
      .rangeRound([this.axisPadding, this.height])
      .paddingInner(1)
      .paddingOuter(0.4);

    const xMin = d3.min(this.data.series, d => {
      const mainValues = d.values.map(item => Helper.extractValue(item)['mainValue'] - Helper.extractValue(item)['errorMin']);
      return d3.min(mainValues) >= 0 ? 0 : d3.min(this.data.series, d => d3.min(mainValues));
    });
    
    const xMax = d3.max(this.data.series, d => {
      const mainValues = d.values.map(item => Helper.extractValue(item)['mainValue'] + Helper.extractValue(item)['errorMax']);
      return d3.max(mainValues)
    });

    this.xScale = d3.scaleLinear()
      .domain([xMin, xMax])
      .nice()
      .range([0, this.width]);

    const axis = new Axis({
      position: 'bottom',
      canvas: this.canvas,
      x: this.xScale,
      width: this.width,
      height: this.height,
      margin: this.margin,
      fontSize: this.fontSize,
      axisPadding: this.axisPadding,
      thresholds: this.thresholds,
      tickFormat: (d) => d3.format('.2s')(d).replace('.0', ''),
      unit: this.x.unit
    });

    axis.init();

    const isMinLargerThanMax = Math.abs(xMin) > Math.abs(xMax);
    const textWidth = isMinLargerThanMax ? (this.stage.width * Math.abs(xMin) / (Math.abs(xMin) + Math.abs(xMax))) : (this.stage.width * Math.abs(xMax) / (Math.abs(xMin) + Math.abs(xMax)));
    const hasLabelSpace =
      this.height / this.data.common.length > this.fontSize + this.axisPadding + this.barWidth * 2;

    const barGroups = this.canvas
      .classed('bar-chart', true)
      .selectAll('.bar-group')
      .data(this.data.common);

    const barGroupsEnter = barGroups
      .enter()
      .append('g')
      .classed('bar-group', true);

    barGroupsEnter
      .append('g')
      .classed('label', true)
      .classed('text', true)
      .classed('hidden', !hasLabelSpace)
      .attr('x', isMinLargerThanMax ? -3 : 2)
      .attr('y', -this.barWidth - 2)
      .attr('text-anchor', isMinLargerThanMax ? 'end' : 'start')
      .style('pointer-events', 'none')
      .text(d => d)
      .call(Helper.breakTextIntoLines, textWidth - 72, isMinLargerThanMax)
      .classed('empty-common', d => d.startsWith('z-empty-common-'));
    
    if (!this.tooltip.isHidden) {
      barGroupsEnter
        .append('text')
        .classed('label', true)
        .classed('value', true)
        .attr('y', -this.barWidth - 2)
        .attr('text-anchor', isMinLargerThanMax ? 'end' : 'start')
        .text((d, i) => Format.formatNumber(',')(Helper.extractValue(Helper.extractValue(this.data.series[0].values[i])['mainValue'])['mainValue']).replace(/,/g, ''))
        .classed('label', true)
        .classed('value', true)
        .classed('hidden', !hasLabelSpace)
        .classed('empty-common', (d, i) => Helper.extractValue(this.data.series[0].values[i])['mainValue'] == 0)
        .transition()
        .duration(0)
        .attr('x', function(d, i, j) {
          const labelTextLength = d3.select(j[i].parentNode).select('.label.text').node().getBoundingClientRect().width + 16;
          return isMinLargerThanMax ? -labelTextLength : labelTextLength;
        });
    }

    barGroups
      .select('.label.value')
      .text((d, i) => Format.formatNumber(',')(Helper.extractValue(this.data.series[0].values[i])['mainValue']).replace(/,/g, ''));

    barGroups
      .selectAll('.line-hover')
      .attr('x1', -this.width)
      .attr('x2', this.width);

    barGroupsEnter
      .merge(barGroups)
      .transition()
      .duration(0)
      .attr('transform', d => `translate(${isNaN(this.xScale(0)) ? 1 : this.xScale(0) + 1}, ${this.yScale(d)})`);

    const barData = (d, i) => {
      const prevValues = [];
      return this.data.series.map((s, k) => {
        const getPrevious = () => {
          if (k === 0) {
            return 0;
          } else {
            prevValues.push(Helper.extractValue(this.data.series[k - 1].values[i])[mainValue]);
            return prevValues.reduce((a, b) => a + b);
          }
        };

        const barsData = {
          key: s.name,
          value: Helper.extractValue(s.values[i])["mainValue"],
          previous: getPrevious(),
          err: Helper.extractValue(s.values[i])["errorValue"],
          errMax: Helper.extractValue(s.values[i])["errorMax"],
          errMin: Helper.extractValue(s.values[i])["errorMin"]
        }

        return barsData;
      });
    }

    const bars = barGroupsEnter
      .merge(barGroups)
      .selectAll('.bar')
      .data(barData);

    const errs = barGroupsEnter
      .merge(barGroups)
      .selectAll('.err')
      .data(barData);

    const getThresholdsClass = d => {
      let color = '';
      if (this.thresholds) {
        this.thresholds
          .sort((a, b) => a.moreThan - b.moreThan || b.lessThan - a.lessThan)
          .forEach(t => {
            if (t.moreThan && d.value >= t.moreThan || t.lessThan && d.value <= t.lessThan) {
              color = t.color;
            }
          });
      }
      return color;
    };

    bars
      .enter()
      .append('line')
      .merge(bars)
      .style('pointer-events', 'none')
      .attr('stroke-width', this.barWidth)
      .attr('class', d => 'bar ' + this.colorScale.get()(d.key) + ' ' + getThresholdsClass(d))
      .transition()
      .duration(0)
      .attr('x1', d => {
        return d.value > 0 ? -(this.xScale(0) - this.xScale(d.previous)) : -1;
      })
      .attr('x2', d => {
        return isNaN(d.value) ? 0 : -(this.xScale(0) - this.xScale(d.value) + this.xScale(0) - this.xScale(d.previous))
      }
      );

    errs
      .enter()
      .append('path')
      .merge(errs)
      .attr('stroke-width', 2)
      .attr('stroke', 'black')
      .attr('class', 'err')
      .transition()
      .duration(0)
      .attr('opacity', (d,i) => (d.err === null && d.errMax === null && d.errMin === null) ? 0 : 1)
      .attr('d',  (d,i) => {
        const value = Helper.extractValue(d.value),
          mainVal = d.value,
          err = d.err,
          errMax = err === null ? d.errMax : err,
          errMin = err === null ? d.errMin : err,
          x1 = this.xScale(mainVal - errMin) - this.xScale(0),
          x2 = this.xScale(mainVal + errMax) - this.xScale(0),
          y = 0;

        if(err === null && (errMin === null && errMax === null)){
          return '';
        };
        return `M${x1} ${y-3} L${x1} ${y+3} M${x1} ${y} L${x2} ${y} M${x2} ${y-3} L${x2} ${y+3}`;
      })

    barGroups
      .exit()
      .remove();

    bars
      .exit()
      .transition()
      .duration(0)
      .attr('x1', 0)
      .attr('x2', 0)
      .remove();

    errs
      .exit()
      .transition()
      .duration(0)
      .attr('d', '')
      .remove();

    if (this.data.series.length > 0) {
      barGroupsEnter
        .append('line')
        .classed('line-hover', true)
        .attr('stroke-width', this.yScale(this.data.common[1]) - this.yScale(this.data.common[0]))
        .attr('stroke', 'blue')
        .attr('opacity', '0')
        .attr('x1', -this.width)
        .attr('x2', this.width)
        .on('mouseover', (event, d) => {
          const all = barGroupsEnter.selectAll('.bar');
          const allLabels = barGroupsEnter.selectAll('.label');
          const allErrs = barGroupsEnter.selectAll('.err');

          all.attr('opacity', '.4');
          allLabels.attr('opacity', '.4');
          allErrs.attr('opacity', '.2');

          d3.select(event.currentTarget.parentNode).selectAll('.bar').attr('opacity', '1');
          d3.select(event.currentTarget.parentNode).selectAll('.label').attr('opacity', '1');
          d3.select(event.currentTarget.parentNode).selectAll('.err').attr('opacity', '1');
          d3.select(event.currentTarget.parentNode).selectAll('.label').classed('hidden', false);
        })
        .on('mouseout', () => {
          const all = barGroupsEnter.selectAll('.bar');
          const allLabels = barGroupsEnter.selectAll('.label');
          const allErrs = barGroupsEnter.selectAll('.err');

          all.attr('opacity', '1');
          allLabels.attr('opacity', '1');
          allErrs.attr('opacity', '1');
          allLabels.classed('hidden', !hasLabelSpace);
        })
        .on('click', common => this.onSelect(common));
    }
  }
}
