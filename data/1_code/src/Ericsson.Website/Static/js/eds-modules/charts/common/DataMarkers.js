import * as d3 from 'd3';
import { ColorScale } from './ColorScale';
import { Format } from './Format';
import { Legend } from './Legend';
import { IdentifierScale } from './IdentifierScale';
import { GeneralTooltip } from './GeneralTooltip';

export class DataMarkers {

  /**
   * Common data marker component for charts
   * @param {object} props - The properties of the data marker set
   * @param {object} props.chart - The chart to which the marker set will be added
   * @param {object} props.markers - A JSON object containing the data of the marker set
   * @param {object} [props.format] - The formatting options
   * @param {string} [props.format.input = '%Y-%m-%d'] - The format for values of type date
   * @param {number} [props.animationSpeed = 500] - The duration of transition animations in miliseconds
   * @param {number} [props.animationDelay = 250] - Then delay between series of transition animations in miliseconds
   * @param {boolean} [props.showLabels = false] - When set to true, labels are applied directly to the markers
   * @param {('dashed'|'dotted'|null)} [props.strokeStyle] - Apply a stroke style class to markers.
   * @param {number} [props.unit = 12] - The unit that determines the size and position of the marker heads
   */
  constructor(props) {
    this.chart = props.chart;
    this.markerData = JSON.parse(JSON.stringify(props.markerData));
    this.format = {
      input: '%Y-%m-%d',
      ...props.format
    };
    this.animationSpeed = this._ifExists(props.animationSpeed, 500);
    this.animationDelay = this._ifExists(props.animationDelay, 250);
    this.showLabels = this._ifExists(props.showLabels, false);
    this.showLegend = this._ifExists(props.showLegend, !this.showLabels);
    this.strokeStyle = this._ifExists(props.strokeStyle, 'default');
    this.unit = this._ifExists(props.unit, 12);
    this.autoStack = this._ifExists(props.autoStack, true);
    this.autoMargin = this._ifExists(props.autoMargin, this.autoStack);
    this.tooltipLabels = {
      start: 'Start',
      end: 'End',
      interval: 'Interval',
      ...props.tooltipLabels,
      units: this._getUnits(props, {
        days: 'd',
        hours: 'h',
        minutes: 'm',
        seconds: 's'
      })
    };
    this.hoverHeight = this.showLabels ? 3 * this.unit : 2 * this.unit;
    this.data = this._copy(this.chart.stackedData || this.chart.data);
    this.flipAxis = props.flipAxis || false;

    this.getColor = null;
    this.firstTime = true;
    this.offset = {
      x: 0,
      y: 0
    };

    this.hoverClass = 'marker-hover';
  }

  /**
   * Return a if it is defined, or b if not
   * @param {(number|string|boolean)} a - The value to be tested
   * @param {(number|string|boolean)} b - The fallback value
   * @return {(number|string|boolean)} - Value a if it is defined, or b if it is not
   * @private
   */
  _ifExists(a, b) {
    const result = typeof a !== 'undefined' ? a :b;
    return result;
  }

  _getUnits(props, deefault) {
    const inherited = props.tooltipLabels ? props.tooltipLabels.units : {};
    return Object.assign(deefault, inherited);
  }

  /**
   * Deep copy marker data
   * @param {object} data - An object containing the marker data
   * @return {object} - An object containing the marker data
   * @private
   */
  _copy(data) {
    return JSON.parse(JSON.stringify(data));
  }

  /**
   * Initialise the markers and call the first update
   * @public
   */
  init() {
    this.colorScale = this._getColorScale();
    this.colorScale.init();
    this.chart.colorScale = this.colorScale;
    this._resetChart();
    this.getIdentifier = this._getIdentifier();
    this._initLegend();
    this._initTooltip();
    this.getColor = this.colorScale.get();
    this.stage = this.chart.stage;
    this.canvas = this.stage.getCanvas();
    this.chart.legend.highlight = this._overrideHighlight();
    this.chart.legend.draw = this._overrideDraw();
    this.resize = this.stage.onResize(this.update.bind(this));
    this.update();
  }

  /**
   * Generate a new ColorScale containing enough colors for all series and markers
   * @return {ColorScale} - A new ColorScale instance
   * @private
   */
  _getColorScale() {
    const totalLength = this.data.series.length + this.markerData.length;
    const { groupBy, offset, reverse } = this.chart.colorScale;

    const options = {
      length: totalLength,
      data: this.data,
      groupBy: groupBy,
      offset: offset,
      reverse: reverse
    };

    return new ColorScale(options);
  }

  /**
   * Destroy the chart and initialise it again
   * @private
   */
  _resetChart() {
    this.chart.element.innerHTML = '';

    if(this.chart.stage) {
      this.chart.destroy();
    }
    this.chart.init();
  }

  /**
   * Generate a new IdentifierScale and retrieve its 'get' method
   * @return {function} - A method that retrieves an identifier function from the IdentifierScale
   * @private
   */
  _getIdentifier() {
    this.identifierScale = new IdentifierScale({
      length: this.markerData.length
    });
    this.identifierScale.init();
    return this.identifierScale.get();
  }

  /**
   * Generate a new Legend and initialize it if showLegend is true
   * @private
   */
  _initLegend() {
    if (this.showLegend) {
      this.legend = this._getLegend();
      this.legend.init();
    }
  }

  /**
   * Store the original tooltip instance from the chart or create a new one
   */
  _initTooltip() {
    if (typeof this.chart.tooltipBox !== 'undefined'){
      this.tooltipBox = this.chart.tooltipBox;
    } else {
      this.tooltipBox = new GeneralTooltip({
        element: this.chart.element,
        hoverClass: this.hoverClass
      });
      this.tooltipBox.init();
    }
  }

  /**
   * Generate a Legend for the markers
   * @return {Legend} - A Legend instance for the markers
   * @private
   */
  _getLegend() {
    const markerData = {
      series: this.markerData
    };
    return new Legend({
      element: this.chart.element,
      data: markerData,
      draw: this._legendUpdate.bind(this),
      highlight: this._highlight.bind(this),
      pillsGroup: 'data-markers-group',
      identifierScale: this.identifierScale,
      colorScale: this.colorScale
    });
  }

