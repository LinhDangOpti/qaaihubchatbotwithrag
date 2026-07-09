
import BasePortalFeedManager from "./base-portal-feed-manager";
import handlebarsTemplate from "@handlebars/businessportal/notificationsfeed.hbs";
import { PORTAL_NOTIFICATIONS_FEED_MANAGER_API } from "./helpers/apiEndpoints";

interface PortalNotificationsFeedManagerConfigModel {
    feedDataSelector: string;
    notificationsFeed: string;
}

class PortalNotificationsFeedManager {
    feedDataSelector: string;
    notificationsFeed: string;
    
    constructor({
        feedDataSelector,
        notificationsFeed
    }: PortalNotificationsFeedManagerConfigModel) {
        this.feedDataSelector = feedDataSelector;
        this.notificationsFeed = notificationsFeed;

        this.init();
    }

    init() {
        this.loadAndRenderData();
    }

    loadAndRenderData() {
        const notificationsFeedManager = new BasePortalFeedManager();

        notificationsFeedManager.compiledTemplate = handlebarsTemplate;
        notificationsFeedManager.feedUrl = PORTAL_NOTIFICATIONS_FEED_MANAGER_API;
        notificationsFeedManager.contentAreaSelector = this.feedDataSelector;
        notificationsFeedManager.selfAreaSelector = this.notificationsFeed;

        notificationsFeedManager.triggerAjax();
    }
}

const portalNotificationsFeedManager = new PortalNotificationsFeedManager({
    feedDataSelector: ".feed-data",
    notificationsFeed: ".notifications-feed"
});

export default PortalNotificationsFeedManager;
export { portalNotificationsFeedManager };
