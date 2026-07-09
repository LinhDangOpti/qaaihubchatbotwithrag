import { globalizationUtil } from './globalization-util';
import handlebarsTemplate from "@handlebars/blogpost-inlist.hbs";
import Select from "@eds-modules/select";
import { StateModel, listingPageExtension } from "./listing-page-extension";
import DataLayerService from './helpers/dataLayerService';
import { paginator } from './paginator';
import { BLOG_MANAGER_FEED_API } from './helpers/apiEndpoints';
import { loading } from './loading';

import { ApiDataResponse } from './models/api-response';
type Contributors = {
    id: string;
    name: string;
}
interface FilteredBlogsManagerConfigModel {
    initIndex: number | string;
    jumpToPage: number | string;
    clickClearFilter: boolean;
    categoryDropDown?: Select | null;
    locationDropdown?: Select | null;
    authorDropDown?: Select | null;
    searchTextSelector: string;
    querySelector: string;
    baseRSSUrl: string;
    rssLinkSelector: string;
    outPlaceholderSelector: string;
    clearFiltersMobileSelector: string;
    clearFiltersSelector: string;
    applyFiltersSelector: string;
    applyFiltersMobileSelector: string;
    searchButtonSelector: string;
    pageSize: number | string;
    feedUrl: string;
    itemsPlaceholderSelector: string;
}

interface responseModel {
    Result?: boolean;
    Data: string[];
    Total: number | string;
}

class FilteredBlogsManager {
    initIndex: number | string;
    jumpToPage: number | string;
    clickClearFilter: boolean;
    categoryDropDown?: Select | null;
    locationDropdown?: Select | null;
    authorDropDown?: Select | null;
    searchTextSelector: string;
    querySelector: string;
    isNotOnPageLoad?: boolean;
    baseRSSUrl: string;
    rssLinkSelector: string;
    outPlaceholderSelector: string;
    clearFiltersMobileSelector: string;
    clearFiltersSelector: string;
    applyFiltersSelector: string;
    clickApplyFilter?: boolean;
    applyFiltersMobileSelector: string;
    searchButtonSelector: string;
    emptyResultMessage?: string;
    pageSize: number | string;
    feedUrl: string;
    itemsPlaceholderSelector: string;

