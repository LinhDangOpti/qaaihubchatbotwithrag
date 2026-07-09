import StackedAreaChart from "../../eds-modules/stacked-area-chart";

class StackedAreaChartHelper {
  constructor() {
    this.setHeightStackedAreaChart();
    this.initStackedAreaChart();
    this.rtlStackedAreaChart();
  }

  /**
   * Adjusts the orientation of the stacked area chart for right-to-left languages.
   * It rotates and translates the labels and units of the chart.
   */
  rtlStackedAreaChart() {
    if (document.body.classList.contains("rtl")) {
      document.querySelectorAll<HTMLElement>('.stacked-area-chart .label.value').forEach((element: HTMLElement) => {
        element.style.transform = `rotate3d(0, 1, 0, 180deg) translateX(-${(parseInt(element.getAttribute('x') || '') * 2 - 4)}px)`;
      });

      document.querySelectorAll<HTMLElement>('.stacked-area-chart text.unit').forEach((element: HTMLElement) => {
        element.style.transform = `rotate3d(0, 1, 0, 180deg) translateX(-${(parseInt(element.getAttribute('x') || '') - 48)}px)`;
      });
    }
  }

  /**
   * Sets the height of the stacked area chart based on its width and size class.
   * If the chart has the 'size-medium' class, the height is set to the width.
   * If the chart has the 'size-large' class, the height is set to 16/9 of the width.
   * Otherwise, the height is set to 9/16 of the width.
   */
  setHeightStackedAreaChart() {
    document.querySelectorAll<HTMLElement>('.stacked-area-chart').forEach((element: HTMLElement) => {
      if (element.classList.contains('size-medium')) {
        element.setAttribute('data-height', Math.round(element.offsetWidth).toString());
      } else if (element.classList.contains('size-large')) {
        element.setAttribute('data-height', Math.round(element.offsetWidth * 16 / 9).toString());
      } else {
        element.setAttribute('data-height', Math.round(element.offsetWidth * 9 / 16).toString());
      }
    });
  }

  /**
   * Initializes the stacked area chart.
   */
  initStackedAreaChart() {
    StackedAreaChart.init();
  }
}

const stackedAreaChartHelper = new StackedAreaChartHelper();
export default stackedAreaChartHelper;
