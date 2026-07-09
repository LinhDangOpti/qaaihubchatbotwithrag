import handlebarsTemplate from "@handlebars/news-item-inlist.hbs";
import { globalizationUtil } from './globalization-util';
import Select from "@eds-modules/select";
import Calendar from "../../eds-modules/calendar";
import KeyboardNav from "../../eds-modules/keyboard-nav";
import { StateModel, listingPageExtension } from "./listing-page-extension";
import handlebars from "handlebars.runtime";
import { paginator } from './paginator';
import DataLayerService from "./helpers/dataLayerService";
import { loading } from './loading';
import { NEWS_FEED_API } from "./helpers/apiEndpoints";

interface FilteredNewsManagerConstructorModel {
  initIndex: number | string;
  jumpToPage: number | string;
  checkboxState?: string[];
  CalendarFrom?: Calendar;
  CalendarTo?: Calendar;
  clickClearFilter: boolean;
  langMeta: string;
  feedUrl: string;
  baseRSSUrl: string;
  outPlaceholderSelector: string;
  itemsPlaceholderSelector: string;
  categorySelector?: Select | null;
  locationSelector?: Select | null;
  fromDateSelector: string;
  toDateSelector: string;
  querySelector: string;
  searchTextSelector: string;
  searchButtonSelector: string;
  advancedSearchRowSelector: string;
  divFilterSelector: string;
  clearFiltersSelector: string;
  clearFiltersMobileSelector: string;
  applyFiltersSelector: string;
  applyFiltersMobileSelector: string;
  uiPath: string;
  pageSize: number | string;
  overlaySelector: string;
  rssLinkSelector: "#latest-news-feed";
  keyNavDateFrom: KeyboardNav;
  keyNavDateTo: KeyboardNav;
}

interface ResponseModel {
  Result?: boolean;
  Data: string[];
  Total: number | string;
}

handlebars.registerHelper("foreach", function (this: any, arr, options) {
  if (options.inverse && !arr.length)
      return options.inverse(this);

  return arr.map(function (item, index) {
      item.$index = index;
      item.$first = index === 0;
      item.$last = index === arr.length - 1;
      return options.fn(item);
  }).join('');
});

class FilteredNewsManager {
  initIndex: number | string;
  jumpToPage: number | string;
  checkboxState?: string;
  CalendarFrom?: Calendar;
  CalendarTo?: Calendar;
  clickClearFilter: boolean;
  langMeta: string;
  feedUrl: string;
  baseRSSUrl: string;
  outPlaceholderSelector: string;
  itemsPlaceholderSelector: string;
  categorySelector?: Select | null;
  locationSelector?: Select | null;
  fromDateSelector: string;
  toDateSelector: string;
  querySelector: string;
  searchTextSelector: string;
  searchButtonSelector: string;
  advancedSearchRowSelector: string;
  divFilterSelector: string;
  clearFiltersSelector: string;
  clearFiltersMobileSelector: string;
  applyFiltersSelector: string;
  applyFiltersMobileSelector: string;
  uiPath: string;
  pageSize: number | string;
  overlaySelector: string;
  rssLinkSelector: "#latest-news-feed";
  keyNavDateFrom: KeyboardNav;
  keyNavDateTo: KeyboardNav;
  emptyResultMessage?: string;
  emptyTypeFilterMessage?: string;
  invalidDateFormatMessage?: string;
  isNotOnPageLoad?: boolean;
  userMarket?: string;
  _clickApplyFilter?: boolean;

