import { globalizationUtil } from './globalization-util';
import handlebarsTemplate from "@handlebars/tag-inlist.hbs";
import Select from "@eds-modules/select";
import { loading } from './loading';
import { paginator } from './paginator';
import DataLayerService from './helpers/dataLayerService';
import { StateModel } from './listing-page-extension';
import { TAGS_FEED_API } from './helpers/apiEndpoints';

interface FilteredTagsManagerConfigModel {
    initIndex: number | string;
    jumpToPage: number | string;        
    clickClearFilter: boolean;
    langMeta: string;
    feedUrl: string;
    outPlaceholderSelector: string;
    itemsPlaceholderSelector: string;
    categorySelector: string;
    contentTypeSelector?: Select | null;
    locationSelector?: Select | null;
    clearFiltersSelector: string;
    clearFiltersMobileSelector: string;
    applyFiltersSelector: string;
    applyFiltersMobileSelector: string;
    uiPath: string;
    pageSize: number | string;
}

interface ResponseModel {
    Result?: boolean;
    Data: string[];
    Total: number | string;
}

class FilteredTagsManager {
    initIndex: number | string;
    jumpToPage: number | string;        
    clickClearFilter: boolean;
    langMeta: string;
    feedUrl: string;
    outPlaceholderSelector: string;
    itemsPlaceholderSelector: string;
    categorySelector: string;
    contentTypeSelector?: Select | null;
    locationSelector?: Select | null;
    clearFiltersSelector: string;
    clearFiltersMobileSelector: string;
    applyFiltersSelector: string;
    applyFiltersMobileSelector: string;
    uiPath: string;
    pageSize: number | string;
    isNotOnPageLoad?: boolean;
    emptyResultMessage?: string;

    constructor({
        initIndex,
        jumpToPage,
        clickClearFilter,
        langMeta,
        feedUrl,
        outPlaceholderSelector,
        itemsPlaceholderSelector,
        categorySelector,
        contentTypeSelector,
        locationSelector,
        clearFiltersSelector,
        clearFiltersMobileSelector,
        applyFiltersSelector,
        applyFiltersMobileSelector,
        uiPath,
        pageSize,
    }: FilteredTagsManagerConfigModel) {
        this.initIndex = initIndex;
        this.jumpToPage = jumpToPage;
        this.clickClearFilter = clickClearFilter;
        this.langMeta = langMeta;
        this.feedUrl = feedUrl;
        this.outPlaceholderSelector = outPlaceholderSelector;
        this.itemsPlaceholderSelector = itemsPlaceholderSelector;
        this.categorySelector = categorySelector;
        this.contentTypeSelector = contentTypeSelector;
        this.locationSelector = locationSelector;
        this.clearFiltersSelector = clearFiltersSelector;
        this.clearFiltersMobileSelector = clearFiltersMobileSelector;
        this.applyFiltersSelector = applyFiltersSelector;
        this.applyFiltersMobileSelector = applyFiltersMobileSelector;
        this.uiPath = uiPath;
        this.pageSize = pageSize;
        this.emptyResultMessage = document.querySelector<HTMLElement>(this.outPlaceholderSelector)?.dataset.emptyresultmessage;

        this.init();
    
    }

    /**
     * Initializes the tag manager by registering listeners, initializing filters, initializing the pager, and firing a search event if accessed directly via a link.
     */
    init() {
        this.registerListeners();
        this.initializeFilters(location.href);
        this.initPager();
        this.fireSearchGTMWhenAccessLinkDirectly();
    }