    /**
     * Creates a new instance of the FilteredBlogsManager.
     * 
     * @param {FilteredBlogsManagerConfigModel} config - Configuration object for the FilteredBlogsManager.
     * @param {number} config.initIndex - Initial index for the blog manager.
     * @param {Function} config.jumpToPage - Function to jump to a specific page.
     * @param {Function} config.clickClearFilter - Function to clear filters.
     * @param {HTMLElement} config.categoryDropDown - Dropdown element for blog categories.
     * @param {HTMLElement} config.locationDropdown - Dropdown element for blog locations.
     * @param {HTMLElement} config.authorDropDown - Dropdown element for blog authors.
     * @param {HTMLElement} config.searchTextSelector - Element for blog search text.
     * @param {HTMLElement} config.querySelector - Element for blog query.
     * @param {string} config.baseRSSUrl - Base URL for the RSS feed.
     * @param {HTMLElement} config.rssLinkSelector - Element for the RSS link.
     * @param {HTMLElement} config.outPlaceholderSelector - Placeholder element for the output.
     * @param {HTMLElement} config.clearFiltersMobileSelector - Element to clear filters on mobile.
     * @param {HTMLElement} config.clearFiltersSelector - Element to clear filters.
     * @param {HTMLElement} config.applyFiltersSelector - Element to apply filters.
     * @param {HTMLElement} config.applyFiltersMobileSelector - Element to apply filters on mobile.
     * @param {HTMLElement} config.searchButtonSelector - Element for the search button.
     * @param {HTMLElement} config.keyNavSelectCat - Element for category selection via keyboard navigation.
     * @param {HTMLElement} config.keyNavSelectLocation - Element for location selection via keyboard navigation.
     * @param {HTMLElement} config.keyNavSelectAuthor - Element for author selection via keyboard navigation.
     * @param {number} config.pageSize - Size of a page for pagination.
     * @param {string} config.feedUrl - URL for the feed.
     * @param {HTMLElement} config.itemsPlaceholderSelector - Placeholder element for the items.
     */
    constructor({
        initIndex,
        jumpToPage,
        clickClearFilter,
        categoryDropDown,
        locationDropdown,
        authorDropDown,
        searchTextSelector,
        querySelector,
        baseRSSUrl,
        rssLinkSelector,
        outPlaceholderSelector,
        clearFiltersMobileSelector,
        clearFiltersSelector,
        applyFiltersSelector,
        applyFiltersMobileSelector,
        searchButtonSelector,
        pageSize,
        feedUrl,
        itemsPlaceholderSelector
    }: FilteredBlogsManagerConfigModel) {
        this.initIndex = initIndex;
        this.jumpToPage = jumpToPage;
        this.clickClearFilter = clickClearFilter;
        this.categoryDropDown = categoryDropDown;
        this.locationDropdown = locationDropdown;
        this.authorDropDown = authorDropDown;
        this.searchTextSelector = searchTextSelector;
        this.querySelector = querySelector;
        this.baseRSSUrl = baseRSSUrl;
        this.rssLinkSelector = rssLinkSelector;
        this.outPlaceholderSelector = outPlaceholderSelector;
        this.clearFiltersMobileSelector = clearFiltersMobileSelector;
        this.clearFiltersSelector = clearFiltersSelector;
        this.applyFiltersSelector = applyFiltersSelector;
        this.applyFiltersMobileSelector = applyFiltersMobileSelector;
        this.searchButtonSelector = searchButtonSelector;
        this.pageSize = pageSize;
        this.feedUrl = feedUrl;
        this.itemsPlaceholderSelector = itemsPlaceholderSelector;

        this.init();
    }

    /**
     * Initializes the blog manager by registering listeners, initializing filters, pager, and firing search GTM when accessing link directly.
     */
    async init() {
        this.registerListeners();
        await this.lazyRenderAuthorsDropdown();
        this.initializeFilters(location.href);
        this.initPager();
        this.fireSearchGTMWhenAccessLinkDirectly();
    }

    /**
     * Initializes the pager by fetching page numbers from the DOM and rendering the pager.
     */
    initPager() {
        let num: number[] = [];

        document.querySelectorAll<HTMLElement>(".pagination .page").forEach(function (el) {
            const pageNum = el.getAttribute("data-pagenum");
            pageNum && num.push(parseFloat(pageNum));
        });

        this.renderPager(num);
    }

    /**
     * Fetches blog data and renders it. Handles loading state and errors.
     */
    async fetchAndRenderBlogData() {
        try {
            this.addLoading();

            document.querySelectorAll<HTMLElement>(this.outPlaceholderSelector).forEach(async (el) => {
                const data = await this.fetchBlogData(el);
                this.renderBlogData(data, el);
                this.removeLoading();
            });
        } catch (error) {
            this.handelBlogError(error);
            this.removeLoading();
        }
    }

    /**
     * Renders blog data into the provided content area.
     * @param {responseModel} data - The blog data to render.
     * @param {HTMLElement} contentArea - The area where the blog data should be rendered.
     */
    renderBlogData(data: responseModel, contentArea: HTMLElement) {
        const itemsPlaceholder = contentArea.querySelectorAll(this.itemsPlaceholderSelector);

        // Clear all data in the placeholder
        this.emptySelector(this.itemsPlaceholderSelector);

        // Append new data
        if (data.Result && data.Data.length) {
            // Set the available language message
            const availableLanguageMessage = document.querySelector(this.outPlaceholderSelector)?.getAttribute('data-availablelanguagemessage');
            const newData = {
                ...data,
                languageAvailable: availableLanguageMessage
            };

            itemsPlaceholder.forEach((el) => {
                el.innerHTML = handlebarsTemplate(newData);
            });

            // render pagination
            const pCount = Math.ceil(parseInt(`${data.Total}`) / parseInt(`${this.pageSize}`));

            paginator.renderPages(parseInt(`${this.jumpToPage}`), pCount, parseInt(`${data.Total}`), this.pagerChangeHandler.bind(this));
        }
        // show the text if data empty
        else {
            paginator.renderPages(0, 0, 0);

            itemsPlaceholder.forEach((el) => {
                el.innerHTML = decodeURI(this.emptyResultMessage || "");
            });
        }
    }

