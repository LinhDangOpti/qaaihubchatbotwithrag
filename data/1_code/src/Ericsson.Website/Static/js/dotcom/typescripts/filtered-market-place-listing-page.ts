import { globalizationUtil } from './globalization-util';
import handlebarsTemplate from "@handlebars/marketplace-product-inlist.hbs";
import Select from "@eds-modules/select";
import { StateModel, listingPageExtension } from "./listing-page-extension";
import DataLayerService from './helpers/dataLayerService';
import { paginator } from './paginator';
import { MARKET_PLACE_FEED_API } from './helpers/apiEndpoints';
import { loading } from './loading';

interface FilterMarketPlaceListingConfigModel {
    initIndex: number | string;
    jumpToPage: number | string;
    clickClearFilter: boolean;
    sortingSelector?: Select | null;
    searchTypeSelector?: Select | null;
    searchTextSelector: string;
    querySelector: string;
    baseRSSUrl?: string;
    rssLinkSelector?: string;
    outPlaceholderSelector: string;
    clearFiltersSelector: string;
    applyFiltersSelector: string;
    searchButtonSelector: string;
    pageSize: number | string;
    feedUrl: string;
    itemsPlaceholderSelector: string;
    filterToggleOptionSelector: string;
    hiddenDynamicDataSelector: string;
    searchResultTotalSelector: string;
}

interface responseModel {
    Result?: boolean;
    Data: string[];
    Total: number | string;
}

class FilterMarketPlaceListing {
    initIndex: number | string;
    jumpToPage: number | string;
    clickClearFilter: boolean;
    sortingSelector?: Select | null;
    searchTypeSelector?: Select | null;
    searchTextSelector: string;
    querySelector: string;
    isNotOnPageLoad?: boolean;
    baseRSSUrl?: string;
    rssLinkSelector?: string;
    outPlaceholderSelector: string;
    clearFiltersSelector: string;
    applyFiltersSelector: string;
    clickApplyFilter?: boolean;
    searchButtonSelector: string;
    emptyResultMessage?: string | null;
    pageSize: number | string;
    feedUrl: string;
    itemsPlaceholderSelector: string;
    selectedCategories: string[];
    dropDownList: Select[];
    selectIdList?: string[];
    selectCssClassList?: string[];
    selectedSort: string[];
    selectedMatch: string[];
    filterToggleOptionSelector: string;
    hiddenDynamicDataSelector: string;
    searchResultTotalSelector: string;

    constructor({
        initIndex,
        jumpToPage,
        clickClearFilter,
        sortingSelector,
        searchTypeSelector,
        searchTextSelector,
        querySelector,
        baseRSSUrl,
        rssLinkSelector,
        outPlaceholderSelector,
        clearFiltersSelector,
        applyFiltersSelector,
        searchButtonSelector,
        pageSize,
        feedUrl,
        itemsPlaceholderSelector,
        filterToggleOptionSelector,
        hiddenDynamicDataSelector,
        searchResultTotalSelector,
    }: FilterMarketPlaceListingConfigModel) {
        this.initIndex = initIndex;
        this.jumpToPage = jumpToPage;
        this.clickClearFilter = clickClearFilter;
        this.sortingSelector = sortingSelector;
        this.searchTypeSelector = searchTypeSelector;
        this.searchTextSelector = searchTextSelector;
        this.querySelector = querySelector;
        this.baseRSSUrl = baseRSSUrl;
        this.rssLinkSelector = rssLinkSelector;
        this.outPlaceholderSelector = outPlaceholderSelector;
        this.clearFiltersSelector = clearFiltersSelector;
        this.applyFiltersSelector = applyFiltersSelector;
        this.searchButtonSelector = searchButtonSelector;
        this.pageSize = pageSize;
        this.feedUrl = feedUrl;
        this.itemsPlaceholderSelector = itemsPlaceholderSelector;
        this.selectedCategories = [];
        this.dropDownList = [];
        this.selectIdList = [];
        this.selectCssClassList = [];
        this.selectedSort = ["relevance"];
        this.selectedMatch = ["any"];
        this.filterToggleOptionSelector = filterToggleOptionSelector;
        this.hiddenDynamicDataSelector = hiddenDynamicDataSelector;
        this.searchResultTotalSelector = searchResultTotalSelector;

        this.init();
    }

