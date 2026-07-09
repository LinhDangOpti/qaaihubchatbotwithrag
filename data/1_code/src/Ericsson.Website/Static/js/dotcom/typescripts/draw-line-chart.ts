import LineChart from "../../eds-modules/line-chart";
import chartGtmManger from "./chart-gtm-manager";

class LineChartManager {
  constructor() {
    this.setHeightLineChart();
    LineChart.init();
    this.addClickEventListeners();
  }

  /**
   * Adds click event listeners to the pills in the line chart.
   * When a pill is clicked, the `handlePillClick` method is called.
   */
  addClickEventListeners(): void {
    const pills = document.querySelectorAll<HTMLElement>(".multi-line-chart .pill");

    pills.forEach((pill) => {
      pill.addEventListener("click", () => {
        this.handlePillClick(pill);
      });
    });
  }

  /**
   * Sets the height of the line chart based on its width and size class.
   * If the chart has the 'size-medium' class, the height is set to the width.
   * If the chart has the 'size-large' class, the height is set to 16/9 of the width.
   * Otherwise, the height is set to 9/16 of the width.
   */
  setHeightLineChart() {
    const lineCharts = document.querySelectorAll<HTMLElement>('.multi-line-chart');

    lineCharts.forEach((lineChart) => {
      if (lineChart.classList.contains('size-medium')) {
        lineChart.setAttribute('data-height', Math.round(lineChart.offsetWidth).toString());
      } else if (lineChart.classList.contains('size-large')) {
        lineChart.setAttribute('data-height', Math.round(lineChart.offsetWidth * 16 / 9).toString());
      } else {
        lineChart.setAttribute('data-height', Math.round(lineChart.offsetWidth * 9 / 16).toString());
      }
    });
  }

  /**
   * Handles the click event on a pill.
   * Fires a Google Tag Manager event with the pill as the target.
   * @param {HTMLElement} pill - The pill that was clicked.
   */
  handlePillClick(pill: HTMLElement) {
    chartGtmManger.fire(pill, ".multi-line-chart", "Line", "Click pill");
  }
}

const lineChartManager = new LineChartManager();

export default lineChartManager;
export { LineChartManager };