    /**
     * Registers event listeners for window resize, filter clearing, filter applying, and preventing page redirection.
     */
    registerListeners() {
        window.addEventListener('resize', () => {
            // Hook up pager event for the resize event
            const pages = document.querySelectorAll<HTMLElement>('.pagination-group-js .page');
            const pagerHasPage = pages.length > 0;
            const num: number[] = [];

            if (pagerHasPage) {
                pages.forEach(function (el) {
                    const pageNum = el.dataset.pagenum;
                    pageNum && num.push(parseFloat(pageNum));
                });
            }

            const pCount = Math.max.apply(Math, num);//find the highest value from them
            
            this.renderPager(pCount);
        }, false);

        const clearFilterFunc = async (e: Event) =>{
            e.preventDefault();
            await this.removeAllFilter();
            this.jumpToPage = this.initIndex;
            this.replaceState();
            await this.fetchAndRenderBlogData();
            this.fireSearchGTM();
            this.clickClearFilter = false;
        };

        document.querySelectorAll<HTMLElement>(this.clearFiltersSelector).forEach(el => {
            el.addEventListener('click', (e: Event) => {
                this.clickClearFilter = true;
                clearFilterFunc(e);
            })
        });

        document.querySelectorAll<HTMLElement>(this.clearFiltersMobileSelector).forEach(el => {
            el.addEventListener('click', (e: Event) => {
                this.clickClearFilter = true;
                clearFilterFunc(e);
            })
        });

        // get data when click to apply button
        document.querySelectorAll<HTMLElement>(this.applyFiltersSelector).forEach(el => {
            el.addEventListener('click', (e: Event) => {
                this.clickClearFilter =  false;
                this.triggerSearchBox();
            })
        });

        // get data when click to apply button on mobile
        document.querySelectorAll<HTMLElement>(this.applyFiltersMobileSelector).forEach(el => {
            el.addEventListener('click', (e: Event) => {
                this.clickClearFilter =  false;
                this.triggerSearchBox();
            })
        });
        
        // Prevent paging <a> tag from redirect on JavaScript enabled browser
        document.querySelectorAll<HTMLElement>(".pagination .paging-anchor").forEach(function (el) {
            el.addEventListener('click', (evt: Event) => {
                const target = evt.target as HTMLElement;

                if (target.tagName === 'SPAN') {
                    evt.preventDefault();
                }
            })
        });

        // listen select change and update state
        this.contentTypeSelector?.dom.select.addEventListener('selectOption', () => {
            this.replaceState();
        });
        this.locationSelector?.dom.select.addEventListener('selectOption', () => {
            this.replaceState();
        });
    }

    /**
     * Fetches blog data and renders it in the specified placeholder. Adds a loading state before fetching and removes it after rendering.
     *
     * @async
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
     * Renders blog data in the given content area. Clears existing data, appends new data if available, or shows a message if no data is available.
     *
     * @param {ResponseModel} data - The blog data to render.
     * @param {HTMLElement} contentArea - The area to render the blog data in.
     */
    renderBlogData(data: ResponseModel, contentArea: HTMLElement) {
        const itemsPlaceholder = contentArea.querySelectorAll<HTMLElement>(this.itemsPlaceholderSelector);

        // Clear all data in the placeholder
        itemsPlaceholder.forEach(el => el.innerHTML = '');

        // Append new data
        if (data.Result && data.Data.length) {
            // Set the available language message
            const availableLanguageMessage = document.querySelector<HTMLElement>(this.outPlaceholderSelector)?.dataset.availablelanguagemessage;
            const newData = {
                ...data,
                languageAvailable: availableLanguageMessage
            };

            itemsPlaceholder.forEach(el => {
                el.innerHTML = handlebarsTemplate(newData)
            });

            // render pagination
            const pCount = Math.ceil(parseInt(`${data.Total}`) / parseInt(`${this.pageSize}`));

            paginator.renderPages(parseInt(`${this.jumpToPage}`), pCount, parseInt(`${data.Total}`), this.pagerChangeHandler.bind(this));
        }
        // show the text if data empty
        else {
            paginator.renderPages(0, 0, 0);
            itemsPlaceholder.forEach(el => {
                el.innerHTML = '<div class="row">' + decodeURI(this.emptyResultMessage + '</div>');
            });
        }
    }

    /**
     * Fetches blog data from the feed URL. The data includes the current language and page size.
     *
     * @returns {Promise<ResponseModel>} The fetched blog data.
     * @async
     */
    async fetchBlogData() {
        const data = this.getData();
        const newData = {
            ...data,
            lang: document.documentElement.lang,
            size: this.pageSize
        };
        const stringifiedObj  = Object.keys(data).reduce((newObj, key) => {
            newObj[key] = String(data[key]);

            return newObj;
          }, {});

        const response = await fetch(this.feedUrl + '?' + new URLSearchParams(Object.entries(stringifiedObj)));
        const json: ResponseModel = await response.json();

        return json;
    }

