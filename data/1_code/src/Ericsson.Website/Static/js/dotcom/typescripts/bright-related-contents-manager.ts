import DataLayerService from "./helpers/dataLayerService";

/**
 * Manages the event handling for related contents in BrightEdge.
 */
class BrightEdgeRelatedContentsManager {
  /**
   * The anchor elements within the related list.
   */
  relatedListAnchorElement: NodeListOf<HTMLAnchorElement>;

  /**
   * Creates an instance of the BrightEdgeRelatedContentsManager class.
   * @param {string} relatedListAnchorSelector - The selector for the related list anchor elements.
   */
  constructor(relatedListAnchorSelector: string) {
    this.relatedListAnchorElement = document.querySelectorAll<HTMLAnchorElement>(relatedListAnchorSelector);
    this.attachEvent();
  }

  /**
   * Attaches the click event handler to each anchor element.
   */
  attachEvent() {
    this.relatedListAnchorElement.forEach((link: HTMLAnchorElement) => {
      link.addEventListener("click", this.handleClickEvent.bind(this));
    });
  }

  /**
   * Handles the click event for each anchor element.
   * @param {Event} event - The click event object.
   */
  handleClickEvent(event: Event) {
    const link = event.currentTarget as HTMLAnchorElement;

    DataLayerService.sendRelatedContentClick({
      relatedcontentName: link.getAttribute("title"),
      relatedcontentURL: link.getAttribute("href"),
    });
  }
}

const manager = new BrightEdgeRelatedContentsManager(".related-list a");
export default manager;
export { BrightEdgeRelatedContentsManager };