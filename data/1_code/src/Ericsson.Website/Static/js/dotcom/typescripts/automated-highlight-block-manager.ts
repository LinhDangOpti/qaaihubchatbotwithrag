import handlebarsTemplate from "@handlebars/automated-highlight-block.hbs";
import { AUTOMATED_HIGHLIGHT_BLOCK_API } from "./helpers/apiEndpoints";

const lang = document.documentElement.lang;

/**
 * Represents the configuration model for the AutomatedHighlightBlockManager class.
 */
interface configModel {
  feedUrl: string;
  blockDivSelector: string;
  preLoaderDivSelector: string;
}

/**
 * Represents the response model for the fetchData method.
 */
interface ResponseModel {
  Result?: boolean;
  Total: number;
};

/**
 * Manages the automated highlight block functionality.
 */
class AutomatedHighlightBlockManager {
  feedUrl: string;
  blockDivSelector: string;
  preLoaderDivSelector: string;

  /**
   * Creates an instance of AutomatedHighlightBlockManager.
   * @param {configModel} config - The configuration object.
   */
  constructor({
    feedUrl,
    blockDivSelector,
    preLoaderDivSelector,
  }: configModel) {
    this.feedUrl = feedUrl;
    this.blockDivSelector = blockDivSelector;
    this.preLoaderDivSelector = preLoaderDivSelector;

    this.init();
  }

  /**
   * Initializes the AutomatedHighlightBlockManager.
   */
  init(): void {
    document
      .querySelectorAll<HTMLElement>(this.blockDivSelector)
      .forEach((block: HTMLElement) => {
        const contentListNode = block.querySelector<HTMLElement>(
          ".content-list-automated"
        );
        const blockId = block.dataset.contentId;
        const pageId = block.dataset.pageId;

        if (blockId && contentListNode) {
          this.fetchData(blockId, pageId)
            .then((data) => {
              this.renderData(contentListNode, data);
              this._hidePreloader(contentListNode);
            })
            .catch(() => {
              this.showInfoText(contentListNode);
              this._hidePreloader(contentListNode);
            });
        }
      });
  }

  /**
   * Fetches data from the server.
   * @param {string} blockId - The block ID.
   * @param pageId
   * @returns {Promise<ResponseModel>} The response data.
   */
  async fetchData(blockId: string, pageId?: string): Promise<ResponseModel> {
    let url = `${this.feedUrl}?lang=${lang}&blockId=${blockId}`;
    if(pageId){
      url +=`&pageId=${pageId}`;
    }

    try {
      const response = await fetch(url);
      return await response.json();
    } catch (error) {
      console.log("Error", error);
      throw error;
    }
  }

  /**
   * Renders the data to the content list node.
   * @param {HTMLElement} contentListNode - The content list node.
   * @param {ResponseModel} data - The response data.
   */
  renderData(contentListNode: HTMLElement, data: ResponseModel) {
    if (data.Result && data.Total > 0) {
      contentListNode.innerHTML = handlebarsTemplate(data);
    } else {
      this.showInfoText(contentListNode);
    }
  }

  /**
   * Hides the preloader element.
   * @param {HTMLElement} contentListNode - The content list node.
   * @private
   */
  _hidePreloader(contentListNode: HTMLElement): void {
    if (!contentListNode) {
      return;
    }
    const parentElement = contentListNode.parentElement;
    if (!parentElement) {
      return;
    }
    const preloaderDiv = parentElement.querySelector(this.preLoaderDivSelector);
    if (!preloaderDiv) {
      return;
    }
    preloaderDiv.classList.add("hidden");
  }

  /**
   * Shows the info text.
   * @param {HTMLElement} blockDiv - The block div.
   */
  showInfoText(blockDiv: HTMLElement): void {
    const parentElement = blockDiv.parentElement;
    if (!parentElement) {
      return;
    }

    if (window.localization && window.localization.infoText) {
      const infoText = document.createElement("p");
      infoText.append(window.localization.infoText);
      parentElement.append(infoText);
    }
  }
}

/**
 * The instance of AutomatedHighlightBlockManager.
 * @type {AutomatedHighlightBlockManager}
 */
const _automatedHighlightBlockManager = new AutomatedHighlightBlockManager({
  feedUrl: AUTOMATED_HIGHLIGHT_BLOCK_API,
  blockDivSelector: ".automated-highlight-block",
  preLoaderDivSelector: ".preloader",
});
export default _automatedHighlightBlockManager;
export { AutomatedHighlightBlockManager };
