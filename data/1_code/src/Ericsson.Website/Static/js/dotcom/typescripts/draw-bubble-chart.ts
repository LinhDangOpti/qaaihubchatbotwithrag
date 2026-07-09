import bubbleChart from '../../eds-modules/bubble-chart.js';

class DrawBubbleChart {
    constructor() {
        this.init();
    }

    init() {
        this.setHeightBubbleChart();
        bubbleChart.init();
    }

    setHeightBubbleChart() {
        const bubbleChartNodes = document.querySelectorAll<HTMLElement>('.bubble-chart');

        bubbleChartNodes.forEach((element: HTMLElement) => {
            if (element.classList.contains('size-medium')) {
                element.setAttribute('data-height', Math.round(element.offsetWidth).toString());
            } else if (element.classList.contains('size-large')) {
                element.setAttribute('data-height', Math.round(element.offsetWidth * 16 / 9).toString());
            } else {
                element.setAttribute('data-height', Math.round(element.offsetWidth * 9 / 16).toString());
            }
        });
    }
}

const drawBubbleChart = new DrawBubbleChart();

export default DrawBubbleChart;
export { drawBubbleChart }