  /**
   * Receive the marker data from the legend and forward it to the update method
   * @param {object} data - The marker data as received from the legend
   * @private
   */
  _legendUpdate(data) {
    this.update(data.series);
  }

  /**
   * Highlight an element that matches the key by dimming other elements
   * @param {string} key - The name of the element to highlight (i.e., not dim)
   * @param {boolean} all - Whether only markers or both markers and series not matched by key will be dimmed
   * @private
   */
  _highlight(key, all = false) {
    const type = all ? '.series, .line, .marker-group' : '.marker-group';
    const series = this.canvas.selectAll(type);
    if (key) {
      series
        .classed('dim', d => d.name !== key)
        .classed('hover', d => d.name === key);
    } else {
      series
        .classed('dim', false)
        .classed('hover', false);
    }
  }

  /**
   * Add call to marker highlight function to call to original highlight function
   * @return {Function} - A function that calls both the marker highlight function and the original highlight function
   * @private
   */
  _overrideHighlight() {
    const { highlight } = this.chart.legend;
    return (key) => {
      highlight(key);
      this._highlight(key, true);
    };
  }

  /**
   * Add call to marker update function to call to original draw function
   * @return {Function} - A function that calls both the marker update function and the original draw function
   * @private
   */
  _overrideDraw() {
    const { draw } = this.chart.legend;
    return (data) => {
      draw(data);
      this.update();
    };
  }

  /**
   * Update the marker data and re-draw the markers
   * @param {object} markerData - A JSON object containing the marker data
   * @public
   */
  update(markerData) {
    if (markerData) {
      this.markerData = markerData;
    }
    this.width = this.stage.getCanvasWidth();

    this._parseMarkers();
    const flatMarkers = this._flattenAndSort(this.markerData);

    const layoutMarkers = this._addLayoutData(flatMarkers);
    this.fitMarkers = layoutMarkers.sort(this._sortStack);

    this._clearLabel();
    this._updateStage();

    this._directHover();

    this._draw();
    this.firstTime = false;
  }

  /**
   * Obtain the length of the dependent-variable axis (usually the y-axis) in pixels
   * @return {number} - The length of the dependent-variable axis (usually the y-axis) in pixels
   * @public
   */
  _getLength(axis) {
    const { right, left } = this.chart.margin;
    const maxWidth = this.stage.getWidth() - (left + right);
    return axis === 'y' ? maxWidth : this.chart.height;
  }

  /**
   * Obtain the x-axis scaling function
   * @return {function} - A d3 scaling function for the x axis
   * @private
   */
  _getAxisScale(axis) {
    return axis === 'y' ? this.chart.yScale : this.chart.xScale;
  }

  /**
   * Parse the data contained in all the markers
   * @private
   */
  _parseMarkers() {
    if (this.markerData) {
      this.markerData.forEach((group) => {
        group.markers.forEach((marker, i) => {
          marker = this._parseMarker(marker, group, i);
        });
      });
    }
  }

  /**
   * Parse the data for each marker and add marker group data
   * @param {object} marker - The marker to be parsed
   * @param {object} group - The group of the marker to be parsed
   * @param {number} i - The index of the marker to be parsed
   * @return {object} - A parsed marker object
   * @private
   */
  _parseMarker(marker, group, i) {
    marker.name = group.name;
    marker.id = `${marker.name}-${i}`;
    marker.identifier = this._getIdentifierName(group, marker);
    marker.color = this.getColor(marker.name);
    marker.strokeStyle = marker.strokeStyle || group.strokeStyle;
    marker.axis = this._isFlipped(marker.axis || group.axis || 'x');
    marker.start = this._parseDate(marker.start, marker.axis);
    if (marker.end) {
      marker.end = this._parseDate(marker.end, marker.axis);
    }
    return marker;
  }

  _isFlipped(axis) {
    if(this.flipAxis && this.firstTime) {
      return axis === 'x' ? 'y' : 'x';
    }
    return axis;
  }

  /**
   * Obtain the name of the identifier representing a marker
   * @param {object} marker - An object containing the data for an individual marker
   * @return {string} - The name of the identifier representing a marker
   * @private
   */
  _getIdentifierName(group, marker) {
    const identifier = this.getIdentifier(marker.name);
    return  this._ifIdentifier(marker.identifier)||
            this._ifIdentifier(group.identifier) ||
            identifier.name;
  }

  /**
   * Obtain the identifier if it is part of the scale or null if not
   * @param {string} identifier - The identifier to test
   * @return {(string|null)} - The identifier or null
   * @private
   */
  _ifIdentifier(identifier) {
    if(this.identifierScale.scale.includes(identifier)){
      return identifier;
    }
    return null;
  }

  /**
   * Convert a string representing a date into a date object
   * @param {string} candidate - A string representing a date
   * @return {Date} - A date object
   * @private
   */
  _parseDate(candidate, axis) {
    if (this._isTime(axis)) {
      const format = this.format[axis] || this.format.input;
      const formattedDate = this._formatDate(candidate, axis);
      return d3.timeParse(format)(formattedDate);
    }
    return candidate;
  }

  /**
   * @param {string} candidate - A string representing a date
   * @param {string} axis - A string representing the axis of the marker
   * @return {string} - A formatted date
   */
  _formatDate(candidate, axis) {
    if (this._isTime(axis)) {
      const format = this.format[axis] || this.format.input;
      return Format.formatTime(format)(new Date(candidate));
    }
    return candidate;
  }

  _isTime(axis) {
    return  this.chart[axis] &&
            (this.chart[axis].isTime || this.chart[axis].scaleType === 'time');
  }

  /**
   * Create a flat array with the marker data and sort it
   * @return {Object[]} - An array
   * @private
   */
  _flattenAndSort(selection) {
    const flat = selection
      .map(marker => marker.markers)
      .flat();

    const y = flat
      .filter(d => d.axis === 'y')
      .sort(this._sortStart.bind(this));

    const x = flat
      .filter(d => d.axis !== 'y')
      .sort(this._sortStart.bind(this));

    return x.concat(y);
  }

