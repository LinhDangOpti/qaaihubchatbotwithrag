import DonutGraphEDS from "@eds-modules/donut-graph";
import chartGtmManager from "./chart-gtm-manager";

class DonutGraphManager {
  constructor() {
    this.initDonutGraph();
    this.addClickEventListeners();
  }

  /**
   * Initializes the donut graph by calling the init method of DonutGraphEDS and transforming the donut chart.
   */
  initDonutGraph() {
    DonutGraphEDS.init();
  }

  /**
   * Adds click event listeners to the pills of each donut graph on the page.
   */
  addClickEventListeners() {
    const donutGraphs = document.querySelectorAll<HTMLElement>('.donut-graph');

    donutGraphs.forEach((donutGraph) => {
      const pills = donutGraph.querySelectorAll<HTMLElement>('.pill');

      pills.forEach((pill) => {
        pill.addEventListener('click', () => {
          chartGtmManager.fire(pill, ".donut-graph", "Donut", "Click pill");
        });
      });
    });
  }
}

const donutGraphManager = new DonutGraphManager();

export default donutGraphManager;
export {DonutGraphManager}