  constructor({
    initIndex,
    jumpToPage,
    clickClearFilter,
    langMeta,
    feedUrl,
    baseRSSUrl,
    outPlaceholderSelector,
    itemsPlaceholderSelector,
    categorySelector,
    locationSelector,
    fromDateSelector,
    toDateSelector,
    querySelector,
    searchTextSelector,
    searchButtonSelector,
    advancedSearchRowSelector,
    divFilterSelector,
    clearFiltersSelector,
    clearFiltersMobileSelector,
    applyFiltersSelector,
    applyFiltersMobileSelector,
    uiPath,
    pageSize,
    overlaySelector,
    rssLinkSelector,
  }: FilteredNewsManagerConstructorModel) {
    this.initIndex = initIndex;
    this.jumpToPage = jumpToPage;
    this.clickClearFilter = clickClearFilter;
    this.langMeta = langMeta;
    this.feedUrl = feedUrl;
    this.baseRSSUrl = baseRSSUrl;
    this.outPlaceholderSelector = outPlaceholderSelector;
    this.itemsPlaceholderSelector = itemsPlaceholderSelector;
    this.categorySelector = categorySelector;
    this.locationSelector = locationSelector;
    this.fromDateSelector = fromDateSelector;
    this.toDateSelector = toDateSelector;
    this.querySelector = querySelector;
    this.searchTextSelector = searchTextSelector;
    this.searchButtonSelector = searchButtonSelector;
    this.advancedSearchRowSelector = advancedSearchRowSelector;
    this.divFilterSelector = divFilterSelector;
    this.clearFiltersSelector = clearFiltersSelector;
    this.clearFiltersMobileSelector = clearFiltersMobileSelector;
    this.applyFiltersSelector = applyFiltersSelector;
    this.applyFiltersMobileSelector = applyFiltersMobileSelector;
    this.uiPath = uiPath;
    this.pageSize = pageSize;
    this.overlaySelector = overlaySelector;
    this.rssLinkSelector = rssLinkSelector;
    this.keyNavDateFrom = new KeyboardNav();
    this.keyNavDateTo = new KeyboardNav();
    this.emptyResultMessage = document.querySelector<HTMLElement>(this.outPlaceholderSelector)?.dataset.emptyresultmessage;
    this.emptyTypeFilterMessage = document.querySelector<HTMLElement>(this.outPlaceholderSelector)?.dataset.emptytypefiltermessage;
    this.invalidDateFormatMessage = document.querySelector<HTMLElement>(this.outPlaceholderSelector)?.dataset.invaliddateformatmessage;

    this.init();
  }

  /**
   * Initializes the FilteredNewsManager.
   */
  init() {
    this.registerListeners();
    this.initializeFilters(location.href);
    this.initPager();
    this.fireSearchGTMWhenAccessLinkDirectly();
  }

