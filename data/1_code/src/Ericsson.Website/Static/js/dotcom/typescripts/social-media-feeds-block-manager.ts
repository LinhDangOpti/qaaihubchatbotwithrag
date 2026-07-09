import { GET_SOCIAL_MEDIA_FEEDS } from "./helpers/apiEndpoints";
import handlebarsTemplate from "@handlebars/socialmediafeeds-inlist.hbs";

interface SocialMediaFeedsBlockManagerConfigModel {
    feedUrl: string;
    blockDivSelector: string;
    preLoaderDivSelector: string;
    uiPath: string
}

interface ResponseModel {
    Result?: boolean;
    SocialMediaFeeds: string[];
}

class SocialMediaFeedsBlockManager {
    feedUrl: string;
    blockDivSelector: string;
    preLoaderDivSelector: string;
    uiPath: string
    events: string[];

    /**
     * Initializes a new instance of the SocialMediaFeedsBlockManager class.
     *
     * @param {SocialMediaFeedsBlockManagerConfigModel} config - Configuration object for the SocialMediaFeedsBlockManager.
     * @param {string} config.feedUrl - The URL of the feed.
     * @param {string} config.blockDivSelector - The CSS selector for the block div where the social media feeds are rendered.
     * @param {string} config.preLoaderDivSelector - The CSS selector for the preloader div.
     * @param {string} config.uiPath - The base path for the UI.
     */
    constructor({
        feedUrl,
        blockDivSelector,
        preLoaderDivSelector,
        uiPath
    }: SocialMediaFeedsBlockManagerConfigModel) {
        this.feedUrl = feedUrl;
        this.blockDivSelector = blockDivSelector;
        this.preLoaderDivSelector = preLoaderDivSelector;
        this.uiPath = uiPath;
        this.events = [];

        this.init();
    }

    /**
     * Initializes the SocialMediaFeedsBlockManager.
     * Fetches data from the server and renders it to the content list node.
     */
    init() {
        this.fetchAndRenderBlogData();
    }

    async fetchAndRenderBlogData() {
        document.querySelectorAll<HTMLElement>(this.blockDivSelector).forEach(async (el) => {
            const blockDiv = el.querySelector<HTMLElement>(".social-media-feeds-list");  

            try {
                const data = await this.fetchBlogData(el);
                this.renderBlogData(data, blockDiv);
            } catch (error) {
                
                blockDiv && this.handelBlogError(error, blockDiv);
            }
        });
    }

    /**
     * Renders the blog data to the content list node.
     * @param {ResponseModel | undefined} data - The response data from the server.
     * @param {HTMLElement | null} blockDiv - The block div where the social media feeds are rendered.
     * @returns {void}
     */
    renderBlogData(data: ResponseModel | undefined, blockDiv: HTMLElement | null) {
        // Append new data
        if (data?.Result && data?.SocialMediaFeeds.length > 0) {
            blockDiv && (blockDiv.innerHTML = handlebarsTemplate(data));
        } else {
            this.showInfoText(blockDiv);
        }

        // Hide preloader div
        const preloaderDiv = blockDiv?.parentElement?.querySelector<HTMLElement>(this.preLoaderDivSelector);
        preloaderDiv?.classList.add("hidden");
    }

    /**
     * Fetches blog data from the server.
     * @param {HTMLElement} el - The block element.
     * @returns {Promise<ResponseModel | undefined>} The response data from the server.
     * @async
     */
    async fetchBlogData(el: HTMLElement) {                  
        const blockId = el.dataset.blockid;

        if (blockId) {
            const response = await fetch(`${this.feedUrl}?lang=${document.documentElement.lang}&blockId=${blockId}`);
            const json: ResponseModel = await response.json();

            return json;
        }
    }

    /**
     * Handles the error for fetching the blog data.
     * Shows the info text, and hides the preloader div.
     * @param {Error} error - The error object.
     * @param {HTMLElement | null} blockDiv - The block div where the social media feeds are rendered.
     * @returns {void}
     */
    handelBlogError(error, blockDiv?: HTMLElement | null) {
        this.showInfoText(blockDiv);

        // Hide preloader div
        const preloaderDiv = blockDiv?.parentElement?.querySelector<HTMLElement>(this.preLoaderDivSelector);
        preloaderDiv?.classList.add("hidden");
    }

    /**
     * Shows the info text.
     * @param {HTMLElement | null} blockDiv - The block div where the social media feeds are rendered.
     * @returns {void}
     */
    showInfoText(blockDiv?: HTMLElement | null) {
        const parentElement = blockDiv?.parentElement;

        if (!parentElement) {
            return;
        }

        if (window.localization && window.localization.infoText){
            const infoText = document.createElement("p");

            infoText.append(window.localization.infoText);
            parentElement.append(infoText);
        }
    }
}

const socialMediaFeedsBlockManager = new SocialMediaFeedsBlockManager({
    feedUrl: GET_SOCIAL_MEDIA_FEEDS,
    blockDivSelector: '.social-network-wrap',
    preLoaderDivSelector: '.preloader',
    uiPath: window["uibasepath"],
});

export { socialMediaFeedsBlockManager };
export default SocialMediaFeedsBlockManager;
