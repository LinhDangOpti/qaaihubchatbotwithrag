import { SEARCH_CONTENT_API } from "./helpers/apiEndpoints";
import { htmlEncode } from "./helpers/htmlEncode";
import { paginator } from './paginator';
import { globalizationUtil } from './globalization-util';
import { StateModel } from "./listing-page-extension";
import DataLayerService from "./helpers/dataLayerService";
import { loading } from './loading';
import handlebarsTemplate from "@handlebars/search-hit-inlist.hbs";

interface SearchManagerConfigModel {
    feedUrl: string;
    outPlaceholderSelector: string;
    itemsPlaceholderSelector: string;
    searchTextSelector: string;
    searchButtonSelector: string;
    querySelector: string;
    uiPath: string;
    overlaySelector: string;
    totalResultLabelSelector: string;
}

interface ResponseModel {
    Result?: boolean;
    SearchResult?: {
        Hits?: any[];
        TotalHits?: number | string;
        languageAvailable?: string;
        Request?: {
            Query?: string
        };
    };
}

class SearchManager {
    initIndex: number;
    jumpToPage: number | string;
    feedUrl: string;
    outPlaceholderSelector: string;
    itemsPlaceholderSelector: string;
    searchTextSelector: string;
    searchButtonSelector: string;
    querySelector: string;
    uiPath: string;
    overlaySelector: string;
    totalResultLabelSelector: string;
    pageSize?: string;
    totalResultString?: string;
    emptyResultMessage?: string;
    emptyQueryMessage?: string;

    /**
     * Initializes a new instance of the SearchManager class.
     *
     * @param {SearchManagerConfigModel} config - Configuration object for the SearchManager.
     * @param {string} config.feedUrl - The URL of the feed to search.
     * @param {string} config.outPlaceholderSelector - The CSS selector for the outer placeholder element where results are displayed.
     * @param {string} config.itemsPlaceholderSelector - The CSS selector for the items placeholder element within the results.
     * @param {string} config.searchTextSelector - The CSS selector for the search text input field.
     * @param {string} config.searchButtonSelector - The CSS selector for the search button.
     * @param {string} config.querySelector - The CSS selector for the hidden query input field.
     * @param {string} config.uiPath - The base path for the UI.
     * @param {string} config.overlaySelector - The CSS selector for the overlay element.
     * @param {string} config.totalResultLabelSelector - The CSS selector for the element displaying the total number of search results.
     */
    constructor({
        feedUrl,
        outPlaceholderSelector,
        itemsPlaceholderSelector,
        searchTextSelector,
        searchButtonSelector,
        querySelector,
        uiPath,
        overlaySelector,
        totalResultLabelSelector
    }: SearchManagerConfigModel) {
        this.initIndex = 1;
        this.jumpToPage = this.initIndex;
        this.feedUrl = feedUrl;
        this.outPlaceholderSelector = outPlaceholderSelector;
        this.itemsPlaceholderSelector = itemsPlaceholderSelector;
        this.searchTextSelector = searchTextSelector;
        this.searchButtonSelector = searchButtonSelector;
        this.querySelector = querySelector;
        this.uiPath = uiPath;
        this.overlaySelector = overlaySelector;
        this.totalResultLabelSelector = totalResultLabelSelector;
        this.pageSize = document.querySelector<HTMLElement>(this.outPlaceholderSelector)?.dataset.pageSize;

        this.init();
    }
    
    /**
     * Initializes the SearchManager.
     * Registers listeners for the search form, initializes the filters based on the current URL, initializes the pager, and fires a search GTM event if accessed directly via a link.
     */
    init() {
        this.registerListeners();
        this.initializeFilters(location.href);
        this.initPager();
        this.fireSearchGTMWhenAccessLinkDirectly();
    }
    
