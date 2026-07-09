import BaseListingManager, { BaseListingManagerModel } from './base-listing-manager';
import handlebarsTemplate from "@handlebars/latest-events.hbs";
import { LATEST_EVENTS_MANAGER } from './helpers/apiEndpoints';

interface GenericFeedsBlockManagerConfigModel {
    baseListingManager: BaseListingManagerModel;
    feedUrl: string;
    sectionPlaceHolderSelector: string;
    itemsPlaceholderSelector: string;
}

class LatestEventsManager {
    latestEventsManager: BaseListingManagerModel;

    constructor({ baseListingManager, feedUrl, sectionPlaceHolderSelector, itemsPlaceholderSelector }: GenericFeedsBlockManagerConfigModel) {
        this.latestEventsManager = baseListingManager;
        this.latestEventsManager.feedUrl = feedUrl;
        this.latestEventsManager.sectionPlaceHolderSelector = sectionPlaceHolderSelector;
        this.latestEventsManager.itemsPlaceholderSelector = itemsPlaceholderSelector;
        this.latestEventsManager.compiledTemplate = handlebarsTemplate;
        this.latestEventsManager.getPostData = function (element) {
            return {
                lang: document.documentElement.lang,
            };
        };
        this.latestEventsManager.triggerAjax();
    }
}

const latestEventsManager = new LatestEventsManager({
    baseListingManager: new BaseListingManager(),
    feedUrl: LATEST_EVENTS_MANAGER,
    sectionPlaceHolderSelector: '.latest-events-placeholder',
    itemsPlaceholderSelector: '.content-list'
});

export default LatestEventsManager;
export { latestEventsManager };
