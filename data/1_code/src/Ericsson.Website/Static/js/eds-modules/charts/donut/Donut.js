/**
 * @file Component to create Donut chart.
 */

import * as d3 from 'd3';

import { Stage } from '../common/Stage';
import { Legend } from '../common/LegendDonut';
import { ColorScale } from '../common/ColorScale';
import { Format } from '../common/Format';

export class Donut {

  /**
   * Setup chart properties
   * @param {Object} props - The properties to initialize the stage
   * @param {Object} props.data - The data necessary to draw the chart
   * @param {HTMLElement} props.element - The DOM element to append the chart
   * @param {Object} [props.margin] - The top, right, bottom and left margins
   * @param {number} [props.margin.top] - The top margin
   * @param {number} [props.margin.right] - The right margin
   * @param {number} [props.margin.bottom] - The bottom margin
   * @param {number} [props.margin.left] - The left margin
   * @param {boolean} [props.showAbsoluteValue] - Show absolute values instead of percentages
   * @param {boolean} [props.showValue] - Show absolute value when no interaction
   * @param {boolean} [props.isStatic] - Show initial value and no interactions
   * @param {string} [props.unit] - The label unit
   * @param {function} [props.onSelect] - A method to react to segment selections.
   */
  constructor(props) {
    // private properties
    this.firstDrawFlag = true;
    this.colorScheme = props.colorS;
    this.size = props.size > 400 ? 200 : props.size / 2;
    this.width = this.size;
    this.height = this.size + 56;

    this.data = props.data;
    this.element = props.element;
    this.margin = {
      top: this.size + 12,
      bottom: 0,
      right: 0,
      left: this.size,
      ...props.margin
    };
    this.showAbsoluteValue = props.showAbsoluteValue || false;
    this.showValue = props.showValue || false;
    this.isStatic = props.isStatic || false;
    this.unit = props.unit;

    this.colorScale = props.colorScale || this._newColorScale();

    this.isHighlighted = false;
    this.highlightedValue = undefined;
    // this.format = props.format;
    this.format = '';
    this.onSelect = props.onSelect || (() => {});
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
   */
  init() {
    this.stage = new Stage({
      element: this.element,
      margin: this.margin,
      height: this.height,
      width: this.width
    });
    this.stage.init();
    this._onResizeDonut(this.draw.bind(this));

    this.canvas = this.stage.getCanvas();

    this._initLegend();

    this.draw();
  }


  /**
   * Initialize legend.
   * @private
   */
  _initLegend() {
    this.legend = new Legend({
      element: this.element,
      data: this.data,
      draw: this.draw.bind(this),
      highlight: this._highlight.bind(this),
      margin: this.margin,
      colorScale: this.colorScale,
      showValue: this.showValue
    });
    this.legend.init();

    this.draw();
  }

  /**
   * Draw the chart based on data
   * @param {Object} newData - The data necessary to draw the chart
   * @param {Object[]} newData.series
   * @param {string} newData.series.name
   * @param {number[]} newData.series.values
   */
  draw(newData, dataS) {
    this.width = this.element.clientWidth < 400 ? this.element.clientWidth : 400;
    this.height = this.width + 56;
    this.margin = {
      top: this.width / 2 + 12,
      left: this.width / 2
    };
    
    this.canvas.classed('donut', true);
    
    const halfSize = this.width / 2;
    this.radius = halfSize - 10;

    this.getOuterRadius = arc => this.radius - this._determineArcSize(arc);
    this.getInnerRadius = arc => this.radius + this._determineArcSize(arc);

    this.arcs = d3.arc()
      .outerRadius(this.getOuterRadius)
      .innerRadius(this.getInnerRadius);

    this.thinArcs = d3.arc()
      .outerRadius(this.radius + 10)
      .innerRadius(this.radius - 10);

    this.thickArcs = d3.arc()
      .outerRadius(this.radius + 4)
      .innerRadius(this.radius - 4);

    this.hoverArcs = d3.arc()
      .outerRadius(() => this.radius + 10)
      .innerRadius(() => 0);

    this.pie = d3
      .pie()
      .sort(null)
      .value(d => d.values[0]);

    if(newData !== undefined) {
      this.data = newData;
      this.dataS = this.legend.filter(this.data);
    }
    
    let dataKey = [];
    let dataVal = 0;
    if(dataS !== undefined) {
      this.dataS.series.forEach(serie => {
        dataKey.push(serie.name);
        dataVal += Number(serie.values);
      });
    }

    let originalDataKey = [];
    let originalDataVal = 0;
    if(this.legend.filter(this.data) !== undefined) {
      this.data.series.forEach(serie => {
        originalDataKey.push(serie.name);
        originalDataVal += Number(serie.values);
      });
    }

    let filteredDataKey = [];
    let filteredDataVal = 0;
    if(this.legend.filter(this.data) !== undefined) {
      this.legend.filter(this.data).series.forEach(serie => {
        filteredDataKey.push(serie.name);
        filteredDataVal += Number(serie.values);
      });
    }

    if (this.firstDrawFlag) {
      this.labelGroup = this.canvas.append('g').attr('class', 'labels');
      this.activeGroup = this.canvas.append('g').attr('class', 'active-arc');
      this.hoverGroup = this.canvas.append('g').attr('class', 'hover-arc');

      this.activeGroup
        .datum(this.data.series)
        .selectAll('path')
        .data(this.pie)
        .enter()
        .append('path')
        .attr('class', d => this.colorScale.get()(d.data.name) + " path-data-" + JSON.stringify(d.index))
        .attr('name', d => d.data.name)
        .attr('d', this.arcs)
        .each(function(d) {
          this._current = d;
        });

      this.hoverGroup
        .datum(this.data.series)
        .selectAll('path')
        .data(this.pie)
        .enter()
        .append('path')
        .attr('class', 'transparent')
        .attr('name', d => d.data.name)
        .attr('d', this.hoverArcs)
        .each(function(d) {
          this._current = d;
        });

      this._drawLabels({
        unit: this.unit,
        total: this._getTotal()
      }, false);
    }

    if (!this.firstDrawFlag) {
      this.activeGroup
        .selectAll('path')
        .interrupt();
      this.activeGroup
        .datum(this.data.series)
        .selectAll('path')
        .data(this.pie)
        .attr('class', d => this.colorScale.get()(d.data.name))
        .attr('name', d => d.data.name)
        .each(function(d) {
          this._current = d;
        })
        .transition()
        .duration(0)
        .attrTween('d', d => {
          const tmpArcs = this.arcs;
          const interpolate = d3.interpolate(d.startAngle, d.endAngle);
          return t => {
            d.endAngle = interpolate(t);
            return tmpArcs(d);
          };
        });

      this.activeGroup
        .datum(this.data.series)
        .selectAll('path')
        .data(this.pie)
        .enter()
        .append('path')
        .attr('class', d => this.colorScale.get()(d.data.name))
        .attr('name', d => d.data.name)
        .each(function(d) {
          this._current = d;
        })
        .transition()
        .duration(0)
        .attrTween('d', d => {
          const tmpArcs = this.arcs;
          const interpolate = d3.interpolate(d.startAngle, d.endAngle);
          return t => {
            d.endAngle = interpolate(t);
            return tmpArcs(d);
          };
        });

      this.activeGroup
        .datum(this.data.series)
        .selectAll('path')
        .data(this.pie)
        .exit()
        .remove();

      this.hoverGroup
        .datum(this.data.series)
        .selectAll('path')
        .data(this.pie)
        .exit()
        .remove();
        

      if (this.isHighlighted) {
        this.highlightedValue = this.data.series.find(serie =>
          serie.name === this.highlightedValue.name
        );
        if (this.highlightedValue) {
          this.highlightedValue = JSON.parse(JSON.stringify(this.highlightedValue));
          const percentage = this._getPercentage(this.highlightedValue.values[0]);
          this._drawLabels({
            value: this.showAbsoluteValue ? this.highlightedValue.values[0] : percentage,
            unit: this.showAbsoluteValue ? this.unit : '%',
            label: this.highlightedValue.name
          }, true);
        }
      } else {
        this._drawLabels({
          unit: this.unit,
          total: this._getTotal()
        }, false);
      }
    }

    if (this.isStatic) {
      this._highlight(this.data.series[0].name, this.data.series[0].values, false);
    } else {
      this.hoverGroup.selectAll('*').remove();
      this.hoverGroup
        .datum(this.data.series)
        .selectAll('path')
        .data(this.pie)
        .enter()
        .append('path')
        .attr('class', 'transparent')
        .attr('name', d => d.data.name)
        // .on('mouseenter', (d) => {
        //   this._highlight(d.data.name, d.data.values, false, true)
        // })
        // .on('mouseleave', () => {
        //   if(this.dataS !== undefined) {
        //     this._highlight(dataKey, dataVal, false, false)
        //   }else{
        //     this._highlight(undefined)
        //   }
        // })
        .on('click', d =>
          this.onSelect({
            name: d.data.name,
            values: d.data.values
          })
        )
        .attr('d', this.hoverArcs)
        .each(function(d) {
          this._current = d;
        });
    }

    this._highlight(filteredDataKey, filteredDataVal, false, false);

    if (filteredDataKey.length === originalDataKey.length && dataS == undefined && !this.showValue){
      this._drawLabels({
        unit: '',
        total: ''
      }, false);
    }

    this.firstDrawFlag = false;

  }

  /**
   * Draws the chart labels in the canvas
   * @param {*} props - General Donut class properties
   * @param {boolean} isShown - If true shows the text value
   */
  _drawLabels(props, isShown) {
    const labelGroup = this.canvas.select('.labels');
    const isEmpty = this.canvas.select('.labels').node().innerHTML === '';
    if(isEmpty) {
      // value
      labelGroup
        .append('text')
        .classed('value', true)
        .attr('transform', `translate(${0}, ${0})`)
        .text(isShown ? props.value : '');

      // unit
      labelGroup
        .append('text')
        .classed('unit', true)
        .attr('transform', `translate(${0}, ${28})`)
        .text(isShown ? props.unit : '');

      // label
      labelGroup
        .append('text')
        .classed('label', true)
        .attr('transform', `translate(${0}, ${this.width / 2 + 28})`)
        .text(isShown ? props.label : '');
    } else {
      // value
      labelGroup.select('.value')
        .text(isShown ? props.value : '');

      // unit
      labelGroup.select('.unit')
        .text(isShown ? props.unit : '');

      // label
      labelGroup.select('.label')
        .text(isShown ? props.label : '');
    }

    if (this.showValue) {
      // value
      labelGroup.select('.value')
        .text(isShown ? props.value : props.total);

      // unit
      labelGroup.select('.unit')
        .text(isShown ? props.unit : '');

      // label
      labelGroup.select('.label')
        .text(isShown ? props.label : '');
    }
  }

  /**
   * Returns the percentage a value represents within it's whole
   * @param {number} value - Number to get it's percentage equivalent
   * @return {string}
   */
  _getPercentage(value) {
    let total = 0;
    this.data.series.forEach(item => {
      total += item.values[0];
    });
    return ((value/total)*100).toFixed(1);
  }

  /**
   * Returns the sum (total) value of all data series
   * @return {number}
   */
  _getTotal() {
    let total = 0;
    this.data.series.forEach(item => {
      total += item.values[0];
    });
    return Format.formatNumber(this.format)(total);
  }

  /**
   * Returns the correct arc size
   * @param {Object} arc - Arc object containing data
   * @return {number}
   */
  _determineArcSize(arc) {
    // active arcs and placeholders (spaces) should be expanded:
    if (arc.data.placeholder || arc.data.active) {
      return 10;
    }
    // if some arc is active, the others should be collapsed:
    return this.data.series.some(v => v.active) ? 3 : 10;
  }

  /**
   * Highlight one common element in all series
   * @param {string} key - The key matching the common element
   */
  _highlight(key, val, isClick, isHover) {
    // alert(key)
    if (this.isStatic) {
      key = this.data.series[0].name;
    }
    if (key) {
      // this.isHighlighted = true;
      this.activeGroup
        .selectAll('path')
        .interrupt();
      this.activeGroup
        .datum(this.data.series)
        .selectAll('path')
        .data(this.pie, d => d.data.name)
        .attr('class', d => this.colorScale.get()(d.data.name))
        .transition()
        .duration(100)
        .attr('opacity', d => (key.indexOf(d.data.name) > -1) ? '1' : '0.2')
        .attr('d', d => {
          if(key.indexOf(d.data.name) > -1){
            this.highlightedValue = JSON.parse(JSON.stringify(d.data));
            const percentage = this._getPercentage(val);
            this._drawLabels({
              value: (this.showAbsoluteValue || key.length === this.data.series.length) ? Format.formatNumber(this.format)(val) : percentage,
              unit: (this.showAbsoluteValue || key.length === this.data.series.length) ? this.unit : '%',
              label: function(){
                if(key.length === 1 || isHover){
                  return key;
                }else if(percentage == 100){
                  return '';
                }else{
                  return key.length + ' selected';
                }
              }
            }, true);
            return this.thinArcs(d);
          } else {
            return this.thickArcs(d);
          }
        });
    } else if (isClick === true) {
      this.isHighlighted = false;
      this.highlightedValue = undefined;
    } else if (isClick !== true) {
      this.isHighlighted = false;
      this.highlightedValue = undefined;
      this.activeGroup
        .selectAll('path')
        .interrupt();
      this.activeGroup
        .datum(this.data.series)
        .selectAll('path')
        .data(this.pie, d => d.data.name)
        .attr('class', d => this.colorScale.get()(d.data.name))
        .transition()
        .duration(100)
        .attr('opacity', 1)
        .attr('d', d => this.thinArcs(d));
      this._drawLabels({
        unit: this.unit,
        total: this._getTotal()
      }, false);
    }
  }

  /**
   * Resize for Donut Graph
   */
  _onResizeDonut(callback) {
    this.chart = this.element.querySelector('.chart');
    const delay = () => {
      setTimeout(() => {
        const width = this.element.clientWidth < 400 ? this.element.clientWidth : 400;
        d3.select(this.chart)
          .attr('width', width)
          .attr('height', width + 56);
        d3.select(this.chart).select('.canvas.donut')
          .attr('transform', `translate(${width / 2}, ${width / 2 + 12})`);
        d3.select(this.chart).select('.labels .label')
          .attr('transform', `translate(0, ${width / 2 + 28})`);
        callback();
      }, 100);
    };
    window.addEventListener('resize', delay);
    document.addEventListener('toggleNavigation', delay);
    // this.listeners.push(delay);
  }

  /**
   * Destroy method
   */
  destroy() {
    this.stage.destroy();
  }

}
