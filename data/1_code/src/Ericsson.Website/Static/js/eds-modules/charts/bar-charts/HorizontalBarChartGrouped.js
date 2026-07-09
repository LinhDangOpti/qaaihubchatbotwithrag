/**
 * @file Module to create Horizontal Bar Chart Grouped component.
 * @requires d3
 * @requires Stage
 * @requires Axis
 * @requires Tooltip
 * @requires Legend
 * @requires ColorScale
 */

import * as d3 from 'd3';
import { Stage } from '../common/Stage';
import { Axis } from '../common/Axis';
import { GeneralTooltip } from '../common/GeneralTooltip';
import { Format } from '../common/Format';
import { Legend } from '../common/LegendHorizontalBarChartGrouped';
import { ColorScale } from '../common/ColorScale';
import { EmptyState } from '../../empty-state/EmptyState';
import { Helper } from '../common/Helper';

import { hasValues, toggleChartVisibility } from '../common/utils';

/**
 * Class representing a horizontal bar grouped chart.
 */
export class HorizontalBarChartGrouped {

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
   * @param {boolean} [props.tooltip.isHidden] - Hide the tooltip.
   * @param {Object} [props.tooltip.format] - Format necessary for representing data.
   * @param {string} [props.tooltip.format.time] - Time specific format (see D3 formats).
   * @param {string} [props.tooltip.format.value] - Number specific format (see D3 formats).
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
      isHorizontalBarChartGrouped: true,
      ...props.tooltip
    };

    this.colorScale = props.colorScale || this._newColorScale();

    this.axisPadding = 8;
    this.fontSize = 14;
    this.barWidth = 12;
    this.animationSpeed = 400;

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

    this.draw();
    // this._tooltip();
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

  draw(data, dataS, colorScale) {
    this.data = data || this.data;
    this.dataS = dataS || this.data;

    if (!this.legend.pills.length) {
      d3.select(this.element).selectAll('.chart-legend').remove();

      this.colorScale = colorScale || this._newColorScale();
      this._initLegend();
    }

    this.dataS = this.legend.filter(this.data);
    this.width = this.stage.getCanvasWidth();

    toggleChartVisibility(this.element, hasValues(this.data));

    if (!hasValues(this.data)) {
      return;
    }

    this.yScale = d3.scaleBand()
      .domain(this.data.common)
      .rangeRound([this.axisPadding, this.height + this.fontSize])
      .paddingInner(32 * (this.data.common.length + 1) / this.height)
      .paddingOuter(16 * (this.data.common.length + 1) / this.height)
      .align(0.6);
    const y1 = d3.scaleBand()
      .domain(this.data.series.map(d => d.name))
      .rangeRound([0, this.yScale.bandwidth()])
      .padding(0);

    // const xMin = d3.min(this.data.series, d => d3.min(d.values)) >= 0 ? 0 : d3.min(this.data.series, d => d3.min(d.values));
    // const xMax = d3.max(this.data.series, d => d3.max(d.values));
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
      .rangeRound([0, this.width]);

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
        if(d < 1 && d > -1){ return d }
        else{ return d3.format('~s')(d) }
      },
      unit: this.x.unit
    });

    axis.init();

    const hasLabelSpace =
      this.height / this.data.common.length >
      this.axisPadding * 2 + this.fontSize + this.barWidth * this.data.series.length;

    const zeroXScale = isNaN(this.xScale(0)) ? 0 : this.xScale(0);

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
      .call(Helper.breakTextIntoLines, this.stage.width - zeroXScale)
      .classed('empty-common', d => d.startsWith('z-empty-common-'));

    barGroups
      .selectAll('.line-hover')
      .attr('x1', -this.width)
      .attr('x2', this.width);

    barGroupsEnter
      .merge(barGroups)
      .transition()
      .duration(0)
      .attr('transform', d => `translate(${isNaN(this.xScale(0)) ? 1 : this.xScale(0) + 1}, ${this.yScale(d)})`);

    const bars = barGroupsEnter
      .merge(barGroups)
      .selectAll('.bar')
      .data((d, i) => this.data.series.map(serie => ({ key: serie.name, value: serie.values[i] })));

    const errs = barGroupsEnter
      .merge(barGroups)
      .selectAll('.err')
      .data((d, i) => this.data.series.map(serie => ({ key: serie.name, value: serie.values[i] })));

    bars
      .enter()
      .append('line')
      .merge(bars)
      .style('pointer-events', 'none')
      .attr('stroke-width', this.barWidth)
      .attr('class', d => 'bar ' + this.colorScale.get()(d.key))
      .transition()
      .duration(this.animationSpeed/4)
      .attr('y1', d => y1(d.key))
      .attr('y2', d => y1(d.key))
      .transition()
      .duration(this.animationSpeed)
      .attr('x1', d => (Helper.extractValue(d.value)['mainValue'] > 0) ? 0 : -1)
      .attr('x2', d => isNaN(Helper.extractValue(d.value)['mainValue']) ? 0 : this.xScale(Helper.extractValue(d.value)['mainValue']) - this.xScale(0));

    errs
      .enter()
      .append('path')
      .merge(errs)
      .attr('stroke-width', 2)
      .attr('stroke', 'black')
      .attr('class', 'err')
      .transition()
      .duration(this.animationSpeed)
      .attr('d',  (d,i) => {
        const value = Helper.extractValue(d.value),
          mainVal = value.mainValue,
          err = value.errorValue,
          errMax = err === null ? value.errorMax : err,
          errMin = err === null ? value.errorMin : err,
          x1 = this.xScale(mainVal - errMin) - this.xScale(0),
          x2 = this.xScale(mainVal + errMax) - this.xScale(0),
          y = y1(d.key);

        if(err === null && (value.errorMax === null && value.errorMin === null)){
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
      .duration(this.animationSpeed)
      .attr('x2', 0)
      .remove();

    errs
      .exit()
      .transition()
      .duration(this.animationSpeed)
      .attr('path', '')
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
        .attr('transform', `translate(0,${seriesDistance / 2 - 40})`)
        // .attr('y2', (d,i) => {
        //   console.log()
        //   return 100
        // })
        // .attr('transform', 'translate(0, 24)')
        .on('mouseover', (event, d) => {
          const i = this.data.common.indexOf(d);
          
          if (!this.tooltip.isHidden) {
            if (this.dataS?.common?.[i]?.startsWith('z-empty-common-')) {
              d3.select(this.element)
                .selectAll('.chart-tooltip')
                .classed('hide-empty-common', true);
            } else {
              d3.select(this.element)
                .selectAll('.chart-tooltip')
                .classed('hide-empty-common', false);
            }

            let theadValues = [
              { value: this.dataS.common[i] },
              { value: this.x.unit }
            ]
            
            let tbodyValues = this.dataS.series.map(ser => ({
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

            const parsedValues = this.dataS.series.map(ser => {
              const val = ser?.values?.[i];
              return Helper.extractValue(val);
            });

            const errorValues = parsedValues.map(v => v.errorValue);
            const errorMaxValues = parsedValues.map(v => v.errorMax);
            const errorMinValues = parsedValues.map(v => v.errorMin);

            if(errorValues.some(val => val !== null) || errorMaxValues.some(val => val !== null)){
              theadValues.push({ value: '+/-' });
              tbodyValues.forEach((row, index) => {
                const val = Helper.extractValue(this.dataS.series[index].values[i]);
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
        .on('mouseout', (event) => {
          // d3.selectAll('.bar-group').attr('opacity', '1');
        })
        .on('click', (event, common) => this.onSelect(common));
    }
  }

  /**
   * Custom function: Highlight one common element in all series.
   */

  _highlight(key) {
    const element = this.canvas
      .selectAll('.bar, .err')
      .attr('opacity', '.2');
    if (key) {
      element.attr('opacity', d => (key.indexOf(d.key) > -1) ? '1' : '0.2');
    } else {
      element.attr('opacity', '1');
    }
  }
}
