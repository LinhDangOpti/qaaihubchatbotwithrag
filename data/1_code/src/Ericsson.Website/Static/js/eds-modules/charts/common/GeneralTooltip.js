import * as d3 from 'd3';

export class GeneralTooltip {

  constructor(props) {
    this.dom = {
      element: props.element,
      tooltip: undefined,
      content: undefined,
      tbody: undefined
    };

    this.disabled = false;
    this.hoverClass = props.hoverClass || '';
  }

  init() {
    d3.select(this.dom.element).selectAll('.chart-tooltip').remove();

    this.dom.tooltip = d3
      .select(this.dom.element)
      .append('div')
      .classed('chart-tooltip', true);

    this.dom.content = this.dom.tooltip
      .append('table')
      .classed('content', true);

    this.dom.tbody = this.dom.content.append('tbody');

    this._addEventListeners();
  }

  _addEventListeners() {
    let element = d3.select(this.dom.element).select('.chart');
    if (element.empty()) {
      element = d3.select(this.dom.element).select('.svg');
    }

    element
      .on('mousemove', (event) => {
        const mouseDistance = 16;
        const tooltipNode = this.dom.tooltip.node();

        this.dom.tooltip
          .classed('visible',
            this.disabled === false &&
            [].concat(this.hoverClass)
              .some(c => Array.from(event.target.classList).includes(c))
          )
          .style('top', () => {
            const tooltipHeight = tooltipNode.offsetHeight;
            if (event.clientY + tooltipHeight + mouseDistance > window.innerHeight) {
              return event.clientY - tooltipHeight - mouseDistance / 2 + 'px';
            } else {
              return event.clientY + 16 + 'px';
            }
          })
          .style('left', () => {
            const tooltipWidth = tooltipNode.offsetWidth;

            if (window.innerWidth > 480) {
              if (event.clientX + tooltipWidth + mouseDistance * 2 > window.innerWidth) {
                return event.clientX - tooltipWidth - mouseDistance + 'px';
              } else {
                return event.clientX + 8 + 'px';
              }
            } else {
              if (event.clientX + mouseDistance > tooltipWidth + 48) {
                return event.clientX - tooltipWidth - mouseDistance + 'px';
              } else {
                return '24px';
              }
            }
          });
      })
      .on('mouseleave', () => {
        this.dom.tooltip
          .classed('visible', false);
      });
  }

  update(matrix) {

    // tr

    const trUpdate = this.dom.tbody.selectAll('tr')
      .data(matrix);
    const trEnter = trUpdate
      .enter()
      .append('tr');
    trUpdate.exit().remove();

    const tr = trUpdate.merge(trEnter)
      .attr('class', d => d.line === true ? 'line' : 'tt-row');

    // td

    const tdUpdate = tr.selectAll('td')
      .data(d => d.values);
    const tdEnter = tdUpdate.enter()
      .append('td');
    tdUpdate.exit().remove();

    const td = tdUpdate.merge(tdEnter);

    td
      .attr('colspan', d => d.colspan !== undefined ? d.colspan : 1)
      .attr('class', (d, i) => {
        const classList = [];
        if (i !== 0) {
          classList.push('right-align');
        }
        if (d.bold === true) {
          classList.push('bold');
        }
        return classList.join(' ');
      })
      .attr('style', (d) => d.style);

    // Text fields.
    td.filter(d => d.icon === undefined).html(d => '<span>' + d.value + '</span>');

    // Icon fields.
    const tdIcons = td.filter(d => d.icon !== undefined).text('');

    const iconUpdate = tdIcons.selectAll('i')
      .data(d => [d])
      .attr('class', d => d.icon);
    iconUpdate
      .enter()
      .append('i')
      .attr('class', d => d.icon);
    iconUpdate.exit().remove();

    const spanUpdate = tdIcons.selectAll('span')
      .data(d => [d])
      .text(d => d.value);
    spanUpdate
      .enter()
      .append('span')
      .text(d => d.value);
    spanUpdate.exit().remove();
  }

  enable() {
    this.disabled = false;
  }

  disable() {
    this.disabled = true;
  }

}