    /**
     * Handles page changes. Fetches and renders blog data for the new page, replaces the state, and scrolls to the top or to a defined anchor.
     * @param {number} p - The new page number.
     */
    async pagerChangeHandler(p) {
        this.jumpToPage = p;

        await this.fetchAndRenderBlogData();

        this.replaceState();

        // scroll to a scroll anchor or to top if no anchor defined
        if(!paginator.keepFocus) {
            const anchorSelector = document.querySelector(this.outPlaceholderSelector)?.getAttribute('data-scrollanchor');
            const anchorElement = anchorSelector && document.querySelector<HTMLElement>(anchorSelector);
            const pos = anchorElement ? anchorElement.offsetTop : 0;
            window.scrollTo({ top: pos, behavior: 'smooth' });

            (anchorElement as HTMLElement)?.focus();
        }
    }
    
    /**
     * Fetches blog data for a specific element.
     * @param {HTMLElement} el - The element for which to fetch blog data.
     * @returns {Promise<responseModel>} The fetched blog data.
     */
    async fetchBlogData(el): Promise<responseModel> {
        const blogPostTagId = el.dataset.blogposttagid;
        this.emptyResultMessage = el.dataset.emptyresultmessage;

        console.log('get data for page: ' + this.jumpToPage);

        const data = {
            ...this.getData(),
            id: 0,
            typetagid: blogPostTagId,
            lang: document.documentElement.lang || '',
            size: this.pageSize
        };

        const stringifiedObj  = Object.keys(data).reduce((newObj, key) => {
            newObj[key] = String(data[key]);

            return newObj;
          }, {});

        const response = await fetch(this.feedUrl + '?' + new URLSearchParams(Object.entries(stringifiedObj)));
        const json: responseModel = await response.json();

        return json;
    }

    async fetchAllContributors() { 
        try {
            const response = await fetch(`/api/contributors?language=${document.documentElement.lang}`);
            if(!response.ok) {
                throw new Error(`HTTP error! status: ${response.status}`);
            }
            const json = (await response.json()) as ApiDataResponse<Contributors[]>;
            if (!json.isSuccess) {
                throw new Error(`Failed to fetch contributors: ${json.errorMessage}`);
            }
            return json.data ?? [];
        } catch (error) {
            console.error('Error: ' + JSON.stringify(error));
            return [];
        }
    }

    /**
     * Shows a loading indicator.
     */
    addLoading() {
        loading.show();
    }

    /**
     * Hides the loading indicator after a delay.
     */
    removeLoading() {
        setTimeout(() => {
            loading.hide();
        }, 300);
    }

    /**
     * Handles blog errors by logging them to the console.
     * @param {any} error - The error to handle.
     */
    handelBlogError(error) {
        console.log('Error: ' + JSON.stringify(error));
    }