  /**
   * Sort values by start attribute
   * @param {(number|string|Date)} a - The item to be sorted
   * @param {(number|string|Date)} b - The reference item for sorting
   * @return {number}} - A number representing whether item a should precede or follow item b
   * @private
   */
  _sortStart(a, b) {
    const startA = this._getAxisScale(a.axis)(a.start);
    const endA = this._getAxisScale(a.axis)(a.end);
    const startB = this._getAxisScale(b.axis)(b.start);
    const endB = this._getAxisScale(b.axis)(b.end);
    const minA = Math.min(startA, endA || startA);
    const minB = Math.min(startB, endB || startB);
    return minA - minB;
  }

  /**
   * Add layout data to d3 selecton
   * @param {d3.selection} selection - The d3 selection to which the data will be added
   * @return {d3.selection} - A d3 selection containing layout data
   * @private
   */
  _addLayoutData(selection) {
    this.stack = {
      x: [],
      y: []
    };
    this.stack.x.offset = this._hasScaleLabels() ? 1 : 0;
    this.stack.y.offset = 0;
    return selection
      .map(d => {
        d.minWidth = this._getMinWidth(d);
        const range = this._getMarkerRange(d);
        d.stackLevel = this._getStackLevel(range);
        this._updateOffset(range, d.stackLevel);
        return d;
      });
  }

  /**
   * Determine if there are axis labels interfering with the stack
   * @return {boolean} - A value determining whether there are axis labels interfering with the stack
   * @private
   */
  _hasScaleLabels() {
    return  (!(this.chart.y && this._isEmptyString(this.chart.y.unit)) ||
            typeof this.chart.r !== 'undefined');
  }

  /**
   * Determine if a string is null or empty
   * @return {boolean} - A value determining whether a string is null or empty
   * @private
   */
  _isEmptyString(string) {
    return !string || string.length === 0;
  }

  /**
   * Get the range on the independent-variable axis (usually the x-axis) encompassed by a marker
   * @param {object} data - An object containing the data for an individual marker
   * @return {object} - An object containing the start and end points of the marker in pixels
   * @private
   */
  _getMarkerRange(data) {
    const padding = this.unit / 2;
    const { start, end } = this._getHoverArea(data);

    const Start = start - padding;
    const End = start + end + padding;

    if (this._withinView(this._getAxisScale(data.axis)(data.start), data.axis)
    || this._withinView(this._getAxisScale(data.axis)(data.end), data.axis)) {
      return {
        start: this._adjustToViewport(Start, End, data.axis),
        end: this._adjustToViewport(End, Start, data.axis),
        axis: data.axis
      };
    }
    return null;
  }

  /**
   * Obtain the marker start and end points of a hover area
   * @param {object} d - An object containing the data for an individual marker
   * @return {object} - An object containing the start and end points of the marker hover area in pixels
   * @private
   */
  _getHoverArea(d) {
    const minWidth = Math.max(d.minWidth, (this.unit * 2));
    const { start, end } = this._fitOnAxis(d);
    const width = end - start;

    if(width > minWidth) {
      return {
        start: start,
        end: end - start
      };
    }
    const offset = minWidth - width;
    return {
      start: start - (offset / 2),
      end: width + offset
    };
  }

  /**
   * Fit the start and end points of a marker along the independent-variable axis (usually the x-axis)
   * @param {object} d - An object containing the data for an individual marker
   * @return {object} - An object containing the start and end points of a marker in pixels
   * @private
   */
  _fitOnAxis(d) {
    const start = this._getAxisScale(d.axis)(d.start);
    const end = this._getAxisScale(d.axis)(d.end || d.start);

    const min = Math.min(start, end);
    const max = Math.max(start, end);

    return {
      start: this._adjustToViewport(min, max, d.axis),
      end: this._adjustToViewport(max, min, d.axis)
    };
  }

  /**
   * Adjust a point to the viewport based on a reference point
   * @param {number}} target - The original position of the point to be adjusted
   * @param {number}} reference - A reference point to determine whether a the target can extend beyond the viewport
   * @return {number}} - The final position of the point in pixels
   * @private
   */
  _adjustToViewport(target, reference, axis) {
    const max = axis === 'y' ? this.chart.height : this.chart.width;

    if(reference < 0 && target < 0
      || reference > max && target > max) {
      return target;
    }
    return Math.min(max, Math.max(0, target));
  }

  /**
   * Obtain the minimum width a marker can have based on the width of its label (if showLabels is true)
   * @param {object} d - An object containing the data for an individual marker
   * @return {number}} - The minimum width a marker can have in pixels
   * @private
   */
  _getMinWidth(d) {
    if (this.showLabels) {
      if (!this.label) {
        this.label = this._getLabel();
      }
      this.label.text(d.name);
      return this._getWidth(this.label);
    }
    return 0;
  }

  /**
   * Append and retrieve a reference to a temporary label
   * @return {d3.selection} - A selection containing a label
   * @private
   */
  _getLabel() {
    return this.canvas
      .append('text')
      .attr('text-anchor', 'middle')
      .classed('temp-label', true);
  }

  /**
   * Retrieve the width in pixels of a selection
   * @param {d3.selection} selection - A d3 selection of which to obtain the width
   * @return {number}} - The width of the selection in pixels
   * @private
   */
  _getWidth(selection) {
    return selection
      .node()
      .getBBox()
      .width;
  }

  /**
   * Retrieve the stack level of a marker based on its range
   * @param {object} range - An object containing the start and end points of the range of a marker
   * @return {number}} - The stack level of the marker represented by the range
   * @private
   */
  _getStackLevel(range) {
    if (this.autoStack && range) {
      return this._findStackLevel(range);
    }
    return 0;
  }

  /**
   * Find the stack level of a marker based on its range
   * @param {object} range - An object containing the start and end points of the range of a marker
   * @return {number}} - The stack level of the marker represented by the range
   * @private
   */
  _findStackLevel(range) {
    for(let i = 0; i < (this.stack[range.axis].length || 1); i += 1) {
      if(!this._overlaps(range, this.stack[range.axis][i])) {
        this.stack[range.axis][i] = range;
        return i;
      } else if(this._isLast(i, this.stack[range.axis])) {
        this.stack[range.axis].push(range);
        return i + 1;
      }
    }
  }