    /**
     * Initializes filters by parsing the query string from the URL and updating the search text field and page number accordingly.
     *
     * @param {string} url - The URL to parse the query string from.
     */
    initializeFilters(url) {
        const qryStr = url.split('?')[1];
        const qryObj = this.getQueryObject(qryStr);
        const searchText = document.querySelector<HTMLInputElement>(this.searchTextSelector);
        const searchTextPrev = document.querySelector<HTMLInputElement>(this.querySelector);

        // fill-in query text
        if (qryObj && qryObj.q) {
            searchText && (searchText.value = `${qryObj.q || ''}`);
            searchTextPrev && (searchTextPrev.value = `${qryObj.q || ''}`);
        }

        const pgIdx = qryObj && Array.isArray(qryObj.page) && qryObj.page ? parseInt(qryObj.page.slice(0, 1).shift() || '1') : this.initIndex;
        
        this.jumpToPage = pgIdx;
    }
    
    /**
     * Parses a query string into an object where each key corresponds to a query parameter name
     * and its value is either a string or an array of strings if multiple values are provided.
     *
     * @param {string} qryStr - The query string to parse.
     * @returns {{ [key: string]: string | string[] } | null} - An object representing the parsed query parameters,
     * or null if the query string is empty.
     */
    getQueryObject(qryStr: string): { [key: string]: string | string[] } | null {
        if (!qryStr) return null;

        const nvPairs = qryStr.replace(/(^\?)/ig, '').split('&').map(function (p) {
            return p.split('=');
        });

        return nvPairs.reduce(function (obj, pair) {
            const sVal = decodeURIComponent(pair[1]);
            const newObj = {};

            newObj[pair[0]] = sVal ? sVal.split(',') : [];

            return {
                ...obj,
                ...newObj
            };
        }, {});
    }
    
    /**
     * Initializes the pager by fetching and rendering the blog data.
     * It is called when the SearchManager is initialized.
     */
    async initPager() {
        await this.fetchAndRenderBlogData();
    }

    /**
     * Fires a search GTM event if the page was accessed directly via a link and there is a query string.
     * This is necessary for tracking searches that are done by pasting a link into the browser.
     */
    fireSearchGTMWhenAccessLinkDirectly() {
        const data = this.getData();

        if (data.q) {
            this.fireSearchGTM();
        }
    }

    /**
     * Registers event listeners for various elements like search button, search text box, and pagination anchors.
     * It is called when the SearchManager is initialized.
     */
    registerListeners() {
        // Attach event to search button & search text box
        document.querySelectorAll<HTMLElement>(this.searchButtonSelector).forEach((element) => {
            element.addEventListener('click', () => {
                this.triggerSearchBox();
            });
        });

        document.querySelectorAll<HTMLElement>(this.searchTextSelector).forEach((element) => {
            element.addEventListener('keypress', (event: KeyboardEvent) => {
                const keycode = event.keyCode ? event.keyCode : (event.which || event.code);

                if (keycode === 13 || keycode === 'Enter') {
                    this.triggerSearchBox();
                }
            });
        });

        // Prevent paging <a> tag from redirect on JavaScript enabled browser
        document.querySelectorAll<HTMLElement>(".pagination .paging-anchor").forEach((element) => {
            element.addEventListener('click', (event) => {
                const target = event.target as HTMLElement;

                if (target.tagName.toLocaleLowerCase() === "span") {
                    event.preventDefault();
                }
            });
        });
    }

    /**
     * Triggers a search operation if the current query differs from the previous one.
     * 
     * @async
     * This function compares the current search text with the previously stored query.
     * If they differ, it updates the query, resets the pagination, modifies the browser state,
     * fetches and renders new blog data, and fires a search GTM event.
     */
    async triggerSearchBox() {
        const searchTextPrev = document.querySelector<HTMLInputElement>(this.querySelector);
        const prevQuery = searchTextPrev?.value.trim() || '';
        const searchText = document.querySelector<HTMLInputElement>(this.searchTextSelector);
        const query = searchText?.value.trim() || '';

        searchText && (searchText.value = query);

        if (prevQuery !== query) {
            searchTextPrev && (searchTextPrev.value = query);

            this.jumpToPage = this.initIndex;

            this.replaceState();

            await this.fetchAndRenderBlogData();

            this.fireSearchGTM();
        }
    }

