/**
 * @file Module to create Horizontal Bar Chart Stacked component.
 * @requires d3
 * @requires Stage
 * @requires Axis
 * @requires Legend
 * @requires ColorScale
 */

import * as d3 from 'd3';
import { Stage } from '../common/Stage';
import { Axis } from '../common/Axis';
import { GeneralTooltip } from '../common/GeneralTooltip';
import { Format } from '../common/Format';
import { Legend } from '../common/Legend';
import { ColorScale } from '../common/ColorScale';
import { EmptyState } from '../../empty-state/EmptyState';
import { Helper } from '../common/Helper';

import { hasValues, toggleChartVisibility } from '../common/utils';

/**
 * Class representing a horizontal bar chart stacked.
 */
export class HorizontalBarChartStacked {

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
   * @param {string} [props.x] - The X axis properties.
   * @param {string} [props.x.unit] - The unit of the X axis.
   * @param {string} [props.x.tickFormat] - The tick format for the X axis.
   * @param {Object} [props.tooltip] - Tooltip properties.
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
    this.tooltip = {
      format: {
        title: null,
        value: ','
      },
      ...props.tooltip
    };

    this.colorScale = props.colorScale || this._newColorScale();

    this.axisPadding = 8;
    this.fontSize = 14;
    this.barWidth = 12;
    this.animationSpeed = 400;
    this.valueSeparator = 2;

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
    this._initTooltip();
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
      highlight: this._highlight.bind(this),
      margin: this.margin,
      colorScale: this.colorScale
    });
    this.legend.init();
  }

  _initTooltip() {
    if (!this.tooltip.isHidden) {
      this.tooltipBox = new GeneralTooltip({
        element: this.element,
        hoverClass: 'line-hover'
      });

      this.tooltipBox.init();
    }
  }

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
   * @param {Object} data - The data necessary to draw the chart.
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
      .paddingOuter(0.6)
      .align(0.6);

    // const xMin = d3.min(this.data.series, d => d3.min(d.values)) >= 0 ? 0 :
    //   d3.min(this.data.series, d => d3.min(d.values));
    const xMin = d3.min(this.data.series, d => {
      const mainValues = d.values.map(item => Helper.extractValue(item)['mainValue']);
      return d3.min(mainValues) >= 0 ? 0 : d3.min(this.data.series, d => d3.min(mainValues));
    });
    
    let xMax = 0;

    for (let i = 0; i < this.data.common.length; i += 1) {
      let sum = 0;

      for (let y = 0; y < this.data.series.length; y += 1) {
        sum += Helper.extractValue(this.data.series[y].values[i])['mainValue'];
      }
      if (sum > xMax) {
        xMax = sum;
      }
    }

    this.xScale = d3.scaleLinear()
      .domain([xMin, xMax])
      .nice()
      .range([0, this.width]);

    const xDiff = (val) => this.xScale(0) - this.xScale(val);

    const axis = new Axis({
      position: 'bottom',
      canvas: this.canvas,
      x: this.xScale,
      width: this.width,
      height: this.height,
      margin: this.margin,
      fontSize: this.fontSize,
      axisPadding: this.axisPadding,
      tickFormat: (d,i) => {
        if(d < 1){ return d }
        else{ return d3.format('~s')(d) }
      },
      unit: this.x.unit
    });

    axis.init();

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
      .classed('hidden', !hasLabelSpace)
      .attr('x', '2')
      .attr('y', -this.barWidth - 2)
      .style('pointer-events', 'none')
      .text(d => d)
      .call(Helper.breakTextIntoLines, this.stage.width)
      .classed('empty-common', d => d.startsWith('z-empty-common-'));

    barGroups
      .selectAll('.line-hover')
      .attr('x1', -this.width)
      .attr('x2', this.width);

    barGroupsEnter
      .merge(barGroups)
      .transition()
      .duration(this.animationSpeed)
      .attr('transform', d => `translate(${isNaN(this.xScale(0)) ? 1 : this.xScale(0) + 1}, ${this.yScale(d)})`);

    const bars = barGroupsEnter
      .merge(barGroups)
      .selectAll('.bar')
      .data((d, i) => {
        const prevValues = [];
        return this.data.series.map((s, k) => {
          const getPrevious = () => {
            if (k === 0) {
              return 0;
            } else {
              prevValues.push(Helper.extractValue(this.data.series[k - 1].values[i])['mainValue']);
              return prevValues.reduce((a, b) => a + b);
            }
          };
          return {
            key: s.name,
            value: Helper.extractValue(s.values[i])["mainValue"],
            previous: getPrevious(),
            err: Helper.extractValue(s.values[i])["errorValue"],
            errMax: Helper.extractValue(s.values[i])["errorMax"],
            errMin: Helper.extractValue(s.values[i])["errorMin"]
          };
        });
      });

    bars
      .enter()
      .append('line')
      .merge(bars)
      .style('pointer-events', 'none')
      .attr('stroke-width', this.barWidth)
      .attr('class', d => 'bar ' + this.colorScale.get()(d.key))
      .transition()
      .duration(this.animationSpeed)
      .attr('x1', d => -(this.xScale(0) - this.xScale(d.previous)))
      .attr('x2', d =>
        isNaN(d.value) ? 0 : -(
          Math.min(xDiff(d.value), -this.valueSeparator) +
          xDiff(d.previous) +
          this.valueSeparator
        )
      );

    barGroups
      .exit()
      .remove();

    bars
      .exit()
      .transition()
      .duration(this.animationSpeed)
      .attr('x1', 0)
      .attr('x2', 0)
      .remove();

    if (this.data.series.length > 0) {
      let seriesDistance;
      if (this.data.common.length > 1) {
        seriesDistance = this.yScale(this.data.common[1]) - this.yScale(this.data.common[0]);
      } else {
        seriesDistance = this.height;
      }
      barGroupsEnter
        .append('line')
        .classed('line-hover', true)
        .attr('stroke-width', seriesDistance)
        .attr('stroke', 'blue')
        .attr('opacity', '0')
        .attr('x1', -this.width)
        .attr('x2', this.width)
        .on('mouseover', (event, d) => {
          const i = this.data.common.indexOf(d);
          if (!this.tooltip.isHidden) {
            if(this.data.common[i].startsWith('z-empty-common-')){
              d3.select(this.element).selectAll('.chart-tooltip').classed('hide-empty-common', true);
            }else{
              d3.select(this.element).selectAll('.chart-tooltip').classed('hide-empty-common', false);
            }

            let theadValues = [
              { value: this.data.common[i] },
              { value: this.x.unit }
            ]
            
            let tbodyValues = this.data.series.map(ser => ({
              values: [
                {
                  value: ser.name
                },
                {
                  bold: true,
                  value: Format.formatNumber(this.tooltip.format.value)(Helper.extractValue(ser.values[i])['mainValue'])
                }
              ]
            }));

            const parsedValues = this.data.series.map(ser => {
              const val = ser?.values?.[i];
              return Helper.extractValue(val);
            });

            const errorValues = parsedValues.map(v => v.errorValue);
            const errorMaxValues = parsedValues.map(v => v.errorMax);
            const errorMinValues = parsedValues.map(v => v.errorMin);

            if(errorValues.some(val => val !== null) || errorMaxValues.some(val => val !== null)){
              theadValues.push({ value: '+/-' });
              
              tbodyValues.forEach((row, index) => {
                const val = Helper.extractValue(this.data.series[index].values[i]);
                let err = '-';
                if(val['errorValue'] !== null){
                  err = Format.formatNumber(this.tooltip.format.value)(val['errorValue'])
                }else if(val['errorMax'] !== null){
                  err = Format.formatNumber(this.tooltip.format.value)(val['errorMax']) + "/" + Format.formatNumber(this.tooltip.format.value)(val['errorMin'])
                }
                row.values.push(
                  { 
                    bold: false, 
                    value: err
                  }
                );
              });
            }
            this.tooltipBox.update(
              [
                {
                  line: true,
                  values: theadValues
                },
                ...tbodyValues
              ]
            );
          }

          // d3.select(selection[i].parentNode.parentNode).selectAll('.bar-group').attr('opacity', '.4');
          // d3.select(selection[i].parentNode).attr('opacity', '1');
        })
        .on('mouseout', () => {
          const all = barGroupsEnter.selectAll('.bar');
          const allLabels = barGroupsEnter.selectAll('.label');

          // all.attr('opacity', '1');
          // allLabels.attr('opacity', '1');
        })
        .on('click', common => this.onSelect(common));
    }
  }

  /**
   * Highlight one common element in all series.
   * @private
   * @param {String} key - The key matching the common element.
   */

  _highlight(key) {
    const bars = this.canvas
      .selectAll('.bar');

    if (key) {
      bars.attr('opacity', d => d.key === key ? '1' : '.2');
    } else {
      bars.attr('opacity', '1');
    }
  }
}