  /**
   * Determine whether two ranges overlap each other
   * @param {object} a - An object containing the start and end points of the range of a marker
   * @param {object} b - An object containing the start and end points of the range of a marker
   * @return {boolean} - A value indicating whether the two ranges overlap
   * @private
   */
  _overlaps(a, b) {
    if (b) {
      const minA = Math.min(a.start, a.end || a.start);
      const minB = Math.min(b.start, b.end || b.start);
      const maxA = Math.max(a.start, a.end || a.start);
      const maxB = Math.max(b.start, b.end || b.start);
      return minA >= minB && minA <= maxB
          || maxA >= minB && maxA <= maxB
          || minA <= minB && maxA >= maxB;
    }
    return false;
  }

  /**
   * Determine whether an index corresponds to the last element of the stack
   * @param {number}} i - An index
   * @return {boolean} - A value indicating whether the index corresponds to the last element of the stack
   * @private
   */
  _isLast(i, stack) {
    return i === stack.length - 1;
  }

  /**
   * Update the offset of the stack based on the current range
   * @param {object} range - An object containing the start and end points of the range of a marker
   * @param {object} level - The level in the stack corresponding to the reference range
   * @private
   */
  _updateOffset(range, level) {
    if(range &&
       range.axis === 'x' &&
      (this._overlaps(range, this._getSizeLabelRange())
      || this._overlaps(range, this._getYLabelRange()))
      && level === this.stack[range.axis].length - 1) {
      this.stack.x.offset = this.stack.x.length + 1;
    }
  }

  /**
   * Obtain the range of the size label (Present in BubbleCharts only)
   * @return {object} - An object containing the start and end points of the range of the size label
   * @private
   */
  _getSizeLabelRange() {
    if (typeof this.chart.r !== 'undefined') {
      const sizeLegend = this.canvas.select('.size-legend');
      const sizeIcon = sizeLegend.select('.icon');

      const width = (this._getWidth(sizeLegend) - this._getWidth(sizeIcon)) + 16;
      const padding = this.unit / 2;
      const max = this.chart.width;

      const start = (max - width) - padding;
      const end = max + padding;

      return { start, end };
    }
    return null;
  }

  /**
   * Obtain the range of the y-axis label
   * @return {object} - An object containing the start and end points of the range of the y-axis label
   * @private
   */
  _getYLabelRange() {
    if (this.chart.y && this.chart.y.unit !== '') {
      const unit = this.canvas.select('.left.axis .unit');
      const width = this._getWidth(unit);
      const left = unit.node().getBBox().x;
      const padding = this.unit / 2;

      const start = left - padding;
      const end = width + left + padding;

      return { start, end };
    }
    return null;
  }

  /**
   * Sort values by stack level
   * @param {number})} a - The item to be sorted
   * @param {number}} b - The reference item for sorting
   * @return {number}} - A number representing whether item a should precede or follow item b
   * @private
   */
  _sortStack(a, b) {
    return a.stackLevel - b.stackLevel;
  }

  /**
   * Empty the temporary label text content
   * @private
   */
  _clearLabel() {
    if(this.label) {
      this.label.text('');
    }
  }

  /**
   * Update the stage to accomodate markers
   * @private
   */
  _updateStage() {
    this.offset.x = this._getOffset(this.stack.x);
    this.offset.y = this._getOffset(this.stack.y);

    this.chart.margin = Object.assign(this.chart.margin, { right: this.offset.y });
    this.chart.draw();
    d3.select(this.chart.element)
      .select('.chart')
      .transition()
      .duration(this.firstTime ? 0 : this.animationSpeed)
      .attr('height', this.stage.height + this.offset.x + this.stage.margin.bottom)
      .select('.canvas')
      .attr('transform', `translate(${this.stage.margin.left}, ${this.offset.x})`);
  }

  /**
   * Obtain the offset necessary to accommodate the markers
   * @param {Array} stack - An array of the points on an axis of a marker stack
   * @private
   */
  _getOffset(stack) {
    const levels = this.autoMargin ? Math.max(stack.length, stack.offset, 1) : 1;
    const clearance = stack.offset >= stack.length && stack.offset > 0 ? 16 : 0;
    return (levels * this.hoverHeight) + clearance;
  }

  /**
   * Add highlight functions when hovering elements directly on the stage
   * @private
   */
  _directHover() {
    this.canvas
      .selectAll('.dot-group, .bar-group')
      .on('mouseover', (d) => this._highlight(d.name || d, true))
      .on('mouseout', () => this._highlight(null, true));
  }

  /**
   * Draw the markers, update and exit
   * @private
   */
  _draw() {
    if (this.markerData) {
      this._addMarkers();
      this._addDefs();
      this._addHover();
      this._update();
      this._exit();
    }
  }

  /**
   * Add the markers
   * @private
   */
  _addMarkers() {
    const markerSet = this._getMarkerSet();
    const groups = this._addMarkerGroups(markerSet);
    this._addMarkerContents(groups);
  }

  /**
   * Generate the marker set and select all marker groups
   * @return {d3.selection} - A d3 selection containing all marker groups within the marker set
   * @private
   */
  _getMarkerSet() {
    const before = this._getBefore();
    return this._selectOrAppend(
      this.canvas,
      '.chart-marker-set',
      {
        before,
        attributes: {
          class: 'chart-marker-set'
        }
      }
    )
      .selectAll('.marker-group');
  }

  /**
   * Get the correct selector for the node before which the marker set should be appended
   * @return {string} - A selector for the node before which the marker set should be appended
   * @private
   */
  _getBefore() {
    const beforeList = [
      '.line-group',
      '.tooltip-line',
      '.crosshair',
      '.bar-group',
      '.mouse-area'
    ];
    return beforeList.find(name => this._getNode(name));
  }

  /**
   * Get the node matching the selector
   * @param {string} selector - A selector for the node to be returned
   * @return {d3.selection} - A d3 selection containing the node matching the selector
   * @private
   */
  _getNode(selector){
    return this.canvas.select(selector).node();
  }

