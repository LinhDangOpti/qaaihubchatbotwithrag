import { MARKET_LIST_API } from "./helpers/apiEndpoints";

interface MarketDetectionManagerModel {
    sessionKey: string;
    marketLangQuerystringAnchorsSelector: string;
    eventsListBlocksSelector: string;
    genericFeedsBlocksSelector: string;
    socialMediaFeedsBlocksSelector: string;
    listFeedsBlocksSelector: string;
    blogsBlocksSelector: string;
    apiEndpoint: string;
}

/**
 * Manages market detection and data population for the website.
 */
class MarketDetectionManager {
    sessionKey: string;
    marketLangQuerystringAnchors: NodeListOf<HTMLElement>;
    eventsListBlocks: NodeListOf<HTMLElement>;
    genericFeedsBlocks: NodeListOf<HTMLElement>;
    socialMediaFeedsBlocks: NodeListOf<HTMLElement>;
    listFeedsBlocks: NodeListOf<HTMLElement>;
    blogsBlocks: NodeListOf<HTMLElement>;
    apiEndpoint: string;

    constructor({
        sessionKey,
        marketLangQuerystringAnchorsSelector,
        eventsListBlocksSelector,
        genericFeedsBlocksSelector,
        socialMediaFeedsBlocksSelector,
        listFeedsBlocksSelector,
        blogsBlocksSelector,
        apiEndpoint
    }: MarketDetectionManagerModel) {
        this.sessionKey = sessionKey;
        this.marketLangQuerystringAnchors = document.querySelectorAll<HTMLElement>(marketLangQuerystringAnchorsSelector);
        this.eventsListBlocks = document.querySelectorAll<HTMLElement>(eventsListBlocksSelector);
        this.genericFeedsBlocks = document.querySelectorAll<HTMLElement>(genericFeedsBlocksSelector);
        this.socialMediaFeedsBlocks = document.querySelectorAll<HTMLElement>(socialMediaFeedsBlocksSelector);
        this.listFeedsBlocks = document.querySelectorAll<HTMLElement>(listFeedsBlocksSelector);
        this.blogsBlocks = document.querySelectorAll<HTMLElement>(blogsBlocksSelector);
        this.apiEndpoint = apiEndpoint;
    }

    
    /**
     * Runs the market detection manager.
     * If the session data exists, it sets the session data, sets the meta, and loads the glitch.
     * If the session data does not exist, it populates the data.
     */
    run() {
        if (window[this.sessionKey] === undefined) {
            const sData = this.isSessionDataExists();

            if (sData.status) {
                window[this.sessionKey] = sData.data;

                this.setMeta();

                this.loadGlitch();
            }
            else {
                this.populateData();
            }
        }
        else {
            this.setMeta();
            this.loadGlitch();
        }
    }

    /**
     * Checks if session data exists in the window session storage.
     * @returns An object containing the status and data of the session.
     */
    isSessionDataExists() {
        const sData = { status: false, data: {} };

        if (window.sessionStorage !== undefined) {
            const cachedData = window.sessionStorage.getItem(this.sessionKey);

            if (cachedData !== null) {
                sData.status = true;
                sData.data = JSON.parse(cachedData);
            }
        }

        return sData;
    }

    /**
     * Populates the data by fetching it from the API endpoint.
     */
    populateData() {
        fetch(this.apiEndpoint)
            .then((response) => response.json())
            .then((marketListData) => {
                this.store(marketListData);

                window[this.sessionKey] = marketListData;

                this.setMeta();
                this.loadGlitch();
            })
            .catch((error) => {
                console.error('Error:', error);
            });
    }

    /**
     * Sets the meta tags for market and language based on the current URL path.
     */
    setMeta() {
        const marketListData = window[this.sessionKey];
        const mainUrl = window.location.href;
        const hostString = window.location.host + '/';
        const lclPath = mainUrl.substring(mainUrl.indexOf(hostString) + (hostString).length);
        const lclPathArray = lclPath.split('/');

        // create meta tags
        const marketMetaTag = document.createElement('meta');
        marketMetaTag.setAttribute('name', 'js:market');
        marketMetaTag.setAttribute('content', 'global');

        const langMetaTag = document.createElement('meta');
        langMetaTag.setAttribute('name', 'js:lang');
        langMetaTag.setAttribute('content', 'en');

        document.head.prepend(marketMetaTag);
        document.head.prepend(langMetaTag);

        if (lclPathArray[0] !== 'en') {
            let i = 0;
            let found = false;

            while (!found && i < marketListData.length) {
                if (marketListData[i]["UrlPrefix"] === lclPathArray[0]) {
                    marketMetaTag.setAttribute('content', lclPathArray[0]);
                    langMetaTag.setAttribute('content', lclPathArray[1]);
                    found = true;
                }

                i++;
            }

            if (!found) {
                marketMetaTag.setAttribute('content', "");
                langMetaTag.setAttribute('content', "");
            }
        }
    }

    /**
     * Stores the provided data in the session storage.
     * @param {any} data - The data to be stored.
     */
    store(data) {
        if (window.sessionStorage !== undefined) {
            window.sessionStorage.setItem(this.sessionKey, JSON.stringify(data));
        }
    }

    /**
     * Loads the glitch by updating the href attribute of marketLangQuerystringAnchors
     * with the market and lang query parameters.
     */
    loadGlitch() {
        const lang = document.querySelector<HTMLElement>('meta[name="js:lang"]')?.getAttribute('content');
        const market = document.querySelector<HTMLElement>('meta[name="js:market"]')?.getAttribute('content');

        this.marketLangQuerystringAnchors.forEach((marketLangQuerystringAnchor) => {
            const href = marketLangQuerystringAnchor.getAttribute('href');
            const queryStr = "?Market=" + market + "&Lang=" + lang;

            marketLangQuerystringAnchor.setAttribute('href', href + queryStr);
            marketLangQuerystringAnchor.classList.add('load-glitch');
        });
    }

    /**
     * Initializes the market detection manager.
     * If any of the required properties have values, it runs the `run` method.
     */
    init() {
        if (
            this.marketLangQuerystringAnchors.length > 0 || this.eventsListBlocks.length > 0
            || this.genericFeedsBlocks.length > 0 || this.socialMediaFeedsBlocks.length > 0
            || this.listFeedsBlocks.length > 0 || this.blogsBlocks.length > 0
        ) {
            this.run();
        }
    }
}

/**
 * Manages market detection functionality.
 */
const marketDetectionManager = new MarketDetectionManager({
    sessionKey: "MarketList",
    marketLangQuerystringAnchorsSelector: "a.js-market-lang-querystring[href]",
    eventsListBlocksSelector: ".eventslistblock",
    genericFeedsBlocksSelector: ".genericfeedsblock",
    socialMediaFeedsBlocksSelector: ".social-network-wrap",
    listFeedsBlocksSelector: ".listblock",
    blogsBlocksSelector: ".blogsblock",
    apiEndpoint: MARKET_LIST_API
});

marketDetectionManager.init();

export default MarketDetectionManager;

export { marketDetectionManager }