    /**
     * Handles a blog error by logging it to the console.
     *
     * @param {any} error - The error to handle.
     */
    handelBlogError(error) {
        console.log('Error: ' + JSON.stringify(error));
    }

    /**
     * Adds a loading state.
     */
    addLoading() {
        loading.show();
    }

    /**
     * Removes a loading state after a delay.
     */
    removeLoading() {
        setTimeout(() => {
            loading.hide();
        }, 300);
    }

    /**
     * Triggers the search box by initializing the page index, replacing the state, fetching and rendering blog data, and firing a search event.
     *
     * @async
     */
    async triggerSearchBox() {
        this.jumpToPage = this.initIndex;
        this.replaceState();
        await this.fetchAndRenderBlogData();
        this.fireSearchGTM();
    }

    /**
     * Removes all filters by clearing the selected options and initializing the pills for the content type and location selectors.
     */
    removeAllFilter() {
        this.contentTypeSelector?.onResetForm();
        this.locationSelector?.onResetForm();
    }

    /**
     * Initializes filters by parsing the query string from the URL and updating the content type and location selectors accordingly.
     *
     * @param {string} url - The URL to parse the query string from.
     */
    initializeFilters(url: string) {
        const qryStr = url.split('?')[1];
        const qryObj = this.getQueryObject(qryStr);

        // init select component
        this.contentTypeSelector?.init();
        this.locationSelector?.init();

        if (qryObj && qryObj.types) {
            this.contentTypeSelector?.selectOptionByValue(Array.isArray(qryObj.types) ? qryObj.types : [qryObj.types]);
            this.contentTypeSelector?.hideSelectOpt();
        }
        // if query has no location then use default locations
        const locs = qryObj && qryObj.locs ? qryObj.locs : this.getDefaultLocations();

        if (locs.length) {
            this.locationSelector?.selectOptionByValue(Array.isArray(locs) ? locs : [locs]);
            this.locationSelector?.hideSelectOpt();
        }

        const pgIdx = qryObj && Array.isArray(qryObj.page) && qryObj.page ? parseInt(qryObj.page.slice(0, 1).shift() || '1') : this.initIndex;

        this.jumpToPage = pgIdx;
        this.replaceState();
    }

    /**
     * Returns the default locations based on the global market ID and the user's selected market ID.
     *
     * @returns {string[]} The default locations.
     */
    getDefaultLocations() {
        const isDisableLocationDetect = (new URL(window.location.href).searchParams.get('disableLocationDetect') || 'false')
            .toLocaleLowerCase() ===
            'true';
            
        if (isDisableLocationDetect) {
            return [];
        }

        const gMarketId = document.querySelector<HTMLElement>(this.outPlaceholderSelector)?.dataset.globalMarketId + ''; // change the value to string
        const defaultLocs: string[] = [];

        // always add the globalMarketId
        defaultLocs.push(gMarketId);

        // userMarketId at anytime can be: a specific marketId or undefined. globalMarketId is just a special one
        var userMarketId = globalizationUtil.getUserMarket();

        // add user selected marketId which different with globalMarketId
        if (userMarketId && userMarketId !== gMarketId) {
            defaultLocs.push(userMarketId);
        }

        return defaultLocs;
    }

    /**
     * Parses a query string into an object.
     *
     * @param {string} qryStr - The query string to parse.
     * @returns {{ [key: string]: string | string[] } | null} The parsed query object.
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
     * Initializes the pager by getting the page numbers from the pagination elements and rendering the pager with the maximum page number.
     */
    initPager() {
        let num: number[] = [];

        document.querySelectorAll<HTMLElement>(".pagination .page").forEach(function (el) {
            const pageNum = el.dataset.pagenum;
            pageNum && num.push(parseFloat(pageNum));
        });

        this.renderPager(Math.max.apply(Math, num));
    }