    /**
     * Fetches and renders blog data.
     * 
     * This asynchronous function adds a loading state, retrieves blog data for each 
     * element matching the `outPlaceholderSelector`, renders the data in the element, 
     * and subsequently removes the loading state. If an error occurs during the fetching 
     * process, it handles the error and removes the loading state.
     */
    async fetchAndRenderBlogData() {
        try {
            this.addLoading();
      
            document.querySelectorAll<HTMLElement>(this.outPlaceholderSelector).forEach(async (el) => {
              const data = await this.fetchBlogData();
              this.renderBlogData(data, el);
              this.removeLoading();
            });
        } catch (error) {
            this.handelBlogError(error);
            this.removeLoading();
        }
    }

    /**
     * Renders the blog data into the specified content area. Clears existing content, 
     * appends new data if available, or displays appropriate messages if no data is 
     * available.
     *
     * @param {ResponseModel} data - The blog data to render, including search results and metadata.
     * @param {HTMLElement} contentArea - The DOM element where the blog data should be rendered.
     */
    renderBlogData(data: ResponseModel, contentArea: HTMLElement) {
        this.totalResultString = contentArea.dataset.resultFor;
        this.emptyResultMessage = contentArea.dataset.emptyMessage;
        this.emptyQueryMessage = contentArea.dataset.emptyQueryMessage;

        const itemsPlaceholder = contentArea.querySelectorAll<HTMLElement>(this.itemsPlaceholderSelector);
        const totalResultLabel = contentArea.querySelectorAll<HTMLElement>(this.totalResultLabelSelector);

        // Clear all data in the placeholder
        itemsPlaceholder.forEach(el => el.innerHTML = '');

        // Append new data
        if (data.Result && data?.SearchResult?.Hits?.length) {
            // Set the available language message
            const availableLanguageMessage = document.querySelector<HTMLElement>(this.outPlaceholderSelector)?.dataset.availableLanguageMessage;
            data.SearchResult = {
                ...data.SearchResult,
                languageAvailable: availableLanguageMessage
            };

            itemsPlaceholder.forEach(el => el.innerHTML = handlebarsTemplate(data.SearchResult));
            totalResultLabel.forEach(el => el.innerHTML = `${data.SearchResult?.TotalHits || 0} ${this.totalResultString || ''} <b>${htmlEncode(data.SearchResult?.Request?.Query || '')}</b>`);

            // render pagination
            const pCount = Math.ceil(parseInt(`${data.SearchResult.TotalHits || 0}`) / parseInt(`${this.pageSize}`));
            
            paginator.renderPages(parseInt(`${this.jumpToPage}`), pCount, parseInt(`${data.SearchResult.TotalHits || 0}`), this.pagerChangeHandler.bind(this));
        } else {
            if (data.SearchResult?.Request?.Query != undefined && data.SearchResult.Request.Query != '') {
                totalResultLabel.forEach(el => el.innerHTML = `${data.SearchResult?.TotalHits || 0} ${this.totalResultString || ''} <b>${htmlEncode(data.SearchResult?.Request?.Query || '')}</b>`);
                itemsPlaceholder.forEach(el => el.innerHTML = `${this.emptyResultMessage || ''}`);
            }
            else {
                itemsPlaceholder.forEach(el => el.innerHTML = '');
                totalResultLabel.forEach(el => el.innerHTML = `${this.emptyQueryMessage || ''}`);
            }
            
            // render pagination
            paginator.renderPages(0, 0, 0);
        }
    }

    /**
     * Handles the change of the pager. Fetches and renders search data, replaces the state, and scrolls to the top or to a scroll anchor.
     *
     * @param {number|string} p - The page number.
     * @async
     */
    async pagerChangeHandler(p: number | string) {
        this.jumpToPage = parseInt(`${p}`);

        await this.fetchAndRenderBlogData();

        this.replaceState();
        
        // scroll to a scroll anchor or to top if no anchor defined
        if(!paginator.keepFocus) {
            const anchorSelector = document.querySelector(this.outPlaceholderSelector)?.getAttribute('data-scrollanchor');
            const anchorElement = anchorSelector && document.querySelector<HTMLElement>(anchorSelector);
            const pos = anchorElement ? anchorElement.offsetTop : 0;
    
            window.scrollTo({ top: pos, behavior: 'smooth' });
        }
    }

