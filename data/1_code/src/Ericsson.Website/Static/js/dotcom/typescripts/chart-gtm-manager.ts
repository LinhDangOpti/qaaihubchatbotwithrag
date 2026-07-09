import DataLayerService from "./helpers/dataLayerService";

class ChartGtmManager {
  /**
   * Fires an event with the provided parameters.
   * @param {HTMLElement} pill - The pill element.
   * @param {string} chartContainerCssClass - The CSS class of the chart container.
   * @param {string} chartType - The type of the chart.
   * @param {string} actionType - The type of the action.
   */
  fire(pill?: HTMLElement, chartContainerCssClass?: string, chartType?: string, actionType?: string): void {
    const ancestor = chartContainerCssClass && pill?.closest(chartContainerCssClass);
    const blockName = ancestor && ancestor.getAttribute("data-blockname");

    DataLayerService.sendChartInteraction({
      chartId: blockName,
      chartPill: pill?.getAttribute("data-key"),
      chartType,
      chartAction: actionType,
    });
  }
}

/**
 * Instance of the ChartGtmManager class.
 */
const chartGtmManger = new ChartGtmManager();

export default chartGtmManger;
export { ChartGtmManager };