    /**
     * Registers event listeners for various elements like filter buttons, apply buttons, search button, search text box, and window resize.
     */
    registerListeners() {
        const clearFilterFunc = async (e: Event) => {
            e.preventDefault();

            await this.removeAllFilter();

            this.jumpToPage = this.initIndex;
            this.replaceState();
            await this.fetchAndRenderBlogData();
            this.fireSearchGTM();
            this.clickClearFilter = false;
        };

        document.querySelectorAll(this.clearFiltersMobileSelector).forEach((el) => {
            el.addEventListener('click', (e: Event) => {
                this.clickClearFilter = true;
                clearFilterFunc(e);
            });
        });

        document.querySelectorAll(this.clearFiltersSelector).forEach((el) => {
            el.addEventListener('click', (e: Event) => {
                this.clickClearFilter = true;
                clearFilterFunc(e);
            });
        });

        // get data when click to apply button
        document.querySelectorAll(this.applyFiltersSelector).forEach((el) => {
            el.addEventListener('click', (e: Event) => {
                this.clickClearFilter = false;
                this.clickApplyFilter = true;
                this.triggerSearchBox();
            });
        });

        // get data when click to apply button on mobile
        document.querySelectorAll(this.applyFiltersMobileSelector).forEach((el) => {
            el.addEventListener('click', (e: Event) => {
                this.clickClearFilter = false;
                this.clickApplyFilter = true;
                this.triggerSearchBox();
            });
        });

        // Attach event to search button & search text box
        document.querySelectorAll(this.searchButtonSelector).forEach((el) => {
            el.addEventListener('click', () => {
                this.triggerSearchBox();
            });
        });

        document.querySelectorAll<HTMLInputElement>(this.searchTextSelector).forEach((el) => {
            el.addEventListener('keypress', (e: KeyboardEvent) => {
                if (e.key === 'Enter') {
                    this.triggerSearchBox();
                }
            });
        });

        // Prevent paging <a> tag from redirect on JavaScript enabled browser
        document.querySelectorAll(".pagination .paging-anchor").forEach((el) => {
            el.addEventListener('click', (e) => {
                const target = e.target as HTMLElement;

                if(target.tagName.toLocaleLowerCase() === "span") {
                    e.preventDefault();
                }
            });
        });

        window.addEventListener('resize', () => {
            // Hook up pager event for the resize event
            const pagerHasPage = document.querySelectorAll(".pagination-group-js .page").length > 0;
            let num: number[] = [];

            if (pagerHasPage) {
                document.querySelectorAll<HTMLElement>(".pagination-group-js .page").forEach(function (el) {
                    const pageNum = el.getAttribute("data-pagenum");
                    pageNum && num.push(parseFloat(pageNum));
                }); //get all data values in an array
            }

            this.renderPager(num);
        }, false);

        // listen select change and update state
        this.categoryDropDown?.dom.select.addEventListener('selectOption', () => {
          this.replaceState();
        });
        this.locationDropdown?.dom.select.addEventListener('selectOption', () => {
          this.replaceState();
        });
        this.authorDropDown?.dom.select.addEventListener('selectOption', () => {
          this.replaceState();
        });
    }

    async lazyRenderAuthorsDropdown() {
        const authorContaniner = document.querySelector<HTMLDivElement>('#options-list-selectAuthor');
        if (!authorContaniner) {
            return;
        }

        const inputSelectAuthor = document.querySelector<HTMLInputElement>('#input-selectAuthor');
        const renderAuthorsDropdown = async () => {
            if (authorContaniner.dataset["rendered"] === "true") {
                return;
            }
            const contributors = (window as any).contributors as Contributors[] ?? await this.fetchAllContributors();
            let html = '';
            let index = 0;
            for (const contributor of contributors) {
                html += `<div class="item" id="selectAuthor-${index}" role="option" data-value="${contributor.id}">${contributor.name}</div>`;
                index++;
            }
            authorContaniner.innerHTML = html;
            console.debug('Authors dropdown HTML rendered');
            const authorDropDown = document.querySelector<HTMLElement>('#selectAuthor');
            const contributorPills = document.querySelector<HTMLElement>('#contributorPills');
            this.authorDropDown = new Select(authorDropDown!, contributorPills);
            this.authorDropDown.init();
            authorContaniner.dataset["rendered"] = "true";
        }
        const qryStr = window.location.href.split('?')[1];
        const qryObj = this.getQueryObject(qryStr);
        if (qryObj?.authors?.length) {
            console.debug('Select authors from query string executed rendering immediately');
            await renderAuthorsDropdown();
            const authorSelect = this.authorDropDown;
            authorSelect?.selectOptionByValue(Array.isArray(qryObj.authors) ? qryObj.authors : [qryObj.authors]);
            authorSelect?.hideSelectOpt();
            return;
        }
        const onRenderAuthorsDropdown = async (e: Event) => {
            console.debug('Render authors dropdown called', e);
            // listen once then remove listeners
            removeListeners();
            e.preventDefault();
            await renderAuthorsDropdown();
        };

        const removeListeners = () => {
            document.removeEventListener('mousemove', onRenderAuthorsDropdown);
            inputSelectAuthor?.removeEventListener('focus', onRenderAuthorsDropdown);
        }
        const addListeners = () => {
            document.addEventListener('mousemove', onRenderAuthorsDropdown);
            inputSelectAuthor?.addEventListener('focus', onRenderAuthorsDropdown);
        }
        addListeners();
    }

