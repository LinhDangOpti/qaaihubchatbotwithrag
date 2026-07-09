import handlebarsTemplate from '@handlebars/related-podcast.hbs';
import BaseListingManager from './base-listing-manager';
import CommonUtils from './common-utils';


// Define the related podcast manager
const relatedPodcastManager = {
    init() {
        const manager = new BaseListingManager();
      
        // Set properties of the manager
        manager.feedUrl = "/api/getRelatedPodcast";
        manager.sectionPlaceHolderSelector = '.related-podcast';
        manager.itemsPlaceholderSelector = '.related-list';
        manager.compiledTemplate = handlebarsTemplate;
      
        // Override the getPostData function
        manager.getPostData = (element: HTMLElement) => {
            const contentId = element.dataset.contentid;
            const size = element.dataset.size;
            const userMarket = CommonUtils.getUserMarket();
      
            if (contentId) {
                return {
                    id: contentId,
                    userMarket: userMarket ? userMarket : '',
                    lang: document.documentElement.lang,
                    size: size
                };
            } else {
                return undefined;
            }
        };
      
        // Trigger the Ajax request
        manager.triggerAjax();
      
        return manager;
    }
};

relatedPodcastManager.init();

export default relatedPodcastManager;