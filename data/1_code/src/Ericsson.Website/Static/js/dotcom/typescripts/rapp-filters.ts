import { globalizationUtil } from './globalization-util';
import handlebarsTemplate from "@handlebars/rapp-product-inlist.hbs";
import Select from "@eds-modules/select";
import { StateModel } from "./listing-page-extension";
import { paginator } from './paginator';
import { RAPP_GET_PRODUCTS_API, RAPP_GET_FILTERS_API } from './helpers/apiEndpoints';
import { loading } from './loading';

interface RAppFiltersConfigModel{
    initIndex: number | string;
    jumpToPage: number | string;
    isClearFilterClicked: boolean;
    sortingSelector?: Select | null;
    searchTypeSelector?: Select | null;
    searchTextSelector: string;
    querySelector: string;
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
    productCountApiUrl?: string;
}

interface ProductSearchResponseModel {
    Result?: boolean;
    Data: string[];
    Total: number | string;
}

interface RAppFilterValueModel {
    Key: string;
    Value: number;
}

interface RAppFilterModel {
    Name: string;
    Values: RAppFilterValueModel[];
}

interface RAppFilterCountsResultModel {
    Items: RAppFilterModel[];
}

class RAppFilters {
    initIndex: number | string;
    jumpToPage: number | string;
    isClearFilterClicked: boolean;
    sortingSelector?: Select | null;
    searchTypeSelector?: Select | null;
    searchTextSelector: string;
    querySelector: string;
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
    productCountApiUrl?: string;
    
    constructor({
        initIndex,
        jumpToPage,
        isClearFilterClicked,
        sortingSelector,
        searchTypeSelector,
        searchTextSelector,
        querySelector,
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
        productCountApiUrl
    } : RAppFiltersConfigModel) {
        this.initIndex = initIndex;
        this.jumpToPage = jumpToPage;
        this.isClearFilterClicked = isClearFilterClicked;
        this.sortingSelector = sortingSelector;
        this.searchTypeSelector = searchTypeSelector;
        this.searchTextSelector = searchTextSelector;
        this.querySelector = querySelector;
        this.outPlaceholderSelector = outPlaceholderSelector;
        this.clearFiltersSelector = clearFiltersSelector;
        this.applyFiltersSelector = applyFiltersSelector;
        this.searchButtonSelector = searchButtonSelector;
        this.pageSize = pageSize;
        this.feedUrl = feedUrl;
        this.itemsPlaceholderSelector = itemsPlaceholderSelector;
        this.selectedCategories = [];
        this.dropDownList = [];
        this.selectedSort = ["relevance"];
        this.selectedMatch = ["any"];
        this.filterToggleOptionSelector = filterToggleOptionSelector;
        this.hiddenDynamicDataSelector = hiddenDynamicDataSelector;
        this.searchResultTotalSelector = searchResultTotalSelector;
        this.productCountApiUrl = productCountApiUrl;
        
        this.init();
    }
    
    alreadyFetchedFilterUrl: string = ""; 
    
    init() {
        this.registerListeners();
        this.initFilters(location.href);
        this.initPager();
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

    // Adds the loading indicator.
    addLoading() {
        loading.show();
    }

    // Removes the loading indicator.
    removeLoading() {
        setTimeout(() => {
            loading.hide();
        }, 300);
    }

    async fetchAndRenderProduct() {
        try {
            this.addLoading();

            const data = await this.fetchProductData();
            this.renderProductData(data);
        } catch (error) {
            this.handleProductError(error);
        } finally {
            this.removeLoading();

            import("../../eds-modules/modal").then((module) => {
                module.default.init();
            });
        }
    }

    async fetchProductData(): Promise<ProductSearchResponseModel> {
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
        const json: ProductSearchResponseModel = await response.json();

        return json;
    }

    renderProductData(data: ProductSearchResponseModel) {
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

        } else {
            paginator.renderPages(0, 0, 0);
            itemsPlaceholder?.forEach((el) => {
                el.innerHTML = decodeURI(this.emptyResultMessage || "");
            });
            searchResultTotalPlaceholder?.forEach((el) => {
                el.innerHTML = "0" + " " + el.getAttribute('data-messagetemplate');
            });
        }
    }

    /**
     * Handles pager change.
     * @param {number} p - The page number.
     * @returns {Promise<void>}
     */
    async pagerChangeHandler(p) {
        this.jumpToPage = p;

        await this.fetchAndRenderProduct();

        this.syncFiltersToUrl();

        // scroll to a scroll anchor or to top if no anchor defined
        if(!paginator.keepFocus) {
            const anchorSelector = document.querySelector(this.outPlaceholderSelector)?.getAttribute('data-scrollanchor');
            const anchorElement = anchorSelector && document.querySelector<HTMLElement>(anchorSelector);

            if (anchorElement) {
                const headerOffset = 60; // Height of the fixed header
                const elementPosition = anchorElement.getBoundingClientRect().top;
                const offsetPosition = elementPosition + window.scrollY - headerOffset;

                window.scrollTo({
                    top: offsetPosition,
                    behavior: 'smooth'
                });

                anchorElement.focus({ preventScroll: true });
            } else {
                window.scrollTo({ top: 0, behavior: 'smooth' });
            }
        }
    }
    
