import * as d3 from 'd3';
import { PillGroup } from '../../pill/PillGroup';
import { ColorScale } from './ColorScale';

export class GeneralLegend {

  /**
   * Common legend component for charts
   * @param {Object} props - The properties to initialize the legend.
   * @param {HTMLElement} props.element - The DOM element to append the legend to.
   * @param {Function} props.draw - The chart draw function to update.
   * @param {Boolean} props.hidden - If true, the legend won't be drawn.
   * @param {Boolean} props.isTruncated - If true, the legend text will be truncated.
   */
  constructor(props) {
    this.element = props.element;
    this.draw = props.draw;
    this.hidden = props.hidden;
    this.pillsGroup = props.pillsGroup || 'series-group';
    this.highlight = props.highlight || (() => {});
    this.identifierScale = props.identifierScale || null;
    this.filter = {};
    this.pills = [];

    this.isCustomColorScale = false;
    if (props.colorScale) {
      this.isCustomColorScale = true;
      this.colorScale = props.colorScale;
    }
  }

  init() {
    if (this.hidden !== true) {
      this.legend = this._createLegend();
    }
  }

  update(data) {
    if (this.hidden !== true && data) {
      let hasChange = false;

      const dataMap = {};
      data.forEach(serie => {
        dataMap[serie.name] = true;
        if (this.filter[serie.name] === undefined) {
          this.filter[serie.name] = true;
          hasChange = true;
        }
      });

      Object.keys(data).forEach(name => {
        if (dataMap[name] === undefined) {
          delete this.filter[name];
          hasChange = true;
        }
      });

      if (hasChange) {
        if (this.isCustomColorScale === false) {
          this.colorScale = this._newColorScale(data);
        }

        this.columns = data.length > 0 ? Object.keys(data[0]) : data;
        this._updatePillGroups(this.pillsGroup, data);
      }
    }
  }

  destroy() {
  }

  getFilter() {
    return this.filter;
  }

  _newColorScale(data) {
    const colorScale = new ColorScale({ data });
    colorScale.init();
    return colorScale;
  }

  _createLegend() {
    return this._selectOrAppend(d3.select(this.element), 'chart-legend')
      .lower();
  }

  _selectOrAppend(element, className, type = 'div', attributes = {}) {
    if (element.select(`.${className}`).empty()) {
      return this._attrs(
        element.append(type).classed(className, true),
        attributes
      );
    }
    return element.select(`.${className}`);
  }

  _attrs(element, attributes) {
    for (const key in attributes) {
      if (Object.prototype.hasOwnProperty.call(attributes, key)) {
        element.attr(key, attributes[key]);
      }
    }
    return element;
  }

  _updatePillGroups(className, data) {
    const group = this._selectOrAppend(this.legend, className);
    const pills = this._updateData(group, data);
    this._appendContents(pills);
  }

  _updateData(element, data) {
    this._destroyPills();

    const pillsUpdate = element.selectAll('.pill').data(data);
    const pillsEnter = pillsUpdate.enter().append('span');
    pillsUpdate.exit().remove();

    const pills = pillsUpdate.merge(pillsEnter)
      .attr('data-key', d => d.name)
      .attr('class', d => this.filter[d.name] === false ? 'unselected' : '')
      .classed('pill', true)
      .classed('toggle', true)
      .on('mouseenter', (_event, d) => {
        const activePill = this.pills.filter(p => p.key === d.name)[0];
        if (activePill.instance.isSelected()) {
          this.highlight(d.name);
        } else {
          this.highlight();
        }
      })
      .on('mouseleave', () => {
        this.highlight();
      });

    this.selectAll = element
      .selectAll('.toggle-all')
      .remove();

    this.selectAll = element
      .selectAll('.toggle-all')
      .data(['Select all'])
      .enter()
      .append('a')
      .attr('href', '#')
      .on('click', (evt) => evt.preventDefault())
      .classed('toggle-all', true)
      .text('Select all');

    this._initPills.bind(this)(element);

    return pills;
  }

  _appendContents(pill) {
    if(this.identifierScale) {
      this._addIdentifier(pill);
    } else {
      this._appendIcon(pill);
    }

    const updateText = pill
      .selectAll('span')
      .data(d => [d])
      .text(d => d.name);
    updateText
      .enter()
      .append('span')
      .text(d => d.name);
  }

  _addIdentifier(pill) {
    const svg = this._appendSVG(pill);
    const identifiers = this._bindIdentifiers(svg);
    const enter = identifiers.enter();
    this._appendSeparator(enter);
    this._appendIdentifier(enter);
  }

  _appendSVG(selection) {
    return selection
      .append('svg')
      .datum(d => this._getIdentifierData(d))
      .attr('width', d => d.length * 16)
      .attr('height', '16')
      .attr('viewBox', d => `-4 -4 ${d.length * 8} 8`);
  }

  _bindIdentifiers(selection) {
    return selection
      .selectAll('path')
      .data(d => d);
  }

  _appendSeparator(selection){
    return selection
      .filter((_,i) => i > 0)
      .append('path')
      .classed('id-separator', true)
      .attr('d', (_, i) => {
        const left =  (i * 8) + 4;
        return `M${left},-3L${left},3`;
      });
  }

  _appendIdentifier(selection) {
    return selection
      .append('path')
      .attr('d', d => `${d.draw()}`)
      .attr('class', d => `identifier ${d.color} ${d.name}`)
      .attr('transform', (_, i) => `translate(${i * 8} 0)`);
  }

  _appendIcon(selection) {
    const selectionUpdate = selection
      .selectAll('i')
      .data(d => [d])
      .attr('class', d => `icon icon-alarm-level6 ${this.colorScale.get()(d.name)}`);
    selectionUpdate
      .enter()
      .append('i')
      .attr('class', d => `icon icon-alarm-level6 ${this.colorScale.get()(d.name)}`);
  }

  _getIdentifierData(data) {
    const identifier = this.identifierScale.get()(data.name);
    const color = this.colorScale.get()(data.name);
    return this._getIdentifiers(data).map(override => {
      if(override){
        return {
          name: override,
          draw: this.identifierScale[override].bind(this.identifierScale),
          color
        };
      }
      return {
        ...identifier,
        color
      };
    });
  }

  _getIdentifiers(data) {
    return [data.identifier].concat(
      data.markers
        .map(m => m.identifier)
        .filter(id => id !== undefined)
    );
  }

  _initPills(pillsGroup) {
    this.nativePillGroup = new PillGroup({
      element: pillsGroup.node(),
      action: () => {
        this.pills.forEach(pill => {
          this.filter[pill.key] = pill.instance.isSelected();
        });
        this.draw();
        this.highlight();
      }
    });
    this.nativePillGroup.init();
    this.pills = this.nativePillGroup.getPills().map(pill => ({
      instance: pill,
      key: pill.data.key
    }));
  }

  _destroyPills() {
    if (this.nativePillGroup) {
      this.nativePillGroup.destroy();
    }
  }

}
