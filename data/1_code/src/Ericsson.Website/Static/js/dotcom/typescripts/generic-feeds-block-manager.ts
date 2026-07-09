import handlebarsTemplate from "@handlebars/generic-feeds-block.hbs";
import BaseListingManager, { BaseListingManagerModel } from './base-listing-manager';
import { GENERIC_FEEDS_BLOCK_MANAGER_API } from "./helpers/apiEndpoints";

interface GenericFeedsBlockManagerConfigModel {
  feedUrl: string;
  sectionPlaceHolderSelector: string;
  itemsPlaceholderSelector: string;
  compiledTemplate: typeof handlebarsTemplate;
  canShowInfoText: boolean;
  baseListingManager: BaseListingManagerModel;
}

class GenericFeedsBlockManager {
  baseListingManager: BaseListingManagerModel;

  constructor({
    feedUrl,
    sectionPlaceHolderSelector,
    itemsPlaceholderSelector,
    compiledTemplate,
    canShowInfoText,
    baseListingManager
  }: GenericFeedsBlockManagerConfigModel) {
    this.baseListingManager = baseListingManager;
    this.baseListingManager.feedUrl = feedUrl;
    this.baseListingManager.sectionPlaceHolderSelector = sectionPlaceHolderSelector;
    this.baseListingManager.itemsPlaceholderSelector = itemsPlaceholderSelector;
    this.baseListingManager.compiledTemplate = compiledTemplate;
    this.baseListingManager.canShowInfoText = canShowInfoText;
    this.baseListingManager.getPostData = function (element: HTMLElement) {
      const blockId = element?.dataset.contentId
      const pageId = element?.dataset.pageId;
      if (blockId) {
        return {
          lang: document.documentElement.lang,
          blockId: blockId,
          pageId
        };
      } else {
        return undefined;
      }
    };

    this.baseListingManager.triggerAjax();
  }
}

const genericFeedsBlockManager = new GenericFeedsBlockManager({
  feedUrl: GENERIC_FEEDS_BLOCK_MANAGER_API,
  sectionPlaceHolderSelector: '.generic-feeds-block',
  itemsPlaceholderSelector: '.content-list',
  compiledTemplate: handlebarsTemplate,
  canShowInfoText: true,
  baseListingManager: new BaseListingManager()
});

export { genericFeedsBlockManager };
export default GenericFeedsBlockManager;
