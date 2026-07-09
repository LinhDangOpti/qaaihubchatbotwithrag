import DataLayerService from "./dataLayerService";

/**
 * The `BlockTrackingService` class provides methods for tracking click events on block elements.
 */
class BlockTrackingService {

  /**
   * Sends a click event.
   * @param {HTMLElement|null} block - The block element.
   * @param {string} [href] - The URL of the block.
   * @returns {void}
   */
  static sendClickEvent(block?: HTMLElement | null, href?: string): void {
    if (!block) {
      return;
    }
    
    const url = href && new URL(href, location.origin);

    const blockId = block.dataset.contentId;
    const blockName = block.dataset.contentName;

    if (blockId && blockName) {
      DataLayerService.sendBlockTrackingEvent({
        blockId: blockId,
        blockName: blockName,
        targetURL: url?.toString() || ""
      });
    }
  }
}

export default BlockTrackingService;