    /**
     * Initializes the component.
     */
    init() {
        this.registerListeners();
        this.initializeFilters(location.href);
        this.initPager();

        // Add GTM data layer to product
        this.addProductClickGtmDataLayer();

        // Fire GTM for listing page when user click filter link directly in browser
        this.fireSearchGTMWhenAccessLinkDirectly();
    }

    /**
     * Initializes the pager.
     */
    initPager() {
        let num: number[] = [];

        document.querySelectorAll<HTMLElement>(".pagination .page").forEach(function (el) {
            return num.push(parseFloat(el.getAttribute("data-pagenum") || ""));
        });

        this.renderPager(Math.max.apply(Math, num));
    }

    /**
     * Fetches and renders blog data.
     * @returns {Promise<void>}
     */
    async fetchAndRenderBlogData() {
        try {
            this.addLoading();

            const data = await this.fetchBlogData();
            this.renderBlogData(data);
        } catch (error) {
            this.handelBlogError(error);
        } finally {
            this.removeLoading();

            // need to remove requirejs when convert modal to es module
            import("@eds-modules/modal").then((module) => {
                module.default.init();
            });
        };
    }

    /**
     * Renders blog data.
     * @param {responseModel} data - The data to render.
     */
    renderBlogData(data: responseModel) {
        const contentArea = document.querySelector(this.outPlaceholderSelector);
        const itemsPlaceholder = contentArea?.querySelectorAll<HTMLElement>(this.itemsPlaceholderSelector);
        const searchResultTotalPlaceholder = contentArea?.querySelectorAll<HTMLElement>(this.searchResultTotalSelector);

        // Clear all data in the placeholder
        this.emptySelector(`${this.outPlaceholderSelector} ${this.itemsPlaceholderSelector}`)

        // Append new data
        if (data.Result && data.Data.length) {
            // Set the available language message
            searchResultTotalPlaceholder?.forEach((el) => {
                el.innerHTML = data.Total + " " + el.getAttribute('data-messagetemplate');
            });

            const availableLanguageMessage = document.querySelector<HTMLElement>(this.outPlaceholderSelector)?.getAttribute("data-availablelanguagemessage");
            const newData = {
                ...data,
                languageAvailable: availableLanguageMessage
            };

            itemsPlaceholder?.forEach((el) => {
                el.innerHTML = handlebarsTemplate(newData);
            });

            // render pagination
            const pCount = Math.ceil(parseInt(`${data.Total}`) / parseInt(`${this.pageSize}`));

            paginator.renderPages(parseInt(`${this.jumpToPage}`), pCount, parseInt(`${data.Total}`), this.pagerChangeHandler.bind(this));

            //register request quote event
            document.dispatchEvent(new CustomEvent('register-request-quote-event'));
        } else {
            paginator.renderPages(0, 0, 0);
            itemsPlaceholder?.forEach((el) => {
                el.innerHTML = decodeURI(this.emptyResultMessage || "");
            });
            searchResultTotalPlaceholder?.forEach((el) => {
                el.innerHTML = "0" + " " + el.getAttribute('data-messagetemplate');
            });
        }

        // Add GTM data layer to product
        this.addProductClickGtmDataLayer();
    }

    /**
     * Handles pager change.
     * @param {number} p - The page number.
     * @returns {Promise<void>}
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
     * Fetches blog data.
     * @returns {Promise<responseModel>} The fetched blog data.
     */
    async fetchBlogData(): Promise<responseModel> {
        this.emptyResultMessage = document.querySelector<HTMLElement>(this.outPlaceholderSelector)?.getAttribute('data-emptyresultmessage');
        let data = this.getData();

        data = {
            ...data,
            pageSize: this.pageSize
        };

        const stringifiedObj  = Object.keys(data).reduce((newObj, key) => {
            newObj[key] = String(data[key]);

            return newObj;
          }, {});

        const response = await fetch(this.feedUrl + '?' + new URLSearchParams(Object.entries(stringifiedObj)));
        const json: responseModel = await response.json();

        return json;
    }

