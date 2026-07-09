import HorizontalBarGraph from "../../eds-modules/horizontal-bar-graph";
import chartGtmManger from "./chart-gtm-manager";

class HorizontalBarGraphDrawer {
  /**
   * Constructs a new instance of the HorizontalBarGraphDrawer class.
   * Initializes the instance and adds click event listeners.
   */
  constructor() {
    this.init();
    this.addClickEventListeners();
    this.rtlHorizontalBarGraph();
  }

  /**
   * Initializes the HorizontalBarGraph.
   * @returns {void}
   */
  init(): void {
    HorizontalBarGraph.init();
  }

  /**
   * Adjusts the horizontal bar graph for right-to-left (RTL) layouts.
   * If the body of the document has a class of "rtl", it finds all elements with the class "horizontal-bar-graph"
   * and adjusts their "value" and "unit" text elements for RTL.
   * @returns {void}
   */
  rtlHorizontalBarGraph(): void {
    if (document.body.classList.contains("rtl")) {
      const graphs = document.querySelectorAll<HTMLElement>(".horizontal-bar-graph");

      graphs.forEach((graph) => {
        const values = graph.querySelectorAll<HTMLElement>("text.value");

        values.forEach((value) => {
          value.style.transform = `rotate3d(0, 1, 0, 180deg) translateX(${-(parseFloat(value.getAttribute('x') || '') * 2 - 4)}px)`;
        });

        const units = graph.querySelectorAll<HTMLElement>("text.unit");

        units.forEach((unit) => {
          unit.style.transform = `rotate3d(0, 1, 0, 180deg) translateX(${-(parseFloat(unit.getAttribute('x') || '') - 48)}px)`;
        });
      });
    }
  }

  /**
   * Adds click event listeners to all "pill" elements within the horizontal bar graph.
   * When a pill is clicked, it fires an event with the chartGtmManger.
   * @returns {void}
   */
  addClickEventListeners(): void {
    const pills = document.querySelectorAll<HTMLElement>(".horizontal-bar-graph .pill");

    pills.forEach((pill) => {
      pill.addEventListener("click", () => {
        chartGtmManger.fire(pill, ".horizontal-bar-graph", "Bar", "Click pill");
      });
    });
  }
}

const horizontalBarGraphDrawer = new HorizontalBarGraphDrawer();

export default horizontalBarGraphDrawer;
export { HorizontalBarGraphDrawer };