    /**
     * Renders the pager with the given page numbers.
     * @param {number[]} num - An array of page numbers.
     */
    renderPager(num) {
        const pCount = Math.max.apply(Math, num);//find the highest value from them

        paginator.initialRenderPages(parseInt(`${this.jumpToPage}`), pCount, this.pagerChangeHandler.bind(this));
    }

    /**
     * Removes all filters by removing pills and dropdown selections and setting the values of the search text and query inputs to empty.
     */
    async removeAllFilter() {
        this.categoryDropDown?.onResetForm();
        this.authorDropDown?.onResetForm();
        this.locationDropdown?.onResetForm();

        this.setValueInput(this.searchTextSelector, '');
        this.setValueInput(this.querySelector, '');
    }

    /**
     * Empties the inner HTML of all elements matching the given selector.
     * @param {string} selector - The selector for the elements to empty.
     */
    emptySelector(selector: string) {
        document.querySelectorAll<HTMLElement>(selector).forEach(function (el: HTMLElement) {
            el.innerHTML = '';
        });
    }

    /**
     * Appends an element to all elements matching the given selector.
     * @param {string} selector - The selector for the elements to append to.
     * @param {HTMLElement} appendElement - The element to append.
     */
    appendSelector(selector: string, appendElement: HTMLElement) {
        document.querySelectorAll<HTMLElement>(selector).forEach(function (el: HTMLElement) {
            el.appendChild(appendElement);
        });
    }

    /**
     * Sets the value of all input elements matching the given selector.
     * @param {string} selector - The selector for the input elements to set the value of.
     * @param {string} value - The value to set.
     */
    setValueInput(selector: string, value: string) {
        const el = document.querySelectorAll<HTMLInputElement>(selector);

        el.forEach(function (el) {
            el.value = value;
        });
    }

    /**
     * Gets the value of the first input element matching the given selector.
     * @param {string} selector - The selector for the input element to get the value of.
     * @returns {string | undefined} The value of the input element, or undefined if no matching element was found.
     */
    getValueInput(selector: string) {
        return document.querySelector<HTMLInputElement>(selector)?.value;
    }

    /**
     * Replaces the current state with a new state based on the current data.
     */
    replaceState() {
        let obj = this.getData();

        // remove the "empty" property
        obj = globalizationUtil.deleteNullOrEmptyObjectAttribute(obj) as StateModel;

        if (obj.hasOwnProperty('page') && obj.page && obj.page <= 1) delete obj["page"];

        // build query from the valued filters
        const urlData = listingPageExtension.buildListingPageQuery(obj, this.baseRSSUrl);

        listingPageExtension.setAttributeElement(this.rssLinkSelector, 'href', urlData.rssQuery);

        //when clear filter button clicked, set rel=follow for RSS feed url otherwise set rel=nofollow
        if(!obj.query && !obj.cats && !obj.authors && !obj.locs)
            listingPageExtension.setAttributeElement(this.rssLinkSelector, 'rel', 'follow');
        else{
            listingPageExtension.setAttributeElement(this.rssLinkSelector, 'rel', 'nofollow');
        }
        
        history.replaceState(null, document.querySelector('title')?.innerHTML || "", urlData.historyUrl);
    }