    /**
     * Shows the loading indicator.
     */
    addLoading() {
        loading.show();
    }

    /**
     * Hides the loading indicator.
     */
    removeLoading() {
        setTimeout(() => {
            loading.hide();
        }, 300);
    }

    /**
     * Handles blog error.
     * @param {Error} error - The error to handle.
     */
    handelBlogError(error) {
        console.log('Error: ' + JSON.stringify(error));
    }

    /**
     * Registers event listeners.
     */
    registerListeners() {
        const searchQuery = document.querySelector<HTMLInputElement>(this.querySelector);
        const searchTextBox = document.querySelector<HTMLInputElement>(this.searchTextSelector);

        const clearFilterFunc = async (e: Event) => {
            e.preventDefault();

            let changed = false;

            this.dropDownList.forEach((item) => {
                //clear selected value
                if (item.selectedOptions.length > 0) {
                    changed = true;
                }

                //clear selected value
                item.onResetForm();
                item.setDisabled(false);
            });

            //clear search box
            const currentSearchQuery = searchQuery?.value;
            searchTextBox && (searchTextBox.value = '');

            if (currentSearchQuery !== undefined && currentSearchQuery !== '') {
                changed = true;
                searchQuery && (searchQuery.value = '');
            }

            if (this.searchTypeSelector?.selectedOptions[0] !== "any") {
                this.searchTypeSelector?.selectOptionByValue(["any"]);
                this.searchTypeSelector?.hideSelectOpt();
                changed = true;
            };

            if (this.sortingSelector?.selectedOptions[0] !== "badge") {
                this.sortingSelector?.selectOptionByValue(["badge"]);
                this.sortingSelector?.hideSelectOpt();
                changed = true;
            }

            //reset result & page index
            if (changed === true) {
                this.jumpToPage = this.initIndex;
                this.replaceState();
                await this.fetchAndRenderBlogData();
                this.fireSearchGTM();
            }

            this.clickClearFilter = false;
        }

        document.querySelectorAll(this.clearFiltersSelector).forEach((el) => {
            el.addEventListener('click', (e: Event) => {
                this.clickClearFilter = true;
                clearFilterFunc(e);
            });
        });

        document.querySelectorAll<HTMLElement>(this.filterToggleOptionSelector).forEach((el) => {
            el.addEventListener('click', (e: Event) => {
                e.preventDefault();
                el.closest('.filter-mklp-wrap__form')?.classList.toggle('show-options');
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

        document.querySelectorAll(this.applyFiltersSelector).forEach((el) => {
            el.addEventListener('click', (e: Event) => {
                this.triggerSearchBox();
            });
        });

        // listen select change and update state
        this.sortingSelector?.dom.select.addEventListener('selectOption', () => {
            this.replaceState();
        });
        this.searchTypeSelector?.dom.select.addEventListener('selectOption', () => {
            this.replaceState();
        });
        this.dropDownList.forEach((item) => {
            item.dom.select.addEventListener('selectOption', () => {
                this.replaceState();
            });
        });
    }

    /**
     * Renders the pager.
     * @param {number} pCount - The page count.
     */
    renderPager(pCount: number) {
        paginator.initialRenderPages(parseInt(`${this.jumpToPage}`), pCount, this.pagerChangeHandler.bind(this));
    }

    /**
     * Empties the selector.
     * @param {string} selector - The selector to empty.
     */
    emptySelector(selector: string) {
        document.querySelectorAll<HTMLElement>(selector).forEach(function (el: HTMLElement) {
            el.innerHTML = '';
        });
    }

    /**
     * Appends an element to the selector.
     * @param {string} selector - The selector to append to.
     * @param {HTMLElement} appendElement - The element to append.
     */
    appendSelector(selector: string, appendElement: HTMLElement) {
        document.querySelectorAll<HTMLElement>(selector).forEach(function (el: HTMLElement) {
            el.appendChild(appendElement);
        });
    }

    /**
     * Sets the value of an input.
     * @param {string} selector - The selector of the input.
     * @param {string} value - The value to set.
     */
    setValueInput(selector: string, value: string) {
        const el = document.querySelectorAll<HTMLInputElement>(selector);

        el.forEach(function (el) {
            el.value = value;
        });
    }

    /**
     * Gets the value of an input.
     * @param {string} selector - The selector of the input.
     * @returns {string} The value of the input.
     */
    getValueInput(selector: string) {
        return document.querySelector<HTMLInputElement>(selector)?.value;
    }

    /**
     * Replaces the state.
     */
    replaceState() {
        let obj = this.getData();

        // remove the "empty" property
        obj = globalizationUtil.deleteNullOrEmptyObjectAttribute(obj) as StateModel;

        if (obj.hasOwnProperty('lang')) delete obj["lang"];
        if (obj.hasOwnProperty('pageSize')) delete obj["pageSize"];
        if (obj.hasOwnProperty('pageNum') && typeof obj['pageNum'] === 'number' && obj['pageNum'] <= 1) delete obj["pageNum"];

        // build query from the valued filters
        const encodedEntries = Object.entries(obj).map(([key, value]) => {
            return [key, encodeURIComponent(value)];
        });
        let query = new URLSearchParams(encodedEntries).toString();
        query = query ? '?' + query : location.pathname;

        // Update RSS url
        let dynamicRssUrl: string;
        let uri = window.location.toString();

        if (uri.indexOf("?") > 0)
            uri = uri.substring(0, uri.indexOf("?"));
        if (uri.endsWith('/')) {
            dynamicRssUrl = uri + this.baseRSSUrl + query;
        } else {
            dynamicRssUrl = uri + '/' + this.baseRSSUrl + query;
        }

        this.rssLinkSelector && listingPageExtension.setAttributeElement(this.rssLinkSelector, 'href', dynamicRssUrl);

        history.replaceState(null, document.querySelector('title')?.innerHTML || "", decodeURIComponent(query));
    }

    /**
     * Gets the data.
     * @returns {StateModel} The data.
     */
    getData(): StateModel {
        const query = this.getValueInput(this.searchTextSelector);
        const sortingId = this.sortingSelector?.selectedOptions;
        const matchId = this.searchTypeSelector?.selectedOptions;
        let features = '';

        this.dropDownList.forEach((item, index) => {
            if (item?.selectedOptions.length > 0) {
                const featureKey = document.querySelector(`#${item.dom.select.id}`)?.getAttribute('data-featurename')?.replace(/\s+/g, '_');
                const featureValues = encodeURIComponent(item.selectedOptions.join(',').replace(/\s+/g, '_'));

                if (features == '') {
                    features += featureKey + '=' + featureValues;
                } else {
                    features += '|' + featureKey + '=' + featureValues;
                }
            }
        });

        return {
            query: query,
            features: features,
            sorting: sortingId ? sortingId.join(',') : '',
            match: matchId ? matchId.join(',') : '',
            pageSize: this.pageSize,
            pageNum: this.jumpToPage
        };
    }

    /**
     * Fires the search GTM.
     */
    fireSearchGTM() {
        const data = this.getData();
        const pageName = document.querySelector(this.outPlaceholderSelector)?.getAttribute('data-page-name');
        const gtm = {
            'searchPage': pageName,
            'searchTerm': data.query
        };

        this.dropDownList.forEach((item, index) => {
            if (item.selectedOptions.length > 0) {
                const featureKey = 'filter' + document.querySelector(`#${item.dom.select.id}`)?.getAttribute('data-featurename')?.replace(/\s+/g, '');
                const featureValues = item.selectedOptions.join(',');

                gtm[featureKey] = featureValues;
            }
        });

        DataLayerService.sendInternalSearchEvent(gtm);
    }

    /**
     * Triggers the search box functionality.
     * It fetches and renders blog data based on the search query.
     * @async
     */
    async triggerSearchBox() {
        const query = this.getValueInput(this.searchTextSelector)?.trim();
        
        this.setValueInput(this.querySelector, query || "");
        this.jumpToPage = this.initIndex;
        this.replaceState();
        await this.fetchAndRenderBlogData();
        this.fireSearchGTM();
    }

    /**
     * Initializes filters based on the provided URL.
     * @param {string} url - The URL from which to extract query parameters.
     */
    initializeFilters(url: string) {
        const qryStr = url.split('?')[1];
        const qryObj = this.getQueryObject(qryStr);
        this.selectIdList = document.querySelector<HTMLElement>(this.hiddenDynamicDataSelector)?.getAttribute('data-selectidlist')?.split(";");
        this.selectCssClassList = document.querySelector<HTMLElement>(this.hiddenDynamicDataSelector)?.getAttribute('data-selectcssclasslist')?.split(";");

        //init select component
        this.searchTypeSelector?.init();
        this.sortingSelector?.init();

        //init filter select components
        this.selectIdList?.forEach((id, index) => {
            const item = document.querySelector<HTMLElement>(`#${id}`);

            if(item) {
                this.dropDownList.push(new Select(item));
            }
        });

        //search type dropdown change event handler
        this.searchTypeSelector?.dom.select.addEventListener('selectOption', () => {
            if (!this.clickClearFilter) {
                this.jumpToPage = this.initIndex;
                this.replaceState();
            }
        });

        //sorting dropdown change event handler
        this.sortingSelector?.dom.select.addEventListener('selectOption', () => {
            if (!this.clickClearFilter) {
                this.jumpToPage = this.initIndex;
                this.replaceState();
            }
        });

        //filter dropdowns change event handler
        this.dropDownList.forEach((item) => {
            item.init();
            item?.dom.select.addEventListener('selectOption', () => {
                this.replaceState();

                if (item.dom.select.id == "selectProductCategory") {
                    this.selectedCategories = item.selectedOptions;
                    const options = Array.from(item.dom.selectOptions?.querySelectorAll<HTMLElement>('.item') || []);
                    const optionsEnabled = options.filter((option) => !option.classList.contains('disabled'));

                    //if all options in product category are selected, all filter should be active
                    if (this.selectedCategories.length == optionsEnabled.length - 1) {
                        this.selectedCategories = [];
                    }

                    this.inactiveFilters();
                }
            });
        });

        // update selected feature filters
        if (qryObj && qryObj.features) {
            const filterPairs = qryObj.features.toString().split('|').map(function (p) {
                return p.split('=');
            });

            filterPairs.forEach((item) => {
                const dropdownId = 'select' + item[0].replace(/_/g, '');

                const dropdownCtr = this.dropDownList.find((item, index) => {
                    if (item.dom.select.id == dropdownId) return true;
                });

                const decodedValues = item[1].split(",").map(function (p) {
                    return p.replace(/_/g, ' ');
                });

                dropdownCtr?.selectOptionByValue(decodedValues);
                dropdownCtr?.hideSelectOpt();
            });
        }

        // fill-in query text
        if (qryObj && qryObj.query) {
            this.setValueInput(this.searchTextSelector, qryObj.query.toString());
            this.setValueInput(this.querySelector, qryObj.query.toString());
        }

        // update selected sorting option
        if (qryObj && qryObj.sorting) {
            this.selectedSort = Array.isArray(qryObj.sorting) ? qryObj.sorting : [qryObj.sorting];
            this.sortingSelector?.selectOptionByValue(this.selectedSort);
            this.sortingSelector?.hideSelectOpt();
        }

        // update selected matching option
        if (qryObj && qryObj.match) {
            this.selectedMatch = Array.isArray(qryObj.match) ? qryObj.match : [qryObj.match];
            this.searchTypeSelector?.selectOptionByValue(this.selectedMatch);
            this.searchTypeSelector?.hideSelectOpt();
        }

        const pgIdx = qryObj && Array.isArray(qryObj.pageNum) && qryObj.pageNum ? parseInt(qryObj.pageNum?.slice(0, 1).shift() || "") : this.initIndex;

        this.jumpToPage = pgIdx;
        this.replaceState();
    }

    /**
     * Converts a query string into an object.
     * @param {string} qryStr - The query string to convert.
     * @returns {Object} The converted query object.
     */
    getQueryObject(qryStr: string): { [key: string]: string | string[] } | null {
        if (!qryStr) return null;

        const nvPairs = qryStr.replace(/(^\?)/ig, '').split('&').map(function (p) {
            if (p.includes('features')) {
                return p.split(/=(.*)/s);
            }

            return p.split('=');
        });

        return nvPairs.reduce((obj, pair) => {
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
     * @returns {Array} The default locations.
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
     * Fires the Search GTM when accessing link directly.
     */
    fireSearchGTMWhenAccessLinkDirectly() {
        const data = this.getData();

        if (data.query || data.features) {
            this.fireSearchGTM();
        }
    }

    /**
     * Adds product click GTM data layer.
     */
    addProductClickGtmDataLayer() {
        document.querySelector<HTMLElement>(this.itemsPlaceholderSelector)?.querySelectorAll('a').forEach((item) => {
            item.addEventListener('click', (e: Event) => {
                //product tile and product image link clicked
                if (!item.classList.contains('btn')) {
                    DataLayerService.sendProductClickEvent({
                        productId: item.getAttribute('title'),
                        productURL: location.protocol + '//' + location.host + item.getAttribute('href'),
                        requestLocation: 'Listing page'
                    });
                }

                //buy now button clicked
                if (item.classList.contains('primary')) {
                    DataLayerService.sendBuyDirectEvent({
                        productId: item.getAttribute('data-productid'),
                        productURL: location.protocol + '//' + location.host + item.getAttribute('data-url'),
                        requestLocation: item.getAttribute('data-location')
                    });
                }
            });
        });
    }

    /**
     * Inactivates filters based on the selected categories.
     */
    inactiveFilters() {
        if (this.selectedCategories && this.selectedCategories.length > 0) {
            this.dropDownList.forEach((item) => {
                //reset state to active
                item.setDisabled(false);

                //get inactive categories from admin configuration
                let inactiveCategories = document.querySelector<HTMLElement>('#' + item.dom.select.id)?.getAttribute("data-inactivecategories");

                if (inactiveCategories != null) {
                    inactiveCategories = inactiveCategories.toLowerCase();

                    if (this.selectedCategories.length == 1) {
                        this.selectedCategories.forEach((cat) => {
                            const selectedText = cat.replace(/\s+/g, '-').toLowerCase();

                            if (inactiveCategories?.includes(selectedText)) {
                                item.setDisabled(true);
                            }
                        });
                    } else {
                        //If you select two (or more) product categories, only the categories that are inactive for both should be grayed out
                        let shouldInactiveDropdown = true;

                        this.selectedCategories.forEach((cat) => {
                            var selectedText = cat.replace(/\s+/g, '-').toLowerCase();

                            if (!inactiveCategories?.includes(selectedText)) {
                                shouldInactiveDropdown = false;

                                return false;
                            }
                        });

                        if (shouldInactiveDropdown) {
                            item.setDisabled(true);
                        }

                    }
                }
            });
        } else {
            this.dropDownList.forEach((item) => {
                item.setDisabled(false);
            });
        }
    }
}

const selectSort = document.querySelector<HTMLElement>(`#selectSort`);
const selectMatch = document.querySelector<HTMLElement>(`#selectMatch`);

const filterMarketPlaceListing = new FilterMarketPlaceListing({
    initIndex: 1,
    jumpToPage: 1,
    clickClearFilter: false,
    sortingSelector: selectSort && new Select(selectSort),
    searchTypeSelector: selectMatch && new Select(selectMatch),
    feedUrl: MARKET_PLACE_FEED_API,
    querySelector: "#hidQuery",
    outPlaceholderSelector: '.filtered-products',
    itemsPlaceholderSelector: '.contents-list',
    searchTextSelector: '#search-textfield',
    clearFiltersSelector: '#clearFilters',
    applyFiltersSelector: '#applyFilters',
    filterToggleOptionSelector: '#filterToggleOptions',
    searchButtonSelector: '#search-submitbutton',
    hiddenDynamicDataSelector: '#hidDynamicData',
    searchResultTotalSelector: '#search-result-total',
    pageSize: 12,
});

export default FilterMarketPlaceListing;
export { filterMarketPlaceListing };