    /**
     * Handles blog errors by logging the error details to the console.
     * 
     * @param {any} error - The error object that contains details about the error.
     */
    handelBlogError(error) {
        console.log('Error: ' + JSON.stringify(error));
    }

    async fetchBlogData() {
        const data = this.getData();

        const response = await fetch(`${this.feedUrl}?searchPageId=${data.searchPageId}&lang=${data.lang}&query=${data.q}&page=${data.page}`);
        const json: ResponseModel = await response.json();

        return json;
    }

    /**
     * Shows a loading indicator.
     */
    addLoading() {
        loading.show();
    }

    /**
     * Removes the loading indicator after a short delay.
     * 
     * This function schedules the hiding of the loading overlay with a 300ms delay
     * to ensure a smooth transition. It uses the `loading.hide()` method to perform
     * the actual hiding of the loading element.
     */
    removeLoading() {
        setTimeout(() => {
            loading.hide();
        }, 300);
    }

    /**
     * Fires a search GTM event if the page was accessed directly via a link.
     * 
     * This function retrieves the current data, and sends an internal search event
     * to the DataLayerService with the current data. It is called after the page
     * has been loaded, and after the user has interacted with the search form.
     */
    fireSearchGTM() {
        let data = this.getData();

        DataLayerService.sendInternalSearchEvent({
            'searchPage': data.searchPageName,
            'searchTerm': data.q
        });
    }

    /**
     * Replaces the current state with a new state based on the current data.
     *
     * This function removes the searchPageId, lang, and page (if it is 1) properties from the current data.
     * It then builds a query string from the remaining properties and replaces the current state with a new
     * state with the query string and the current document title.
     */
    replaceState() {
        let obj = this.getData();

        // remove the "empty" property
        obj = globalizationUtil.deleteNullOrEmptyObjectAttribute(obj) as StateModel;

        if (obj.hasOwnProperty('searchPageId')) delete obj["searchPageId"];
        if (obj.hasOwnProperty('lang')) delete obj["lang"];
        if (obj.hasOwnProperty('page') && obj.page && obj.page <= 1) delete obj["page"];

        // build query from the valued filters
        const encodedEntries = Object.entries(obj).map(([key, value]) => {
            return [key, encodeURIComponent(value)];
        });
        let query = new URLSearchParams(encodedEntries).toString();
        query = query ? '?' + query : location.pathname;

        //console.log('query: ' + query);            
        history.replaceState(null, document.title, decodeURIComponent(query));
    }

    /**
     * Retrieves the current data based on the state of the search manager.
     * 
     * This function retrieves the current query from the hidden query input field, the search page id, search page name, and the current
     * language from the document element. It also retrieves the current page number from the jumpToPage property. It then returns an object
     * with the properties searchPageId, searchPageName, lang, q, and page, which can be used to build a query string and replace the current
     * state.
     * 
     * @returns {StateModel} - An object with the properties searchPageId, searchPageName, lang, q, and page.
     */
    getData(): StateModel {
        const query = document.querySelector<HTMLInputElement>(this.querySelector)?.value;
        const searchPageId = document.querySelector<HTMLElement>(this.outPlaceholderSelector)?.dataset.pageId;
        const searchPageName = document.querySelector<HTMLElement>(this.outPlaceholderSelector)?.dataset.pageName;

        return {
            searchPageId: searchPageId,
            searchPageName: searchPageName,
            lang: document.documentElement.lang || '',
            q: query,
            page: parseInt(`${this.jumpToPage}`)
        };
    }
}

const searchManager = new SearchManager({
    feedUrl: SEARCH_CONTENT_API,
    outPlaceholderSelector: '.search-page-content',
    itemsPlaceholderSelector: '.search-results',
    searchTextSelector: '#search-textfield',
    searchButtonSelector: '#search-submitbutton',
    querySelector: "#hidQuery",
    uiPath: window['uibasepath'],
    overlaySelector: ".search-page-content",
    totalResultLabelSelector: ".search-total-results",
});

export default SearchManager;
export { searchManager };
