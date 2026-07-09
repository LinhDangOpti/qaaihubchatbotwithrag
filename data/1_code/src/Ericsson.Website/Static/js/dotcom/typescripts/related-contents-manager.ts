import { globalizationUtil } from './globalization-util';
import BaseListingManager, { BaseListingManagerModel } from './base-listing-manager';
import handlebarsTemplate from "@handlebars/related-contents.hbs";
import DataLayerService from './helpers/dataLayerService';
import { RELATED_CONTENTS_MANAGER } from './helpers/apiEndpoints';

interface RelatedContentsManagerConfigModel {
    sectionPlaceHolderSelector: string;
    itemsPlaceholderSelector: string;
    feedUrl: string;
}

class RelatedContentsManager {
    sectionPlaceHolderSelector: string;
    itemsPlaceholderSelector: string;
    feedUrl: string;
    relatedContentManager: BaseListingManagerModel;

    constructor({
        sectionPlaceHolderSelector,
        itemsPlaceholderSelector,
        feedUrl
    }: RelatedContentsManagerConfigModel) {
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

    getPostData(element: HTMLElement) {
        const source = element.dataset.source;
        const contentId = element.dataset.contentid;
        const contentTypeId = element.dataset.contenttypeid;
        const rootPageId = element.dataset.rootpageid;
        const size = element.dataset.size;
        const overrideAbstractType = element.dataset.overrideabstracttype;
        const userMarket = globalizationUtil.getUserMarket();
        
        if (contentId) {
            return {
                rootNodeId: rootPageId,
                relatedContentSource: source,
                currentPageId: contentId,
                currentTypeId: contentTypeId,
                userMarket: userMarket ? userMarket : '',
                lang: document.documentElement.lang,
                size: size,
                overrideAbstractType: overrideAbstractType
            };
        } else {
            return undefined;
        }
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
}

const relatedContentsManager = new RelatedContentsManager({
    sectionPlaceHolderSelector: '.related-contents',
    itemsPlaceholderSelector: '.related-list',
    feedUrl: RELATED_CONTENTS_MANAGER
});

export { relatedContentsManager };
export default RelatedContentsManager;