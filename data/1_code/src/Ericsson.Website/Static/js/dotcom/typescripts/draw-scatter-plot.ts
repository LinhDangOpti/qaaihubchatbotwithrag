import scatterPlot from '../../eds-modules/scatter-plot.js';

class DrawScatterPlot {
    constructor() {
        this.init();
    }

    init() {
        this.setHeightScatterPlot();
        scatterPlot.init();
    }

    setHeightScatterPlot() {
        const scatterPlotNodes = document.querySelectorAll<HTMLElement>('.scatter-plot');

        scatterPlotNodes.forEach((element: HTMLElement) => {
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

const drawScatterPlot = new DrawScatterPlot();

export default DrawScatterPlot;
export { drawScatterPlot };