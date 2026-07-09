import { globalizationUtil } from './globalization-util';
import BaseListingManager, { BaseListingManagerModel } from './base-listing-manager';
import handlebarsTemplate from "@handlebars/related-blogs.hbs";
import DataLayerService from './helpers/dataLayerService';
import { RELATED_BLOGS_MANAGER_API } from './helpers/apiEndpoints';

interface RelatedBlogsManagerConfigModel {
    sectionPlaceHolderSelector: string;
    itemsPlaceholderSelector: string;
    feedUrl: string;
}

class RelatedBlogsManager {
    sectionPlaceHolderSelector: string;
    itemsPlaceholderSelector: string;
    feedUrl: string;
    relatedContentManager: BaseListingManagerModel;

    constructor({
        sectionPlaceHolderSelector,
        itemsPlaceholderSelector,
        feedUrl
    }: RelatedBlogsManagerConfigModel) {
        this.sectionPlaceHolderSelector = sectionPlaceHolderSelector;
        this.itemsPlaceholderSelector = itemsPlaceholderSelector;
        this.feedUrl = feedUrl;
        this.relatedContentManager = new BaseListingManager();

        this.init();
    }

    init() {
        this.initRelatedContentManager();
    }

    initRelatedContentManager() {
        this.relatedContentManager.feedUrl = this.feedUrl;
        this.relatedContentManager.sectionPlaceHolderSelector = this.sectionPlaceHolderSelector;
        this.relatedContentManager.itemsPlaceholderSelector = this.itemsPlaceholderSelector;
        this.relatedContentManager.compiledTemplate = handlebarsTemplate;

        this.relatedContentManager.getPostData = this.getPostData.bind(this);
        this.relatedContentManager.renderDataCompleted = this.renderDataCompleted.bind(this);

        this.relatedContentManager.triggerAjax();
    }

    renderDataCompleted() {
        document.querySelector<HTMLElement>(this.relatedContentManager.itemsPlaceholderSelector)?.querySelectorAll('a').forEach((anchor) => {
            anchor.addEventListener('click', () => {
                DataLayerService.sendRelatedContentClick({
                    'relatedcontentName': anchor.title,
                    'relatedcontentURL': anchor.href,
                });
            });
        });
    }

    getPostData(element: HTMLElement) {
        const source = element.dataset.source;
        const contentId = element.dataset.contentid;
        const rootPageId = element.dataset.rootpageid;
        const size = element.dataset.size;
        const userMarket = globalizationUtil.getUserMarket();
        
        if (contentId) {
            return {
                currentPageId: contentId,
                rootNodeId: rootPageId,
                relatedContentSource: source,
                id: contentId,
                userMarket: userMarket ? userMarket : '',
                lang: document.documentElement.lang,
                size: size
            };
        } else {
            return undefined;
        }
    }
}

const relatedBlogsManager = new RelatedBlogsManager({
    sectionPlaceHolderSelector: '.related-blogs',
    itemsPlaceholderSelector: '.related-list',
    feedUrl: RELATED_BLOGS_MANAGER_API
});

export default RelatedBlogsManager;
export { relatedBlogsManager };