  /**
   * Select an element or append it if it does not exist
   * @param {d3.selection} parent - A d3 selection containing the parent of the element to be appended
   * @param {string} selector - The selector of the element to select or append
   * @param {object} options - An object containing the options for the element to be selected or appended
   * @return {d3.selection} - A d3 selection containing the element to be selected or appended
   * @private
   */
  _selectOrAppend(parent, selector, options = {}) {
    const defaults = {
      type: 'g',
      before: null,
      attributes: {}
    };
    const opts = Object.assign(defaults, options);

    if(parent.select(`${selector}`).empty()) {
      return this._attrs(
        parent.insert(opts.type, opts.before),
        opts.attributes
      );
    }
    return parent.select(`${selector}`);
  }

  /**
   * Add attributes to an element and return the element
   * @param {d3.selection} element - A d3 selection containing the element to which the attributes will be appended
   * @param {object} attributes - An object containing the attributes to append
   * @return {object} - A d3 selection containing the element with the appended attributes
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
   * Bind the data corresponding to the markers and append the groups containing individual markers
   * @param {d3.selection} markerSet - A d3 selection containing the marker set
   * @return {d3.selection} - A d3 selection containing a marker group element
   * @private
   */
  _addMarkerGroups(markerSet) {
    this.markerSet = this._bindData(markerSet);
    const enter = this.markerSet.enter();
    return this._appendMarkerGroup(enter);
  }

  /**
   * Bind the data corresponding to the individual markers
   * @param {d3.selection} selection - A d3 selection to which the data will be bound
   * @return {d3.selection} - The d3 selection with the data bound
   * @private
   */
  _bindData(selection) {
    return selection
      .data(
        this.fitMarkers,
        d => d.id
      );
  }

  /**
   * Append a group element for each marker
   * @param {d3.selection} selection - A d3 enter selection
   * @return {d3.selection} - The d3 selection containing the groups for each marker
   * @private
   */
  _appendMarkerGroup(selection) {
    return selection
      .append('g')
      .attr('class', d => this._getClassNames(d))
      .attr('name', d => d.name);
  }

  /**
   * Obtain a string with the appropriate class names for each marker group
   * @param {object} d - An object containing the data for an individual marker
   * @return {string} - A string of space-separated class names for each marker group
   * @private
   */
  _getClassNames(d) {
    const classList = ['marker-group'];
    if(d.end){
      classList.push('extended');
    } else {
      classList.push('single');
    }
    classList.push(this.getColor(d.name));

    if(d.strokeStyle || this.strokeStyle){
      classList.push(d.strokeStyle || this.strokeStyle);
    }
    return classList.join(' ');
  }

  /**
   * Add the relevant contents to each marker group
   * @param {d3.selection} group - A d3 selection containing a marker group
   * @private
   */
  _addMarkerContents(group) {
    this._appendPath(group);
    this._appendExtended(group);
    this._addLabel(group);
    this._appendHead(group);
  }

  /**
   * Append the marker path to the marker group
   * @param {d3.selection} selection - A d3 selection containing a marker group
   * @param {boolean} [end = false] - A boolean indicating whether the marker is an end marker or not
   * @private
   */
  _appendPath(selection, end = false) {
    const type = end ? 'end' : 'start';
    this._updateMarker(
      selection
        .append('path')
        .attr('class', `marker ${type}`),
      this.firstTime,
      end
    );
  }

  /**
   * Update the the marker path
   * @param {d3.selection} selection - A d3 selection containing a marker group
   * @param {boolean} expand - A value indicating whether the body is expanded or not
   * @param {boolean} [end = false] - a value indicating whether the path represents the end point of an extended marker
   * @private
   */
  _updateMarker(selection, expand) {
    selection
      .filter('.start')
      .attr('d', d => this._single(
        this._fitOnAxis(d).start,
        this._getMarkerLength(d, expand),
        d.axis
      ));

    selection
      .filter('.end')
      .attr('d', d => this._single(
        this._fitOnAxis(d).end,
        this._getMarkerLength(d, expand),
        d.axis
      ));

    return selection;
  }

  /**
   * Generate the drawing for the marker path
   * @param {(number|string|Date)} common - The position of the marker along the common axis
   * @param {number} length - The length of the marker in pixels
   * @return {d3.path} - A d3 path object
   * @private
   */
  _single(common, length, axis) {
    if(this._withinView(common, axis)) {
      const values = axis === 'y' ?
        {
          start: {
            x: 0,
            y: common
          },
          end: {
            x: length,
            y: common
          }
        } : {
          start: {
            x: common,
            y: this._getLength(axis) - length
          },
          end: {
            x: common,
            y: this._getLength(axis)
          }
        };
      return this._line(values);
    }
    return null;
  }

  /**
   * Determine if a point is within view in the chart
   * @param {number} point - The point to be tested
   * @return {boolean} - A value indicating whether the point is within view in the chart
   * @private
   */
  _withinView(point, axis) {
    const range = axis === 'y' ? this.chart.height : this.chart.width;
    return point > 0 && point < range;
  }

  /**
   * Generate the drawing for a line given a set of points
   * @param {[number]} start - An array containing the x and y values for the first point of the line
   * @param {[number]} end - An array containing the x and y values for the last point of the line
   * @param {[[number]]} [moveTo = []] - An array of arrays with the x and y coordinates for any intermediate points
   * @return {d3.path} - A d3 path object
   * @private
   */
  _line({ start, end, moveTo = [] }) {
    moveTo.push(end);
    const context = d3.path();
    context
      .moveTo(
        start.x,
        start.y
      );
    moveTo.forEach(p => {
      context
        .lineTo(
          p.x,
          p.y
        );
    });
    return context;
  }

  /**
   * Obtain length of a marker
   * @param {object} d - An object containing the data for an individual marker
   * @param {boolean} expand - A value indicating whether the marker is extended or not
   * @return {number} - The length of the marker in pixels
   * @private
   */
  _getMarkerLength(d, expand) {
    if (expand) {
      return this._getLength(d.axis) + this.unit + this._getStackPos(d);
    }
    return 0;
  }

  /**
   * Obtain the stacking position (i.e., the pixel psoition) of a marker
   * @param {object} d - An object containing the data for an individual marker
   * @return {number} - The stacking position of the marker
   * @private
   */
  _getStackPos(d) {
    const offset = this._getOffset(this.stack[d.axis]);
    return offset - ((d.stackLevel + 1) * this.hoverHeight);
  }