    /**
     * Handles product error.
     * @param {Error} error - The error to handle.
     */
    handleProductError(error) {
        console.log('Error: ' + JSON.stringify(error));
    }
    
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
            }

            if (this.sortingSelector?.selectedOptions[0] !== "badge") {
                this.sortingSelector?.selectOptionByValue(["badge"]);
                this.sortingSelector?.hideSelectOpt();
                changed = true;
            }

            //reset result & page index
            if (changed === true) {
                this.jumpToPage = this.initIndex;
                this.syncFiltersToUrl();
                await this.fetchAndRenderProduct();
                await this.fetchAndUpdateFilters();
            }

            this.isClearFilterClicked = false;
        }

        document.querySelectorAll(this.clearFiltersSelector).forEach((el) => {
            el.addEventListener('click', (e: Event) => {
                this.isClearFilterClicked = true;
                clearFilterFunc(e);
            });
        });

        document.querySelectorAll<HTMLElement>(this.filterToggleOptionSelector).forEach((el) => {
            el.addEventListener('click', (e: Event) => {
                e.preventDefault();
                el.closest('.filter-rapp-wrap__form')?.classList.toggle('show-options');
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
            this.syncFiltersToUrl();
        });
        this.searchTypeSelector?.dom.select.addEventListener('selectOption', () => {
            this.syncFiltersToUrl();
        });
    }

    renderPager(pCount: number) {
        paginator.initialRenderPages(parseInt(`${this.jumpToPage}`), pCount, this.pagerChangeHandler.bind(this));
    }

    emptySelector(selector: string) {
        document.querySelectorAll<HTMLElement>(selector).forEach(function (el: HTMLElement) {
            el.innerHTML = '';
        });
    }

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
     * Synchronizes the current filter, search, and pagination state into the browser URL
     * without triggering a page reload.
     *
     * Collects the active form state (search text, selected filters, sort order, match type,
     * and page number), strips empty, irrelevant, or default values (lang, pageSize, pageNum <= 1),
     * then encodes the remainder as a query string and writes it to the address bar using
     * `history.replaceState`. This allows users to copy, share, or bookmark a URL that
     * reflects their current selections.
     */
    syncFiltersToUrl() {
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

        history.replaceState(null, document.querySelector('title')?.innerHTML || "", decodeURIComponent(query));
    }

    /**
     * Get selected data in form such as: search text, sort, filters...
     * @returns {StateModel} The data.
     */
    getData(): StateModel {
        const query = this.getValueInput(this.searchTextSelector);
        const sortingId = this.sortingSelector?.selectedOptions;
        const matchId = this.searchTypeSelector?.selectedOptions;
        let features = '';

        this.dropDownList.forEach((item, index) => {
            if (item?.selectedOptions.length > 0) {
                const filterKey = document.querySelector(`#${item.dom.select.id}`)?.getAttribute('data-featurename')?.replace(/\s+/g, '_');
                const filterValues = encodeURIComponent(item.selectedOptions.join(',').replace(/\s+/g, '_'));

                if (features == '') {
                    features += filterKey + '=' + filterValues;
                } else {
                    features += '|' + filterKey + '=' + filterValues;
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
     * Triggers the search box functionality.
     * It fetches and renders blog data based on the search query.
     * @async
     */
    async triggerSearchBox() {
        const query = this.getValueInput(this.searchTextSelector)?.trim();

        this.setValueInput(this.querySelector, query || "");
        this.jumpToPage = this.initIndex;
        this.syncFiltersToUrl();
        await this.fetchAndRenderProduct();
    }

    /**
     * Initializes filters based on the provided URL.
     * @param {string} url - The URL from which to extract query parameters.
     */
    initFilters(url: string) {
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
            if (!this.isClearFilterClicked) {
                this.jumpToPage = this.initIndex;
                this.syncFiltersToUrl();
            }
        });

        //sorting dropdown change event handler
        this.sortingSelector?.dom.select.addEventListener('selectOption', () => {
            if (!this.isClearFilterClicked) {
                this.jumpToPage = this.initIndex;
                this.syncFiltersToUrl();
            }
        });

        //filter dropdowns change event handler
        this.dropDownList.forEach((item) => {
            item.init();
            item?.dom.select.addEventListener('selectOption', () => {
                this.syncFiltersToUrl();
                if(!this.isClearFilterClicked){
                    this.fetchAndUpdateFilters();    
                } 
            });
        });

        // update selected feature filters
        if (qryObj?.features) {
            const filterPairs = qryObj.features.toString().split('|').map(function (p) {
                return p.split('=');
            });

            filterPairs.forEach((item) => {
                const dropdownId = 'select' + item[0].replaceAll(/_/g, '');

                const dropdownCtr = this.dropDownList.find((item, index) => {
                    if (item.dom.select.id == dropdownId) return true;
                });

                const decodedValues = item[1].split(",").map(function (p) {
                    return p.replaceAll(/_/g, ' ');
                });

                dropdownCtr?.selectOptionByValue(decodedValues);
                dropdownCtr?.hideSelectOpt();
            });
        }

        // fill-in query text
        if (qryObj?.query) {
            this.setValueInput(this.searchTextSelector, qryObj.query.toString());
            this.setValueInput(this.querySelector, qryObj.query.toString());
        }

        // update selected sorting option
        if (qryObj?.sorting) {
            this.selectedSort = Array.isArray(qryObj.sorting) ? qryObj.sorting : [qryObj.sorting];
            this.sortingSelector?.selectOptionByValue(this.selectedSort);
            this.sortingSelector?.hideSelectOpt();
        }

        // update selected matching option
        if (qryObj?.match) {
            this.selectedMatch = Array.isArray(qryObj.match) ? qryObj.match : [qryObj.match];
            this.searchTypeSelector?.selectOptionByValue(this.selectedMatch);
            this.searchTypeSelector?.hideSelectOpt();
        }

        const pageIndex = qryObj && Array.isArray(qryObj.pageNum) && qryObj.pageNum 
            ? parseInt(qryObj.pageNum?.slice(0, 1).shift() || "") 
            : this.initIndex;

        this.jumpToPage = pageIndex;
        this.syncFiltersToUrl();
    }

    /**
     * Converts a query string into an object.
     * @param {string} qryStr - The query string to convert.
     * @returns {Object} The converted query object.
     */
    getQueryObject(qryStr: string): { [key: string]: string | string[] } | null {
        if (!qryStr) return null;

        const nvPairs = qryStr.replaceAll(/(^\?)/ig, '').split('&').map(function (p) {
            if (p.includes('filters')) {
                return p.split(/=(.*)/s);
            }

            return p.split('=');
        });

        return nvPairs.reduce((obj, pair) => {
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
     * Fetches updated product counts based on current selection
     * and updates each dropdown option's displayed count.
     */
    async fetchAndUpdateFilters(): Promise<void> {
        if (!this.productCountApiUrl) return;

        try {
            const { features } = this.getData();
            const params = new URLSearchParams();

            if (features) {
                params.set('features', String(features));
            }

            const rAppProductCountBySelectedFilterUrl: string = `${this.productCountApiUrl}?${params.toString()}`;
            
            /**
             * TODO: Fix the root cause of the looping issue caused by clickedOutside
             * Because of clickedOutside event of EDS Select, it causes looping issue then the duplicate calls occur
             * so added check to avoid duplicate call for the same filter selection. 
             */
            if(rAppProductCountBySelectedFilterUrl == this.alreadyFetchedFilterUrl)
                return;

            this.alreadyFetchedFilterUrl = rAppProductCountBySelectedFilterUrl;
            
            const response = await fetch(rAppProductCountBySelectedFilterUrl);
            
            if (!response.ok) return;

            const result: RAppFilterCountsResultModel = await response.json();
            this.updateFilterValueProductCounts(result.Items ?? []);
        } catch (error) {
            console.log('Error fetching filter counts: ' + JSON.stringify(error));
        }
    }

    /**
     * Updates the text content of each dropdown option with the new product count.
     * @param filters - Filter data returned from the API.
     */
    updateFilterValueProductCounts(filters: RAppFilterModel[]) {
        filters.forEach(filter => {
            // Match the same naming convention used in the Razor view
            const filterName = filter.Name.replaceAll(/\s+/g, '');
            const optionsList = document.querySelector(`#options-list-select${filterName}`);

            if (!optionsList) return;

            filter.Values.forEach(({ Key, Value }) => {
                const checkboxEl = optionsList.querySelector<HTMLElement>(`.item input[value="${Key}"]`);

                if (checkboxEl) {
                    const labelEl = optionsList.querySelector<HTMLElement>(`.item label[for="${checkboxEl.id}"]`);
                    
                    if(labelEl){
                        labelEl.textContent = `${Key} (${Value})`;    
                    }
                }
            });
        });
    }
}

const selectSort = document.querySelector<HTMLElement>(`#selectSort`);
const selectMatch = document.querySelector<HTMLElement>(`#selectMatch`);

const rappFilters = new RAppFilters({
    initIndex: 1,
    jumpToPage: 1,
    isClearFilterClicked: false,
    sortingSelector: selectSort && new Select(selectSort),
    searchTypeSelector: selectMatch && new Select(selectMatch),
    feedUrl: RAPP_GET_PRODUCTS_API,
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
    productCountApiUrl: RAPP_GET_FILTERS_API
});

export default RAppFilters;
export { rappFilters };