    /**
     * Renders the pager with a given page count.
     *
     * @param {number} pCount - The page count to render the pager with.
     */
    renderPager(pCount: number) {
        paginator.initialRenderPages(parseInt(`${this.jumpToPage}`), pCount, this.pagerChangeHandler.bind(this));
    }

    /**
     * Handles a page change by fetching and rendering blog data, replacing the state, and scrolling to a specified anchor or to the top of the page.
     *
     * @param {number | string} p - The page number to handle.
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
            
            (anchorElement as HTMLElement)?.focus();
        }
    }

    /**
     * Replaces the current state with a new state based on the selected options of the content type and location selectors.
     */
    replaceState() {
        let obj = this.getData();

        // remove the "empty" property
        obj = globalizationUtil.deleteNullOrEmptyObjectAttribute(obj);

        if (obj.hasOwnProperty('categoryId')) delete obj["categoryId"];
        if (obj.hasOwnProperty('page') && typeof obj['page'] === 'number' && obj['page'] <= 1) delete obj["page"];
        delete obj['disableLocationDetect'];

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
     * Returns the current state based on the selected options of the content type and location selectors and the current page index.
     *
     * @returns {StateModel} The current state.
     */
    getData(): StateModel {
        let disableLocationDetect = false;

        if (!this.isNotOnPageLoad) {
            this.isNotOnPageLoad = true;
        } else {
            disableLocationDetect = true;
        }

        const contentTypesIds = this.contentTypeSelector?.selectedOptions;
        const locationIds = this.locationSelector?.selectedOptions;
        const categoryId = document.querySelector<HTMLElement>(this.categorySelector)?.dataset.contentTags;

        return {
            types: contentTypesIds ? contentTypesIds.join(',') : '',
            locs: locationIds ? locationIds.join(',') : '',
            categoryId: categoryId ? categoryId : '',
            disableLocationDetect,
            page: parseInt(`${this.jumpToPage}`)
        };
    }

    /**
     * Fires a search event if the content type or location selector has selected options when accessed directly via a link.
     */
    fireSearchGTMWhenAccessLinkDirectly() {
        if (this.contentTypeSelector?.selectedOptions.length || this.locationSelector?.selectedOptions.length) {
            this.fireSearchGTM();
        }
    }

    /**
     * Fires a search event with the selected options of the content type and location selectors.
     */
    fireSearchGTM() {
        const pageName = document.querySelector<HTMLElement>(this.outPlaceholderSelector)?.dataset.pageName;
        const selectedContentTypes = this.contentTypeSelector?.selectedOptions.join(',');
        const selectedLocations = this.locationSelector?.selectedOptions.join(',');

        DataLayerService.sendInternalSearchEvent({
            searchPage: pageName,
            filterContenttype: selectedContentTypes,
            filterLocation: selectedLocations
        });
    }
}

const contentTypePills = document.querySelector<HTMLElement>('#contentTypePills');
const selectContentType = document.querySelector<HTMLElement>('#selectContentType');
const locationPills = document.querySelector<HTMLElement>('#locationPills');
const selectLocation = document.querySelector<HTMLElement>('#selectLocation');

const filteredTagsManager = new FilteredTagsManager({
    initIndex: 1,
    jumpToPage: 1,        
    clickClearFilter: false,
    langMeta: "html",
    feedUrl: TAGS_FEED_API,
    outPlaceholderSelector: '.filtered-tags',
    itemsPlaceholderSelector: '.content-list',
    categorySelector: "#categoryList",
    contentTypeSelector: selectContentType && new Select(selectContentType, contentTypePills),
    locationSelector: selectLocation && new Select(selectLocation, locationPills),
    clearFiltersSelector: '#clearFilters',
    clearFiltersMobileSelector: '#clearFiltersMobile',
    applyFiltersSelector: '#applyFilters',
    applyFiltersMobileSelector: '#applyFiltersMobile',
    uiPath: window['uibasepath'],
    pageSize: 12,
});

export default FilteredTagsManager;
export { filteredTagsManager };