  /**
   * Append the paths that are specific to extended markers
   * @param {d3.selection} selection - A d3 selection containing the individual marker groups
   * @private
   */
  _appendExtended(selection) {
    const extended = selection
      .filter(d => d.end);

    this._appendPath(extended, true);

    this._updateOverlay(
      extended
        .append('path')
        .classed('overlay', true)
        .classed('horizontal', d => d.axis === 'y'),
      this.firstTime
    );
  }

  /**
   * Update the extended markers overlay path
   * @param {d3.selection} selection - A d3 selection containing the individual marker groups
   * @param {boolean} expand - Whether the marker is in expanded position or not
   * @private
   */
  _updateOverlay(selection, expand) {
    return selection
      .attr('d', d => this._extended(d, this._getMarkerLength(d, expand)))
      .attr('style', d => this._getOverlayTransform(d));
  }

  /**
   * Generate the extended marker overlay path
   * @param {object} d - An object containing the data for an individual marker
   * @param {number} length - The length of the marker in pixels
   * @return {d3.path} - A d3 path object containing the extended marker overlay path
   * @private
   */
  _extended(d, length) {
    const { start, end } = this._fitOnAxis(d);
    const values = d.axis === 'y' ?
      [
        0,
        start,
        length,
        end - start
      ] : [
        start,
        this._getLength(d.axis) - length,
        end - start,
        length
      ];
    const context = d3.path();
    context.rect(...values);
    return context;
  }

  /**
   * Obtain the transform attribute for the marker overlay
   * @param {object} d - An object containing the data for an individual marker
   * @return {string} - A string describing the transform attribute for the marker overlay
   * @private
   */
  _getOverlayTransform(d) {
    return d.axis === 'y' ?
      `transform-origin: ${(this._getLength(d.axis) + this._getStackPos(d) + this.unit)}px 0;`:
      `transform-origin: 0 -${this._getStackPos(d) + 12}px;`;
  }

  /**
   * Add labels if showLabels is true
   * @param {d3.selection} group - A d3 selection containing the marker group
   * @return {(d3.selection|null)} - A d3 selection containing the label, or null
   * @private
   */
  _addLabel(group) {
    if (this.showLabels){
      return this._updateLabel(
        group
          .append('text')
          .attr('text-anchor', 'middle')
          .classed('label', true)
          .text(d => d.name),
        +this.firstTime
      );
    }
    return null;
  }

  /**
   * Update the position and opacity of a label
   * @param {d3.selection} selection - A d3 selection containing the label
   * @param {number} opacity - The target opacity for the label as a number between o and 1
   * @return {d3.selection} - A d3 selection containing the label with the updated position and opacity
   * @private
   */
  _updateLabel(selection, opacity) {
    return selection
      .attr('transform', d => this._getLabelTransform(d))
      .attr('opacity', d => this._getLabelOpacity(d, opacity));
  }

  /**
   * Obtain the transform attribute of the label
   * @param {object} d - An object containing the data for an individual marker
   * @return {string} - A string describing the transform attribute for the marker overlay
   */
  _getLabelTransform(d) {
    const labelPos = this._getLabelPos(d);
    return d.axis === 'y' ?
      `translate(${
        this._getLength(d.axis) +
        (this.unit * 2) +
        this._getStackPos(d)} ${labelPos}) rotate(90)` :
      `translate(${labelPos} ${- ((this.unit * 2) + this._getStackPos(d))})`;
  }

  /**
   * Obtain the position of a label
   * @param {object} d - An object containing the data for an individual marker
   * @return {number} - The position of the label in pixels
   * @private
   */
  _getLabelPos(d) {
    const { start, end } = this._fitOnAxis(d);
    const offset = d.end ? (end - start) / 2 : 0;
    return start + offset;
  }

  /**
   * Obtain the opacity of a label
   * @param {object} d - An object containing the data for an individual marker
   * @return {number} - The target opacity of a label as a number between o and 1
   * @private
   */
  _getLabelOpacity(d, opacity) {
    const labelPos = this._getLabelPos(d);
    if (this._withinView(labelPos, d.axis)) {
      return opacity;
    }
    return 0;
  }

  /**
   * Append the marker head, composed of the identifier and the range indicator
   * @param {d3.selection} selection - A d3 selection containing the marker group
   * @return {d3.selection} - A d3 selection containing the marker head
   * @private
   */
  _appendHead(selection) {
    return this._updateHead(
      selection
        .append('path')
        .classed('head', true),
      +this.firstTime
    );
  }

  /**
   * Update the path and opacity of the marker head
   * @param {d3.selection} selection - A d3 selection containing the marker group
   * @param {number} opacity - A number between 0 and 1 representing the opacity of the marker head
   * @return {d3.selection} - A d3 selection containing the marker head
   * @private
   */
  _updateHead(selection, opacity) {
    return selection
      .attr('d', d => this._head(d))
      .attr('opacity', opacity)
      .attr('marker-mid', d => this._useIdentifier(d))
      .attr('marker-start', d => this._useDefault(d, 'start'))
      .attr('marker-end', d => this._useDefault(d, 'end'));
  }

  /**
   * Generate the head path
   * @param {object} d - An object containing the data for an individual marker
   * @return {d3.path} - A d3 path
   * @private
   */
  _head(d) {
    const { start, end } = this._fitOnAxis(d);
    const mid = d.end ? start + ((end - start) / 2): start;
    if (this._withinView(mid, d.axis)) {
      const hLength = this._getLength(d.axis) + this.unit + this._getStackPos(d);
      const vLength = - (this.unit + this._getStackPos(d));
      const values = d.axis === 'y' ?
        {
          start: {
            x: hLength,
            y: start
          },
          moveTo: [{
            x: hLength,
            y: mid
          }],
          end: {
            x: hLength,
            y: end
          }
        } : {
          start: {
            x: start,
            y: vLength
          },
          moveTo: [{
            x: mid,
            y: vLength
          }],
          end: {
            x: end,
            y: vLength
          }
        };
      return this._line(values);
    }
    return null;
  }

  /**
   * Obtain the URL to the correct identifier definition
   * @param {object} d - an object containing the data for an individual marker
   * @param {(string|null)} [identifier = null] - The name of an identifier to override the default
   * @return {string} - A string representing the URL of the correct identifier definition
   * @private
   */
  _useIdentifier(d, identifier = null){
    return `url(#${this._getVisualKey(identifier, d, '-')})`;
  }