    /**
     * Gets the current data based on the selected categories, locations, authors, and query.
     * @returns {StateModel} The current data.
     */
    getData(): StateModel {
        let disableLocationDetect = false;

        if (!this.isNotOnPageLoad) {
            this.isNotOnPageLoad = true;
        } else {
            disableLocationDetect = true;
        }

        const query = this.getValueInput(this.querySelector);
        const catIds = this.categoryDropDown?.selectedOptions;
        const locIds = this.locationDropdown?.selectedOptions;
        const authorIds = this.authorDropDown?.selectedOptions;

        return {
            cats: catIds ? catIds.join(',') : '',
            authors: authorIds ? authorIds.join(',') : '',
            locs: locIds ? locIds.join(',') : '',
            query: query,
            page: parseInt(`${this.jumpToPage}`),
            disableLocationDetect
        };
    }

    /**
     * Sends an internal search event to the DataLayerService with the current data.
     */
    fireSearchGTM() {
        const data = this.getData();
        const pageName = document.querySelector(this.outPlaceholderSelector)?.getAttribute('data-page-name');
        const selectedCategories = this.categoryDropDown?.selectedOptions.join(',');
        const selectedLocations = this.locationDropdown?.selectedOptions.join(',');
        const selectedAuthors = this.authorDropDown?.selectedOptions.join(',');

        DataLayerService.sendInternalSearchEvent({
            'searchPage': pageName,
            'searchTerm': data.query,
            'filterCategory': selectedCategories,
            'filterLocation': selectedLocations,
            'filterContributors': selectedAuthors,
        });
    }

    /**
     * Triggers the search box, fetching and rendering blog data if necessary.
     */
    async triggerSearchBox() {
        const currentQuery = this.getValueInput(this.searchTextSelector)?.trim();

        this.setValueInput(this.searchTextSelector, currentQuery || "");

        let isGetData = false;
        const priorQuery = this.getValueInput(this.querySelector);

        if (priorQuery !== currentQuery) {
            isGetData = true;

            this.setValueInput(this.querySelector, currentQuery || "");
        }

        // Need get data when click to apply button
        if(this.clickApplyFilter) {
            isGetData = true;
            this.clickApplyFilter = false; // reset value
        }

        // get data and trigger ajax
        if(isGetData) {
            this.jumpToPage = this.initIndex;
            this.replaceState();
            await this.fetchAndRenderBlogData();
            this.fireSearchGTM();
        }
    }

    /**
     * Initializes filters based on the given URL.
     * @param {string} url - The URL to initialize filters from.
     */
    initializeFilters(url: string) {
        const qryStr = url.split('?')[1];
        const qryObj = this.getQueryObject(qryStr);
        const catSelect = this.categoryDropDown;
        const locationSelect = this.locationDropdown;

        // fill-in query text
        if (qryObj && qryObj.query) {
            this.setValueInput(this.searchTextSelector, qryObj.query.toString());
            this.setValueInput(this.querySelector, qryObj.query.toString());
        }

        // init select component
        catSelect?.init();
        locationSelect?.init();
        if (qryObj && qryObj.cats) {
            catSelect?.selectOptionByValue(Array.isArray(qryObj.cats) ? qryObj.cats : [qryObj.cats]);
            catSelect?.hideSelectOpt();
        }
        let locs: string[] | string = [];
        const channel = '';

        // if query has no location then use default locations
        // if query has no location then use default locations except user click on see all button from contributor page (channel == referral)
        if (channel && channel == "referral") {
            //do nothing
        } else {
            locs = qryObj && qryObj.locs ? qryObj.locs : this.getDefaultLocations();
        }

        if (locs && locs.length) {
            locationSelect?.selectOptionByValue(Array.isArray(locs) ? locs : [locs]);
            locationSelect?.hideSelectOpt();
        }


        // END init select component

        const pgIdx = qryObj && Array.isArray(qryObj.page) && qryObj.page ? parseInt(qryObj.page?.slice(0, 1).shift() || '1') : this.initIndex;
        this.jumpToPage = pgIdx;
        this.replaceState();
    }