  /**
   * Registers event listeners for the FilteredNewsManager.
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

      const pCount = Math.max.apply(Math, num.length ? num : [0]);//find the highest value from them

      this.renderPager(pCount);
    }, false);

    document.querySelectorAll<HTMLElement>('#rowAdvancedSearch .inside-picker-icon').forEach((el) => {
      el.addEventListener('click', (event) => {
        event.preventDefault();

        const prevEl = el.previousElementSibling as HTMLInputElement;

        if(prevEl?.classList.contains('.date-picker')) {
          prevEl?.focus();
        }
      });
    });

    const clearFilterFunc = async (e: Event) => {
      e.preventDefault();
      await this.removeAllFilter();
      this.jumpToPage = this.initIndex;
      this.replaceState();

      if (this.checkFilterType()) {
        await this.fetchAndRenderBlogData();
        this.fireSearchGTM();
      }

      this.clickClearFilter = false;
    };

    document.querySelectorAll<HTMLElement>(this.clearFiltersSelector).forEach((el) => {
      el.addEventListener('click', (e: Event) => {
        this.clickClearFilter = true;
        clearFilterFunc(e);
      });
    });

    document.querySelectorAll<HTMLElement>(this.clearFiltersMobileSelector).forEach((el) => {
      el.addEventListener('click', (e: Event) => {
        this.clickClearFilter = true;
        clearFilterFunc(e);
      });
    });

    // get data when click to apply button
    document.querySelectorAll<HTMLElement>(this.applyFiltersSelector).forEach((el) => {
      el.addEventListener('click', async (e: Event) => {
        if (this.checkFilterType()) {
          this.clickClearFilter = false;
          this._clickApplyFilter = true;
          this.triggerSearchBox();
        }
      });
    });
    
    document.querySelectorAll<HTMLElement>(this.applyFiltersMobileSelector).forEach((el) => {
      el.addEventListener('click', async (e: Event) => {
        if (this.checkFilterType()) {
          this.clickClearFilter = false;
          this._clickApplyFilter = true;
          this.triggerSearchBox();
        }
      });
    });

    document.querySelectorAll<HTMLInputElement>(`${this.divFilterSelector} [type=checkbox]`).forEach((el) => {
      el.addEventListener('click', (evt: Event) => {
        // Check / uncheck the view all checkbox.
        const checkedItems = document.querySelectorAll<HTMLInputElement>(`${this.divFilterSelector} [type=checkbox]:checked`);
        const checkedItemsExcludeViewAll = Array.from(checkedItems).filter(item => item.value !== '1');
        const viewAllCheckbox = document.querySelector<HTMLInputElement>(`${this.divFilterSelector} [type=checkbox][value='1']`);
        const allItems = document.querySelectorAll<HTMLInputElement>(`${this.divFilterSelector} [type=checkbox]`);
        const allItemsExcludeViewAll = Array.from(allItems).filter(item => item.value !== '1');

        if (el.value != '1') {
          if (checkedItemsExcludeViewAll.length < 3) {
            viewAllCheckbox && (viewAllCheckbox.checked = false);
          } else {
            viewAllCheckbox && (viewAllCheckbox.checked = true);
          }
        } else {
          // Check / uncheck all other checkboxes
          allItemsExcludeViewAll.forEach(child => {
            child.checked = el.checked;
          });
        }

        // Determine if a reload is needed
        const checkboxValues = this.joinElementValues(`${this.divFilterSelector} [type=checkbox]:checked`);

        this.replaceState();

        // If no checkbox is selected => display type filters empty message
        if (checkboxValues == undefined || checkboxValues == '') {
          paginator.renderPages(0, 0, 0);
          document.querySelectorAll<HTMLElement>(this.itemsPlaceholderSelector).forEach(el => {
            el.innerHTML = '<div class="row">' + decodeURI(this.emptyTypeFilterMessage + '</div>');
          });
        }

        this.checkboxState = checkboxValues;
      });
    });

    // Attach event to search button & search text box
    document.querySelectorAll<HTMLElement>(this.searchButtonSelector).forEach(el => {
      el.addEventListener('click', () => {
        if (this.checkFilterType()) {
          this.triggerSearchBox();
        }
      });
    });

    document.querySelectorAll<HTMLInputElement>(this.searchTextSelector).forEach(el => {
      el.addEventListener('keypress', (e: KeyboardEvent) => {
        if (e.key === 'Enter' && this.checkFilterType()) {
          this.triggerSearchBox();
        }
      });
    });

    // Prevent paging <a> tag from redirect on JavaScript enabled browser
    document.querySelectorAll<HTMLInputElement>(".pagination .paging-anchor").forEach(el => {
      el.addEventListener('click', (evt: Event) => {
        const target = evt.target as HTMLElement;

        if (target.tagName === 'SPAN') {
          evt.preventDefault();
        }
      });
    });

    // listen select change and update state
    this.categorySelector?.dom.select.addEventListener('selectOption', () => {
      this.replaceState();
    });
    this.locationSelector?.dom.select.addEventListener('selectOption', () => {
      this.replaceState();
    });

    // listen calendar change and update state
    this.CalendarFrom?.onChange(() => {
      this.replaceState();
    });
    this.CalendarTo?.onChange(() => {
      this.replaceState();
    });
  }

  /**
   * Triggers the search box.
   *
   * @async
   */
  async triggerSearchBox() {
    const query = document.querySelector<HTMLInputElement>(this.searchTextSelector)?.value.trim();

    document.querySelectorAll<HTMLInputElement>(this.searchTextSelector).forEach((el) => {
      el.value = query || "";
    });

    const prevQuery = document.querySelector<HTMLInputElement>(this.querySelector)?.value;
    let isGetData = false;

    if (prevQuery !== query) {
      isGetData = true;
      document.querySelectorAll<HTMLInputElement>(this.querySelector).forEach((el) => {
        el.value = query || "";
      });
    }

    // Need get data when click to apply button
    if(this._clickApplyFilter) {
      isGetData = true;
      this._clickApplyFilter = false; // reset value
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
   * Removes all filters.
   *
   * @async
   */
  async removeAllFilter() {
    document.querySelectorAll<HTMLInputElement>(this.searchTextSelector).forEach((el) => {
      el.value = '';
    });
    document.querySelectorAll<HTMLInputElement>(this.querySelector).forEach((el) => {
      el.value = '';
    });

    this.categorySelector?.onResetForm();
    this.locationSelector?.onResetForm();

    //Reset to radio button to View all
    const viewAll = document.querySelectorAll<HTMLInputElement>(`${this.divFilterSelector} [type=checkbox]`)[0];

    if (viewAll.checked === false) {
      document.querySelectorAll<HTMLInputElement>(`${this.divFilterSelector} [type=checkbox]`).forEach((el) => {
        el.checked = true;
      });
    }

    // Clear date pickers
    this.CalendarFrom?.updateOptions({ endDate: new Date() });
    this.CalendarFrom?.updateOptions({ selectedDate: null });
    this.CalendarFrom?.updateOptions({ activeDate: new Date() });
    this.CalendarTo?.updateOptions({ startDate: null });
    this.CalendarTo?.updateOptions({ selectedDate: null });
    this.CalendarTo?.updateOptions({ activeDate: new Date() });

    document.querySelectorAll<HTMLInputElement>(".date-picker .input-field").forEach((el) => {
      el.value = '';
    });
  }

  /**
   * Initializes filters based on the provided URL.
   *
   * @param {string} url - The URL to parse for filter initialization.
   */
  initializeFilters(url: string) {
    const qryStr = url.split('?')[1];
    const qryObj = this.getQueryObject(qryStr);

    // init select component
    this.categorySelector?.init();
    this.locationSelector?.init();

    if (qryObj && qryObj.cats) {
      this.categorySelector?.selectOptionByValue(Array.isArray(qryObj.cats) ? qryObj.cats : [qryObj.cats]);
      this.categorySelector?.hideSelectOpt();
    }

    // if query has no location then use default locations
    const locs = qryObj && qryObj.locs ? qryObj.locs : this.getDefaultLocations();
    if (locs.length) {
      this.locationSelector?.selectOptionByValue(Array.isArray(locs) ? locs : [locs]);
      this.locationSelector?.hideSelectOpt();
    }

    // fill-in query text
    if (qryObj && qryObj.query) {
      document.querySelectorAll<HTMLInputElement>(this.searchTextSelector).forEach((el) => {
        el.value = qryObj.query.toString();
      });
      document.querySelectorAll<HTMLInputElement>(this.querySelector).forEach((el) => {
        el.value = qryObj.query.toString();
      });
    }

    // fill-in type filters
    if (qryObj && qryObj.typeFilters) {
      if (qryObj.typeFilters.length) {
        document.querySelectorAll<HTMLInputElement>(`${this.divFilterSelector} [type=checkbox]`).forEach((el) => {
          el.checked = false;

          if (qryObj.typeFilters.indexOf(el.value) != -1) {
            el.checked = true;
          }
        });
      } else {
        document.querySelectorAll<HTMLInputElement>(`${this.divFilterSelector} [type=checkbox]`).forEach((el) => {
          el.checked = true;
        });
      }
    }

    this.checkboxState = this.joinElementValues(`${this.divFilterSelector} [type=checkbox]:checked`);

    // fill-in date filters
    if (qryObj && qryObj.fromDate) {
      document.querySelectorAll<HTMLInputElement>(this.fromDateSelector).forEach((el) => {
        el.value = qryObj.fromDate.toString();
      });
    }

    if (qryObj && qryObj.toDate) {
      document.querySelectorAll<HTMLInputElement>(this.toDateSelector).forEach((el) => {
        el.value = qryObj.toDate.toString();
      });
    }

    const pgIdx = qryObj && Array.isArray(qryObj.pageNum) && qryObj.pageNum ? parseInt(qryObj.pageNum.slice(0, 1).shift() || "1") : this.initIndex;
    this.jumpToPage = pgIdx;

    // init calendar
    this.initCalendar(qryObj);
    this.replaceState();
  }

  /**
   * Initializes the calendar component.
   *
   * @param {Object} ObjParams - The parameters for calendar initialization.
   */
  initCalendar(ObjParams: { [key: string]: string | string[] } | null) {
    const optionsFrom = {
      id: 'calendar-from',
      language: 'en',
      showWeeks: false,
      selectedDate: !ObjParams ? null : ObjParams.fromDate ? new Date(ObjParams.fromDate as string) : null,
      endDate: !ObjParams ? new Date() : ObjParams.toDate ? new Date(ObjParams.toDate as string) : new Date()
    }

    var optionsTo = {
      id: 'calendar-to',
      language: 'en',
      showWeeks: false,
      selectedDate: !ObjParams ? null : ObjParams.toDate ? new Date(ObjParams.toDate as string) : null,
      startDate: !ObjParams ? null : ObjParams.fromDate ? new Date(ObjParams.fromDate as string) : null,
      endDate: new Date()
    }

    this.CalendarFrom = new Calendar(optionsFrom);
    this.CalendarTo = new Calendar(optionsTo);

    this.CalendarFrom.init();
    this.CalendarTo.init();

    // End init Calendar
    this.CalendarFrom.onChange((event) => {
      this.CalendarTo?.updateOptions({ startDate: event.date });
    });

    this.CalendarTo.onChange((event) => {
        this.CalendarFrom?.updateOptions({ endDate: event.date || new Date() });
    });

    this.keyNavDateFrom.init(
      document.querySelector('#calendar-from'),
      'td, .icon, .input-field',
      { delimiter: '.controls, tbody tr', openClass: 'isVisible', navFlow: 'row', ignore: '.icon-cross' }
    );
    this.keyNavDateTo.init(
      document.querySelector('#calendar-to'),
      'td, .icon, .input-field',
      { delimiter: '.controls, tbody tr', openClass: 'isVisible', navFlow: 'row', ignore: '.icon-cross' }
    );

    document.querySelectorAll<HTMLElement>('#calendar-from .popup').forEach((el) => {
      el.addEventListener('DOMSubtreeModified', (event: Event) => {
        event.preventDefault();
        event.stopPropagation();
        event.stopImmediatePropagation();
        this.keyNavDateFrom.updateMapComponent();
      });
    });

    document.querySelectorAll<HTMLElement>('#calendar-to .popup').forEach((el) => {
      el.addEventListener('DOMSubtreeModified', (event: Event) => {
        event.preventDefault();
        event.stopPropagation();
        event.stopImmediatePropagation();
        this.keyNavDateTo.updateMapComponent();
      });
    });
  }

  /**
   * Returns the default locations.
   *
   * @returns {string[]} The default locations.
   */
  getDefaultLocations() {
    if (listingPageExtension.isDisableLocationDetect()) {
      return [];
    }

    const gMarketId = document.querySelector<HTMLElement>(this.outPlaceholderSelector)?.dataset.globalMarketId + ''; // change the value to string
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
   * Returns an object representing the query parameters in the provided string.
   *
   * @param {string} qryStr - The query string to parse.
   * @returns {Object} An object representing the query parameters.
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
   * Initializes the pager by finding all pages and rendering the pager with the maximum page number.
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
   * Renders the pager with the given page count.
   *
   * @param {number} pCount - The total number of pages.
   */
  renderPager(pCount: number) {
    paginator.initialRenderPages(parseInt(`${this.jumpToPage}`), pCount, this.pagerChangeHandler.bind(this));
  }

  /**
   * Handles the change of the pager. Fetches and renders blog data, replaces the state, and scrolls to the top or to a scroll anchor.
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
      
      (anchorElement as HTMLElement)?.focus();
    }
  }

  /**
   * Fetches and renders blog data. Adds a loading state, fetches the blog data, renders it, and then removes the loading state.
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
   * Renders blog data in the given content area.
   *
   * @param {ResponseModel} data - The blog data to render.
   * @param {HTMLElement} contentArea - The area to render the blog data in.
   */
  renderBlogData(data: ResponseModel, contentArea: HTMLElement) {
    const itemsPlaceholder = contentArea.querySelectorAll<HTMLElement>(this.itemsPlaceholderSelector);

    // Clear all data in the placeholder
    itemsPlaceholder.forEach(el => {
      el.innerHTML = '';
    });

    // Append new data
    if (data.Result && data.Data.length) {
        // Set the available language message
        const availableLanguageMessage = document.querySelector<HTMLElement>(this.outPlaceholderSelector)?.dataset.availablelanguagemessage;
        const newData = {
          ...data,
          languageAvailable: availableLanguageMessage
        }

        itemsPlaceholder.forEach(el => {
          el.innerHTML = handlebarsTemplate(newData)
        });

        window.debounceInitAiWatermarkIcon?.apply(window);
        // render pagination
        const pCount = Math.ceil(parseInt(`${data.Total}`) / parseInt(`${this.pageSize}`));

        paginator.renderPages(parseInt(`${this.jumpToPage}`), pCount, parseInt(`${data.Total}`), this.pagerChangeHandler.bind(this));
    } else {
      paginator.renderPages(0, 0, 0);
      itemsPlaceholder.forEach(el => {
        el.innerHTML = '<div class="row">' + decodeURI(this.emptyResultMessage + '</div>');
      });
    }
  }

  /**
   * Fetches blog data from the feed URL.
   *
   * @returns {Promise<ResponseModel>} The fetched blog data.
   * @async
   */
  async fetchBlogData() {
    const data = this.getData();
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
   * Replaces the state with the current data.
   */
  replaceState() {
    let obj = this.getData();

    obj = globalizationUtil.deleteNullOrEmptyObjectAttribute(obj);

    // Todo re-check: remove lang, pageSize and pageNum if in the first page
    if (obj.hasOwnProperty('pageSize')) delete obj["pageSize"];
    if (obj.hasOwnProperty('lang')) delete obj["lang"];
    if (obj.hasOwnProperty('pageNum') && typeof obj['pageNum'] === 'number' && obj['pageNum'] <= 1) delete obj["pageNum"];

    // generate query for RSS feed link (exclude date filter)
    var objRssLink = Object.assign({}, obj);
    if (objRssLink.hasOwnProperty('fromDate')) delete objRssLink["fromDate"];
    if (objRssLink.hasOwnProperty('toDate')) delete objRssLink["toDate"];

    // build query from the valued filters

    const urlData = listingPageExtension.buildListingPageQuery(obj, this.baseRSSUrl);

    document.querySelector<HTMLAnchorElement>(this.rssLinkSelector)?.setAttribute("href", urlData.rssQuery);

    //when clear filter button clicked, set rel=follow for RSS feed url otherwise set rel=nofollow
    const viewAllCheckbox = document.querySelectorAll<HTMLInputElement>(`${this.divFilterSelector} [type=checkbox]`)[0];
    
    if(!obj.query && !obj.cats && !obj.locs && !obj.fromDate && !obj.toDate && viewAllCheckbox.checked == true)
      listingPageExtension.setAttributeElement(this.rssLinkSelector, 'rel', 'follow');
    else{
      listingPageExtension.setAttributeElement(this.rssLinkSelector, 'rel', 'nofollow');
    }
    
    history.replaceState(null, document.title, urlData.historyUrl);
  }

  /**
   * Fires a search GTM event if the page was accessed directly via a link.
   */
  fireSearchGTMWhenAccessLinkDirectly() {
    const data = this.getData();

    if (
      data.query ||
      this.categorySelector?.selectedOptions.length ||
      this.locationSelector?.selectedOptions.length ||
      (data.fromDate != undefined && data.fromDate != "") ||
      (data.toDate != undefined && data.toDate != "")
    ) {
      this.fireSearchGTM();
    }
  }

  /**
   * Fires a search GTM event.
   */
  fireSearchGTM() {
    const data = this.getData();
    const pageName = document.querySelector<HTMLElement>(this.outPlaceholderSelector)?.dataset.pageName;
    const selectedCategories = this.categorySelector?.selectedOptions.join(',');
    const selectedLocations = this.locationSelector?.selectedOptions.join(',');
    const typeFilters = this.joinElementTexts(`${this.divFilterSelector} [type=checkbox]:checked`);
    let filterDate = false;

    if (
      (data.fromDate != undefined && data.fromDate != "") ||
      (data.toDate != undefined && data.toDate != "")
    )
      filterDate = true;

    DataLayerService.sendInternalSearchEvent({
      'searchPage': pageName,
      'searchTerm': data.query,
      'filterCategory': selectedCategories,
      'filterLocation': selectedLocations,
      'filterDate': filterDate,
      'filterNewstype': typeFilters
    });
  }

  /**
   * Gets the current state data.
   *
   * @returns {StateModel} The current state data.
   */
  getData(): StateModel {
    let disableLocationDetect = false;

    if (!this.isNotOnPageLoad) {
      this.isNotOnPageLoad = true;
    } else {
      disableLocationDetect = true;
    }

    const catIds = this.categorySelector?.selectedOptions;
    const locIds = this.locationSelector?.selectedOptions;
    const query = document.querySelector<HTMLInputElement>(this.querySelector)?.value;
    const fromDate = document.querySelector<HTMLInputElement>(this.fromDateSelector)?.value;
    const toDate = document.querySelector<HTMLInputElement>(this.toDateSelector)?.value;
    const typeFilters = this.joinElementValues(`${this.divFilterSelector} [type=checkbox]:checked`);
    const filterData = {
        typeFilters: typeFilters,
        query: query,
        cats: catIds ? catIds.join(',') : '',
        locs: locIds ? locIds.join(',') : '',
        fromDate: fromDate,
        toDate: toDate,
        lang: document.documentElement.lang,
        pageSize: this.pageSize,
        pageNum: this.jumpToPage,
        disableLocationDetect,
    };

    return filterData;
  }

  /**
   * Joins the values of the elements matching the given selector into a comma-separated string.
   *
   * @param {string} selector - The selector to match elements with.
   * @returns {string} The joined element values.
   */
  joinElementValues(selector: string) {
    const values: string[] = [];

    document.querySelectorAll<HTMLInputElement>(selector).forEach((element: HTMLInputElement) => {
      values.push(element.value);
    });

    return values.join(",");
  }

  /**
   * Joins the text content of the elements matching the given selector into a comma-separated string.
   *
   * @param {string} selector - The selector to match elements with.
   * @returns {string} The joined element texts.
   */
  joinElementTexts(selector: string) {
    const values: string[] = [];
    const elements = document.querySelectorAll<HTMLInputElement>(selector);

    // All checkboxes are checked
    if (elements.length == 4) {
      return elements[0].dataset.displayText;
    }

    elements.forEach((element: HTMLInputElement) => {
      values.push(element.dataset.displayText || "");
    });

    return values.join(",");
  }

  /**
   * Checks if any filter type checkboxes are checked.
   *
   * @returns {boolean} True if any filter type checkboxes are checked, false otherwise.
   */
  checkFilterType() {
    var checkboxValues = this.joinElementValues(`${this.divFilterSelector} [type=checkbox]:checked`);

    return checkboxValues != undefined && checkboxValues !== "";
  }
}

const selectCategory = document.querySelector<HTMLElement>('#selectCategory');
const categoryPills = document.querySelector<HTMLElement>('#categoryPills');
const selectLocation = document.querySelector<HTMLElement>('#selectLocation');
const locationPills = document.querySelector<HTMLElement>('#locationPills');

const filteredNewsManager = new FilteredNewsManager({
  initIndex: 1,
  jumpToPage: 1,
  langMeta: "html",
  feedUrl: NEWS_FEED_API,
  baseRSSUrl: "feed",
  outPlaceholderSelector: '.filtered-news',
  itemsPlaceholderSelector: '.news-list',
  categorySelector: selectCategory && new Select(selectCategory, categoryPills),
  locationSelector: selectLocation && new Select(selectLocation, locationPills),
  fromDateSelector: '#dtFrom',
  toDateSelector: '#dtTo',
  querySelector: "#hidQuery",
  searchTextSelector: '#txtSearch',
  searchButtonSelector: '#btnSearch',
  advancedSearchRowSelector: '#rowAdvancedSearch',
  divFilterSelector: '#divFilterSelection',
  clearFiltersSelector: '#clearFilters',
  clearFiltersMobileSelector: '#clearFiltersMobile',
  applyFiltersSelector: '#applyFilters',
  applyFiltersMobileSelector: '#applyFiltersMobile',
  uiPath: window['uibasepath'],
  pageSize: 9,
  overlaySelector: ".latest-news-page",
  rssLinkSelector: "#latest-news-feed",
  clickClearFilter: false,
  keyNavDateFrom: new KeyboardNav(),
  keyNavDateTo: new KeyboardNav(),
});

export default FilteredNewsManager;
export { filteredNewsManager }