  /**
   * Obtain an identifier and color combination
   * @param {string} [identifier] - The name of the identifier to override the default
   * @param {object} d - an object containing the data for an individual marker
   * @param {string} [separator = ' '] - A string to separate the identifier and color
   * @return {string} - A string representing an identifier and color combination
   * @private
   */
  _getVisualKey(identifier, d, separator = ' ') {
    return `${identifier || d.identifier}${separator}${d.color}`;
  }

  /**
   * Obtain the URL of the head for the range indicator if the marker is extended
   * @param {object} d - An object containing the data for an individual marker
   * @return {(string|null)} - A string representing the URL of the default identifier definition or null
   * @private
   */
  _useDefault(d, type) {
    const { start, end } = this._fitOnAxis(d);
    const axisRange = d.axis === 'y' ? this.chart.height : this.chart.width;
    if(type === 'start' && start <= 0) {
      return null;
    }
    if(type === 'end' && end >= axisRange) {
      return null;
    }
    return d.end ? this._useIdentifier(d, 'default') : null;
  }

  /**
   * Add the marker head definitions
   * @private
   */
  _addDefs() {
    const defs = this._getMarkerDefs();
    const defSet = this._bindData(defs);
    const enter = defSet.enter();
    const unique = this._getUnique(enter);

    this._appendDefs(unique, 'default');
    this._appendDefs(unique);
  }

  /**
   * Select or append a definition element and select all definitions
   * @return {d3.selection} - A d3 selection containing the marker head definitions
   * @private
   */
  _getMarkerDefs() {
    return this._selectOrAppend(
      this.canvas,
      'defs',
      {
        type: 'defs'
      }
    )
      .selectAll('.marker-def');
  }

  /**
   * Remove duplicate marker entries from a selection
   * @param {d3.selection} selection - A d3 selection containing markers
   * @return {d3.selection} - A d3 selection without duplicate markers
   * @private
   */
  _getUnique(selection) {
    const names = [];
    return selection
      .filter(d =>
        !names.includes(this._getVisualKey(null, d))
        && names.push(this._getVisualKey(null, d))
      );
  }

  /**
   * Append the marker element and path for the marker head definitions
   * @param {d3.selection} selection - A d3 selection containing the enter set for the marker head definitions
   * @param {(string|null)} [identifier = null] - The name of the identifier with which to override the definition
   * @private
   */
  _appendDefs(selection, identifier = null) {
    const defMarkers = this._addDefMarkers(selection, identifier);
    this._addDefPaths(defMarkers, identifier);
  }

  /**
   * Append the marker element for the marker head definitions
   * @param {d3.selection} selection - A d3 selection containing the enter set for the marker head definitions
   * @param {(string|null)} identifier - The name of the identifier with which to override the definition
   * @return {d3.selection} - A d3 selection containing the marker element for the marker head definition
   * @private
   */
  _addDefMarkers(selection, identifier) {
    return this._attrs(
      selection
        .append('marker'),
      {
        markerWidth: this.unit,
        markerHeight: this.unit,
        refX: 0,
        refY: 0,
        orient: 'auto',
        viewBox: `-${this.unit / 2} -${this.unit / 2} ${this.unit} ${this.unit}`,
        class: d => `marker-def ${this._getVisualKey(identifier, d)}`,
        id: d => this._getVisualKey(identifier, d, '-')
      }
    );
  }

  /**
   * Append the path for the marker head definitions
   * @param {d3.selection} selection - A d3 selection containing the enter set for the marker head definitions
   * @param {(string|null)} identifier - The name of the identifier with which to override the definition
   * @return {d3.selection} - A d3 selection containing the path for the marker head definition
   * @private
   */
  _addDefPaths(selection, identifier){
    return selection
      .append('path')
      .attr('d', d => this._getIdentifierPath(identifier, d));
  }

  /**
   * Obtain the correct identifier path
   * @param {(string|null)} identifier - A string containing the name of the identifier
   * @param {d3.selection} d - An object containing the data for an individual marker
   * @return {d3.path} - A d3 path object for the identifier
   * @private
   */
  _getIdentifierPath(identifier, d){
    if(identifier || d.identifier) {
      return this.identifierScale[identifier || d.identifier]();
    }
    return this.getIdentifier(d.name).draw();
  }

  /**
   * Create and append the hover areas
   * @private
   */
  _addHover() {
    const hovers = this._addHoverGroup();
    this.hoverSet = this._bindData(hovers);
    const enter = this.hoverSet.enter();
    this._appendHover(enter);
    this._addHoverClass(this.hoverClass);
  }

  /**
   * Append or select hover group
   * @return {d3.selection} - A d3 selection containing the different marker hover areas
   * @private
   */
  _addHoverGroup() {
    return this._selectOrAppend(
      this.canvas,
      '.marker-hover-areas',
      {
        attributes: {
          class: 'marker-hover-areas'
        }
      }
    )
      .selectAll('.marker-hover, .marker-hover-areas .dot-hover');
  }

  /**
   * Append the marker hover area and add mousenter and mouseleave events
   * @param {d3.selection} group - A d3 selection containing the hover group
   * @return {d3.selection} - A d3 selection containing the marker hover area
   * @private
   */
  _appendHover(group) {
    return this._updateHover(
      group
        .append('path')
        .classed(this.hoverClass, true)
        .on('mouseenter', this._mouseChange.bind(this))
        .on('mouseleave', this._mouseChange.bind(this))
    );
  }

  /**
   * Update the marker hover area path
   * @param {d3.selection} selection - A d3 selection containing the hover area
   * @return {d3.selection} - A d3 selection containing the updated marker hover area
   * @private
   */
  _updateHover(selection) {
    return selection
      .attr('d', d => this._hover(d));
  }

  /**
   * Obtain the marker hover area path
   * @param {object} d - An object containing the data for an individual marker
   * @return {d3.path} - A d3 marker hover path
   * @private
   */
  _hover(d) {
    const mid = this._getLabelPos(d);
    if (this._withinView(mid, d.axis)) {
      const context = d3.path();
      const { start, end } = this._getHoverArea(d);
      const values = d.axis === 'y' ?
        [
          this._getLength(d.axis) + this._getStackPos(d),
          start,
          this.hoverHeight,
          end
        ] : [
          start,
          - (this.hoverHeight + this._getStackPos(d)),
          end,
          this.hoverHeight
        ];
      context.rect(...values);
      return context;
    }
    return null;
  }