    /**
     * Gets a query object from the given query string.
     * @param {string} qryStr - The query string to get the query object from.
     * @returns {{ [key: string]: string | string[] } | null} The query object, or null if the query string is empty.
     */
    getQueryObject(qryStr: string): { [key: string]: string | string[] } | null {
        if (!qryStr) return null;

        const nvPairs = qryStr.replace(/(^\?)/ig, '').split('&').map(function (p) {
            return p.split('=');
        });

        return nvPairs.reduce(function (obj, pair) {
            const sVal = decodeURIComponent(pair[1]);
            const newObj = new Object();
            newObj[pair[0]] = sVal ? sVal.split(',') : [];

            return {
                ...obj,
                ...newObj
            };
        }, {});
    }

    /**
     * Gets the default locations.
     * @returns {string[]} The default locations.
     */
    getDefaultLocations() {
        if (listingPageExtension.isDisableLocationDetect()) {
            return [];
        }

        const gMarketId = document.querySelector(this.outPlaceholderSelector)?.getAttribute('data-global-market-id') + ''; // change the value to string
        const defaultLocs: string[] = [];

        // always add the globalMarketId
        defaultLocs.push(gMarketId);

        // userMarketId at anytime can be: a specific marketId or undefined. globalMarketId is just a special one
        const userMarketId = globalizationUtil.getUserMarket();

        // add user selected marketId which different with globalMarketId
        if (userMarketId && userMarketId !== gMarketId) {
            defaultLocs.push(userMarketId);
        }

        return defaultLocs;
    }

    /**
     * Sends an internal search event to the DataLayerService if the current data contains a query or any selected categories, locations, or authors.
     */
    fireSearchGTMWhenAccessLinkDirectly() {
        const data = this.getData();

        if (data.query ||
            this.categoryDropDown?.selectedOptions.length ||
            this.locationDropdown?.selectedOptions.length ||
            this.authorDropDown?.selectedOptions.length) {
            this.fireSearchGTM();
        }
    }
}

const categoryPills = document.querySelector<HTMLElement>('#categoryPills');
const categoryDropDown = document.querySelector<HTMLElement>('#selectCategory');
const locationPills = document.querySelector<HTMLElement>('#locationPills');
const locationDropdown = document.querySelector<HTMLElement>('#selectLocation');

const filteredBlogsManager = new FilteredBlogsManager({
    initIndex: 1,
    jumpToPage: 1,
    clickClearFilter: false,
    categoryDropDown: categoryDropDown && new Select(categoryDropDown, categoryPills),
    locationDropdown: locationDropdown && new Select(locationDropdown, locationPills),
    authorDropDown: null,
    searchTextSelector: '#txtSearch',
    querySelector: '#hidQuery',
    baseRSSUrl: 'feed',
    rssLinkSelector: '#blog-posts-feed',
    outPlaceholderSelector: '.filtered-blogs',
    clearFiltersMobileSelector: '#clearFiltersMobile',
    clearFiltersSelector: '#clearFilters',
    applyFiltersSelector: '#applyFilters',
    applyFiltersMobileSelector: '#applyFiltersMobile',
    searchButtonSelector: '#btnSearch',
    pageSize: 12,
    feedUrl: BLOG_MANAGER_FEED_API,
    itemsPlaceholderSelector: '.content-list'
});

export default FilteredBlogsManager;
export { filteredBlogsManager };