  /**
   * Update the highlighted markers and the tooltip on mouseenter/mouseleave
   * @param {object} d - An object containing the data for an individual marker
   * @private
   */
  _mouseChange(d) {
    const event = d3.event;
    const key = event.type === 'mouseenter' ? d.name : null;
    const tooltipData = [
      {
        line: true,
        values: [
          {
            value: `<svg width="16" height="16" viewBox="-4 -4 8 8">
  <path class="identifier ${d.identifier} ${this.colorScale.get()(d.name)}"
  d="${this._getIdentifierPath(d.identifier)}"></path>
</svg>`
          },
          { value: d.name }
        ]
      }
    ];

    tooltipData.push({
      values: [
        { value: this.tooltipLabels.start },
        { value: this._formatDate(d.start, d.axis), bold: true }
      ]
    });

    if (d.end) {
      tooltipData.push({
        values: [
          { value: this.tooltipLabels.end },
          { value: this._formatDate(d.end, d.axis), bold: true }
        ]
      });

      const interval = this._getInterval(d);
      if (interval) {
        tooltipData.push({
          values: [
            { value: this.tooltipLabels.interval },
            { value: interval, bold: true }
          ]
        });
      }
    }

    if (d.info) {
      // add line to previous row
      tooltipData[tooltipData.length - 1].line = true;

      tooltipData.push({
        values: [
          { value: d.info, colspan: 2, style: 'max-width: 120px' }
        ]
      });
    }

    this.tooltipBox.update(tooltipData);

    this._highlight(key);
  }

  /**
   * Select all marker groups and update
   * @private
   */
  _update() {
    const selection = this.canvas
      .selectAll('.marker-group, .marker-hover, .marker-hover-areas .dot-hover')
      .transition();

    this._updateAndSync(selection);
  }

  /**
   * Update each of the components of the marker groups and apply the appropriate transition
   * @param {d3.selection} selection - A d3 selection containing the marker group
   * @param {object} opts - An object containing the options for the transition animations
   * @param {boolean} fadeIn - Whether to fade in our out the marker components
   * @private
   */
  _updateAndSync(selection, fadeIn = true, opts = {}) {
    const defaults = {
      main: null,
      markers: null,
      labels: null,
      hover: null
    };

    const { main, markers, labels } = Object.assign(defaults, opts);

    this._durationAndDelay(selection, main);

    const allMarkers = this._updateAll(selection, 'marker', fadeIn);
    this._durationAndDelay(allMarkers, markers);

    const allLabels = this._updateAll(selection, 'label', +fadeIn);
    this._durationAndDelay(allLabels, labels);

    const allHeads = this._updateAll(selection, 'head', +fadeIn);
    this._durationAndDelay(allHeads, labels);

    const allOverlays = this._updateAll(selection, 'overlay', fadeIn);
    this._durationAndDelay(allOverlays, markers);

    this._updateHover(selection);
  }

  /**
   * Update all the elements that match the "type" argument
   * @param {d3.selection} selection - A d3 selection containing elements to update
   * @param {string} type - The name of the type of elements to update
   * @param {boolean} fadeIn - Whether to fade in our out the marker components
   * @private
   */
  _updateAll(selection, type, fadeIn) {
    return this[`_update${this._capitalize(type)}`](
      this._inheritData(
        selection
          .selectAll(`.${type}`)
      ),
      fadeIn
    );
  }

  /**
   * Capitalize a string
   * @param {string} s - A string to capitalize
   * @return {string} - The capitalized string
   * @private
   */
  _capitalize(s){
    return s[0].toUpperCase() + s.slice(1);
  }

  /**
   * Forward the data bound to a marker groups to its components
   * @param {d3.selection} selection - A d3 selection containing a marker group
   * @return {d3.selection} - The d3 selection with its data bound to its components
   * @private
   */
  _inheritData(selection) {
    return selection
      .each((_, i, nodes) => {
        const node = nodes[i];
        d3.select(node).datum(d3.select(node.parentNode).datum());
      });
  }

  /**
   * Add animation duration and delay to the selection
   * @param {d3.selection} selection - A d3 selection containing the components of the markers
   * @param {object} opts - An object containing the options for the transition animations
   * @return {d3.selection} - A d3 selection with the duration and delay added
   * @private
   */
  _durationAndDelay(selection, opts = {}){
    const defaults = {
      duration: this.animationSpeed,
      delay: 0
    };

    const { duration, delay } = Object.assign(defaults, opts);
    return selection
      .duration(duration)
      .delay(delay);
  }

  /**
   * Transition and remove markers
   * @private
   */
  _exit() {
    this.hoverSet
      .exit()
      .remove();

    const selection = this.markerSet
      .exit()
      .transition()
      .remove();

    this._updateAndSync(selection, false);
  }

  /**
   * Remove all event listeners
   * @public
   */
  destroy() {
    this.canvas
      .selectAll('.marker-hover, .marker-group .dot-hover')
      .on('mouseenter', null)
      .on('mouseleave', null);

    this.canvas
      .selectAll('.chart-marker-set, .marker-hover-areas')
      .remove();

    window.removeEventListener('resize', this.resize);
  }

  /**
   * Calculate the duration of the marker based on the start and end values
   * @param {Object} data - The data of an individual marker
   * @return {string} - A string containing the duration of the marker
   * @private
   */
  _getInterval(data) {
    if (this._isTime(data.axis)) {
      const result = data.end.getTime() - data.start.getTime();
      return this._timeToHuman(result);
    }
    const result = data.end - data.start;
    return isNaN(result) ? null : result;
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

  /**
   * Add a hover class to the already existing hover classes
   * @param {string} newClass - The new class to add as a hover class
   * @return {Array} - A collection of hover classes
   * @private
   */
  _addHoverClass(newClass) {
    const hoverClasses = this._toArray(this.tooltipBox.hoverClass);
    hoverClasses.push(newClass);
    this.tooltipBox.hoverClass = hoverClasses;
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
}
