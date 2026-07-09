import { globalizationUtil } from "./globalization-util";
import handlebarsTemplate from "@handlebars/genericpage-inlist.hbs";
import Select from "@eds-modules/select";
import KeyboardNav from "@eds-modules/keyboard-nav";
import Calendar from "@eds-modules/calendar";
import { StateModel, listingPageExtension } from "./listing-page-extension";
import "./string-extensions";
import { loading } from "./loading";
import { paginator } from "./paginator";
import { GENERIC_LIST_MANAGER_API } from "./helpers/apiEndpoints";
import DataLayerService from "./helpers/dataLayerService";
import handlebars from "handlebars.runtime";

interface responseModel {
  Result?: boolean;
  Data: string[];
  Total: number | string;
}

interface GenericListManagerConfigModel {
  langMeta: string;
  feedUrl: string;
  baseRSSUrl: string;
  outPlaceholderSelector: string;
  itemsPlaceholderSelector: string;
  fromDateSelector: string;
  toDateSelector: string;
  querySelector: string;
  searchTextSelector: string;
  searchButtonSelector: string;
  divFilterSelector: string;
  clearFiltersSelector: string;
  clearFiltersMobileSelector: string;
  applyFiltersSelector: string;
  applyFiltersMobileSelector: string;
  uiPath: string;
  pageSize: number | string;
  overlaySelector: string;
  rssLinkSelector: string;
  jumpToPage: number | string;
  clickClearFilter: boolean;
  rssLinkSelectorRssPodcast: string;
  keyNavDateFrom: KeyboardNav;
  keyNavDateTo: KeyboardNav;
  firstPageNo: number;
}

class GenericListManager {
  langMeta: string;
  feedUrl: string;
  baseRSSUrl: string;
  outPlaceholderSelector: string;
  itemsPlaceholderSelector: string;
  fromDateSelector: string;
  toDateSelector: string;
  querySelector: string;
  searchTextSelector: string;
  searchButtonSelector: string;
  divFilterSelector: string;
  clearFiltersSelector: string;
  clearFiltersMobileSelector: string;
  applyFiltersSelector: string;
  applyFiltersMobileSelector: string;
  uiPath: string;
  pageSize: number | string;
  overlaySelector: string;
  rssLinkSelector: string;
  jumpToPage: number | string;
  clickClearFilter: boolean;
  rssLinkSelectorRssPodcast: string;
  keyNavDateFrom: KeyboardNav;
  keyNavDateTo: KeyboardNav;
  pageData:
    | {
      displayCategoryFilter: boolean;
      displayLocationFilter: boolean;
      emptyResultMessage: string;
      displayPublishDateFilter: boolean;
    }
    | undefined;
  categoryDropdown?: Select | null;
  locationDropdown?: Select | null;
  CalendarFrom?: Calendar | null;
  CalendarTo?: Calendar | null;
  emptyResultMessage: string;
  isNotOnPageLoad?: boolean;
  firstPageNo: number;
  clickApplyFilter?: boolean;

  constructor({
    langMeta,
    feedUrl,
    baseRSSUrl,
    outPlaceholderSelector,
    itemsPlaceholderSelector,
    fromDateSelector,
    toDateSelector,
    querySelector,
    searchTextSelector,
    searchButtonSelector,
    divFilterSelector,
    clearFiltersSelector,
    clearFiltersMobileSelector,
    applyFiltersSelector,
    applyFiltersMobileSelector,
    uiPath,
    pageSize,
    overlaySelector,
    rssLinkSelector,
    jumpToPage,
    clickClearFilter,
    rssLinkSelectorRssPodcast,
    keyNavDateFrom,
    keyNavDateTo,
    firstPageNo,
  }: GenericListManagerConfigModel) {
    this.langMeta = langMeta;
    this.feedUrl = feedUrl;
    this.baseRSSUrl = baseRSSUrl;
    this.outPlaceholderSelector = outPlaceholderSelector;
    this.itemsPlaceholderSelector = itemsPlaceholderSelector;
    this.fromDateSelector = fromDateSelector;
    this.toDateSelector = toDateSelector;
    this.querySelector = querySelector;
    this.searchTextSelector = searchTextSelector;
    this.searchButtonSelector = searchButtonSelector;
    this.divFilterSelector = divFilterSelector;
    this.clearFiltersSelector = clearFiltersSelector;
    this.clearFiltersMobileSelector = clearFiltersMobileSelector;
    this.applyFiltersSelector = applyFiltersSelector;
    this.applyFiltersMobileSelector = applyFiltersMobileSelector;
    this.uiPath = uiPath;
    this.pageSize = pageSize;
    this.overlaySelector = overlaySelector;
    this.rssLinkSelector = rssLinkSelector;
    this.jumpToPage = jumpToPage;
    this.clickClearFilter = clickClearFilter;
    this.rssLinkSelectorRssPodcast = rssLinkSelectorRssPodcast;
    this.keyNavDateFrom = keyNavDateFrom;
    this.keyNavDateTo = keyNavDateTo;
    this.firstPageNo = firstPageNo;
    this.pageData = JSON.parse(
      document.querySelector<HTMLElement>(this.overlaySelector)?.dataset
        .pageData ?? ""
    );

    const selectCategory = document.querySelector<HTMLElement>("#selectCategory");
    const categoryPills = document.querySelector<HTMLElement>("#categoryPills");
    this.categoryDropdown = this.pageData?.displayCategoryFilter && selectCategory
      ? new Select(selectCategory, categoryPills)
      : null;

    const selectLocation = document.querySelector<HTMLElement>("#selectLocation");
    const locationPills = document.querySelector<HTMLElement>("#locationPills");
    this.locationDropdown = this.pageData?.displayLocationFilter && selectLocation
      ? new Select(selectLocation, locationPills)
      : null;
    this.emptyResultMessage = decodeURI(
      this.pageData?.emptyResultMessage ?? ""
    );

    this.init();
  }

  /**
   * Initializes the class by registering listeners, initializing filters, initializing pager, and firing search GTM when accessing link directly.
   */
  init() {
    this.registerListeners();
    this.initializeFilters();
    this.initPager();
    this.fireSearchGTMWhenAccessLinkDirectly();
    this.registerHandlebarsGetPreamble();
  }

  /**
   * Registers event listeners for various elements and events.
   */
  registerListeners() {
    window.addEventListener(
      "resize",
      () => {
        // Hook up pager event for the resize event
        const pages = document.querySelectorAll<HTMLElement>(
          ".pagination-group-js .page"
        );
        const pagerHasPage = pages.length > 0;
        const num: number[] = [0];

        if (pagerHasPage) {
          pages.forEach(function (el) {
            const pageNum = el.dataset.pagenum;
            pageNum && num.push(parseFloat(pageNum));
          });
        }

        const pCount = Math.max.apply(Math, num); //find the highest value from them

        this.renderPager(pCount);
      },
      false
    );

    document
      .querySelectorAll<HTMLElement>(".inside-picker-icon")
      .forEach((el) => {
        el.addEventListener("click", (event) => {
          event.preventDefault();

          const prevEl = el.previousElementSibling as HTMLInputElement;

          if (prevEl?.classList.contains(".date-picker")) {
            prevEl?.focus();
          }
        });
      });

    document
      .querySelectorAll<HTMLElement>(this.clearFiltersMobileSelector)
      .forEach((el) => {
        el.addEventListener("click", (e) => {
          e.preventDefault();

          this.clickClearFilter = true;
          this.clearFilters();
        });
      });

    document
      .querySelectorAll<HTMLElement>(this.clearFiltersSelector)
      .forEach((el) => {
        el.addEventListener("click", (e) => {
          e.preventDefault();

          this.clickClearFilter = true;
          this.clearFilters();
        });
      });

    // Attach event to apply button
    document
      .querySelectorAll<HTMLElement>(this.applyFiltersSelector)
      .forEach((el) => {
        el.addEventListener("click", (e) => {
          e.preventDefault();

          this.clickClearFilter = false;
          this.clickApplyFilter = true;
          this.triggerSearchBox();
        });
      });

    // Attach event to apply button on mobile
    document
      .querySelectorAll<HTMLElement>(this.applyFiltersMobileSelector)
      .forEach((el) => {
        el.addEventListener("click", (e) => {
          e.preventDefault();

          this.clickClearFilter = false;
          this.clickApplyFilter = true;
          this.triggerSearchBox();
        });
      });

    // Attach event to search button & search text box
    document
      .querySelectorAll<HTMLElement>(this.searchButtonSelector)
      .forEach((el) => {
        el.addEventListener("click", () => {
          this.triggerSearchBox();
        });
      });

    document
      .querySelectorAll<HTMLElement>(this.searchTextSelector)
      .forEach((el) => {
        el.addEventListener("keypress", (event) => {
          if (event.key === "Enter") {
            this.triggerSearchBox();
          }
        });
      });

    // Prevent paging <a> tag from redirect on JavaScript enabled browser
    document
      .querySelectorAll<HTMLElement>(".pagination .paging-anchor")
      .forEach((el) => {
        el.addEventListener("click", (evt) => {
          const target = evt.target as HTMLElement;

          if (target.tagName === "SPAN") {
            evt.preventDefault();
          }
        });
      });

    // listen select change and update state
    this.categoryDropdown?.dom.select.addEventListener('selectOption', () => {
      this.updateBrowserHistory();
    });
    this.locationDropdown?.dom.select.addEventListener('selectOption', () => {
      this.updateBrowserHistory();
    });
    this.CalendarFrom?.onChange(() => {
      this.updateBrowserHistory();
    });
    this.CalendarTo?.onChange(() => {
      this.updateBrowserHistory();
    });
  }

  /**
   * Removes view filter asynchronously.
   */
  async removeViewFilter() {
    this.setValueInput(this.searchTextSelector, "");
    this.setValueInput(this.querySelector, "");
    this.categoryDropdown?.onResetForm();
    this.locationDropdown?.onResetForm();

    if (this.pageData?.displayPublishDateFilter) {
      this.CalendarFrom?.updateOptions({
        selectedDate: null,
        activeDate: new Date(),
        endDate: null,
      });
      this.CalendarTo?.updateOptions({
        selectedDate: null,
        activeDate: new Date(),
        startDate: null,
      });

      const inputFields = document.querySelectorAll<HTMLInputElement>(
        ".date-picker .input-field"
      );
      const datePickerHasValue = Array.from(inputFields).some((inputField) => {
        if (inputField.value !== "" && inputField.value != null) {
          return true;
        }

        return false;
      });

      if (datePickerHasValue) {
        this.setValueInput(".date-picker .input-field", "");
      }
    }
  }

  /**
   * Adds loading state to the component.
   */
  addLoading() {
    loading.show();
  }

  /**
   * Removes loading state from the component after a delay.
   */
  removeLoading() {
    setTimeout(() => {
      loading.hide();
    }, 300);
  }

  /**
   * Handles blog error by logging it to the console.
   * @param {any} error - The error to handle.
   */
  handelBlogError(error) {
    console.log("Error: " + JSON.stringify(error));
  }

  /**
   * Fetches blog data asynchronously.
   * @returns {Promise<responseModel>} The fetched blog data.
   */
  async fetchBlogData(): Promise<responseModel> {
    const data = this.getFilterData();
    const stringifiedObj = Object.keys(data).reduce((newObj, key) => {
      newObj[key] = String(data[key]);

      return newObj;
    }, {});

    const response = await fetch(this.feedUrl + '?' + new URLSearchParams(Object.entries(stringifiedObj)));
    const json: responseModel = await response.json();

    return json;
  }

  /**
   * Renders blog data into the HTML.
   * @param {responseModel} response - The blog data to render.
   */
  renderBlogData(response: responseModel) {
    const itemsPlaceholder = document.querySelector<HTMLElement>(`${this.outPlaceholderSelector} ${this.itemsPlaceholderSelector}`);

    // Clear all data in the placeholder
    itemsPlaceholder && (itemsPlaceholder.innerHTML = "");

    // Append new data
    if (response.Result && response.Data.length) {
      // Set the available language message
      const availableLanguageMessage = document.querySelector<HTMLElement>(
        this.outPlaceholderSelector
      )?.dataset.availablelanguagemessage;

      const newResponse = {
        ...response,
        languageAvailable: availableLanguageMessage,
      }

      itemsPlaceholder && (itemsPlaceholder.innerHTML = handlebarsTemplate(newResponse));

      // render pagination
      const pCount = Math.ceil(parseInt(`${response.Total}`) / parseInt(`${this.pageSize}`));

      paginator.renderPages(
        this.jumpToPage,
        pCount,
        parseInt(`${response.Total}`),
        this.pagerChangeHandler.bind(this)
      );
    }
    // show the text if data empty
    else {
      paginator.renderPages(0, 0, 0);
      itemsPlaceholder && (itemsPlaceholder.innerHTML = this.emptyResultMessage);
    }
  }

  /**
   * Fetches and renders blog data. Handles errors and removes loading state.
   */
  async fetchAndRenderBlogData(scrollToTop: boolean = true) {
    try {
      this.addLoading();

      const data = await this.fetchBlogData();
      this.renderBlogData(data);
    } catch (error) {
      this.handelBlogError(error);
    } finally {
      this.removeLoading();

      if(scrollToTop && !paginator.keepFocus) {
        const anchorSelector = document.querySelector(this.outPlaceholderSelector)?.getAttribute('data-scrollanchor');
        const anchorElement = anchorSelector && document.querySelector<HTMLElement>(anchorSelector);
        const pos = anchorElement ? anchorElement.offsetTop : 0;
        window.scrollTo({ top: pos, behavior: 'smooth' });

        (anchorElement as HTMLElement)?.focus();
      }
    }
  }

  /**
   * Clears filters, updates browser history, fetches and renders blog data, and fires search GTM.
   */
  async clearFilters() {
    await this.removeViewFilter();
    this.jumpToPage = this.firstPageNo;
    this.updateBrowserHistory();
    await this.fetchAndRenderBlogData(false);
    this.fireSearchGTM();
    this.clickClearFilter = false;
  }

  /**
   * Triggers the search box. If the query has changed or filters have been applied, updates browser history, fetches and renders blog data, and fires search GTM.
   */
  async triggerSearchBox() {
    const query = document
      .querySelector<HTMLInputElement>(this.searchTextSelector)
      ?.value.trim();

    this.setValueInput(this.searchTextSelector, query || "");

    const prevQuery = document.querySelector<HTMLInputElement>(
      this.querySelector
    )?.value;
    let isGetData = false;

    if (prevQuery !== query) {
      isGetData = true;

      this.setValueInput(this.querySelector, query || "");
    }

    if (this.clickApplyFilter) {
      isGetData = true;
      this.clickApplyFilter = false; // reset value
    }

    if (isGetData) {
      this.jumpToPage = this.firstPageNo;
      this.updateBrowserHistory();
      await this.fetchAndRenderBlogData(false);
      this.fireSearchGTM();
    }
  }

  /**
   * Parses a query string into an object.
   * @param {string} qryStr - The query string to parse.
   * @returns {{ [key: string]: string | string[] } | null} - The parsed query object.
   */
  getQueryObject(qryStr: string): { [key: string]: string | string[] } | null {
    if (!qryStr) return null;

    let nvPairs = qryStr
      .replace(/(^\?)/gi, "")
      .split("&")
      .map(function (p) {
        return p.split("=");
      });

    return nvPairs.reduce(function (obj, pair) {
      const sVal = decodeURIComponent(pair[1]);
      const newObj = new Object();

      newObj[pair[0]] = sVal ? sVal.split(",") : [];

      return {
        ...obj,
        ...newObj
      };
    }, {});
  }

  /**
   * Gets the default locations.
   * @returns {string[]} - The default locations.
   */
  getDefaultLocations() {
    if (listingPageExtension.isDisableLocationDetect()) {
      return [];
    }

    const gMarketId =
      document.querySelector<HTMLElement>(this.outPlaceholderSelector)?.dataset
        .globalMarketId + ""; // change the value to string
    const defaultLocs: string[] = [];

    // always add the globalMarketId
    defaultLocs.push(gMarketId);

    // userMarketId at anytime can be: a specific marketId or undefined. globalMarketId is just a special one
    let userMarketId = globalizationUtil.getUserMarket();

    // add user selected marketId which different with globalMarketId
    if (userMarketId && userMarketId !== gMarketId) {
      defaultLocs.push(userMarketId);
    }

    return defaultLocs;
  }

  /**
   * Initializes filters based on the query string in the URL.
   */
  initializeFilters() {
    const qryStr = location.href.split("?")[1];
    const qryObj = this.getQueryObject(qryStr);

    // init select component
    if (this.categoryDropdown) {
      this.categoryDropdown.init();
      if (qryObj && qryObj.cats) {
        this.categoryDropdown.selectOptionByValue(Array.isArray(qryObj.cats) ? qryObj.cats : [qryObj.cats]);
        this.categoryDropdown?.hideSelectOpt();
      }
    }

    if (this.locationDropdown) {
      // if query has no location then use default locations
      const locs =
        qryObj && qryObj.locs ? qryObj.locs : this.getDefaultLocations();
      this.locationDropdown.init();
      if (locs.length) {
        this.locationDropdown.selectOptionByValue(Array.isArray(locs) ? locs : [locs]);
        this.locationDropdown?.hideSelectOpt();
      }
    }
    // END init select component

    // fill-in query text
    if (qryObj && qryObj.query) {
      this.setValueInput(this.searchTextSelector, qryObj.query.toString());
      this.setValueInput(this.querySelector, qryObj.query.toString());
    }

    let pgIdx =
      qryObj && qryObj.pageNum && Array.isArray(qryObj.pageNum)
        ? parseInt(qryObj.pageNum?.slice(0, 1).shift() || "1")
        : this.firstPageNo;

    this.jumpToPage = pgIdx;

    // init calendar
    this.initCalendar(qryObj);
    this.updateBrowserHistory();
  }

  /**
   * Initializes the calendar based on the query object.
   * @param {{ [key: string]: string | string[] } | null} qryObj - The query object.
   */
  initCalendar(qryObj: { [key: string]: string | string[] } | null) {
    if (this.pageData?.displayPublishDateFilter) {
      // from date
      if (qryObj && qryObj.fromDate) {
        this.setValueInput(this.fromDateSelector, qryObj.fromDate.toString());
      }

      this.CalendarFrom = new Calendar({
        id: "calendar-from",
        language: "en",
        showWeeks: false,
        selectedDate:
          qryObj && qryObj.fromDate
            ? new Date(qryObj.fromDate as string)
            : null,
        endDate:
          qryObj && qryObj.toDate ? new Date(qryObj.toDate as string) : new Date(),
      });
      this.CalendarFrom.init();
      this.CalendarFrom.onChange((event) => {
        this.CalendarTo?.updateOptions({ startDate: event.date });
      });

      this.keyNavDateFrom.init(
        document.querySelector("#calendar-from"),
        "td, .icon, .input-field",
        {
          delimiter: ".controls, tbody tr",
          openClass: "isVisible",
          navFlow: "row",
          ignore: ".icon-cross",
        }
      );
      document
        .querySelectorAll<HTMLElement>("#calendar-from .popup")
        .forEach((el) => {
          el.addEventListener("DOMSubtreeModified", (event) => {
            event.preventDefault();
            event.stopPropagation();
            event.stopImmediatePropagation();

            this.keyNavDateFrom.updateMapComponent();
          });
        });

      // to date
      if (qryObj && qryObj.toDate) {
        this.setValueInput(this.toDateSelector, qryObj.toDate.toString());
      }

      this.CalendarTo = new Calendar({
        id: "calendar-to",
        language: "en",
        showWeeks: false,
        selectedDate:
          qryObj && qryObj.toDate ? new Date(qryObj.toDate as string) : null,
        startDate:
          qryObj && qryObj.fromDate
            ? new Date(qryObj.fromDate as string)
            : null,
        endDate: new Date()
      });
      this.CalendarTo.init();
      this.CalendarTo.onChange((event) => {
        this.CalendarFrom?.updateOptions({ endDate: event.date });
      });
      this.keyNavDateTo.init(
        document.querySelector("#calendar-to"),
        "td, .icon, .input-field",
        {
          delimiter: ".controls, tbody tr",
          openClass: "isVisible",
          navFlow: "row",
          ignore: ".icon-cross",
        }
      );
      document
        .querySelectorAll<HTMLElement>("#calendar-to .popup")
        .forEach((el) => {
          el.addEventListener("DOMSubtreeModified", (event) => {
            event.preventDefault();
            event.stopPropagation();
            event.stopImmediatePropagation();
            this.keyNavDateTo.updateMapComponent();
          });
        });
      }
  }

  /**
   * Sets the value of an input element.
   * @param {string} selector - The selector of the input element.
   * @param {string} value - The value to set.
   */
  setValueInput(selector: string, value: string) {
    document.querySelectorAll<HTMLInputElement>(selector).forEach((el) => {
      el.value = value;
    });
  }

  /**
   * Initializes the pager by fetching the page numbers from the DOM and rendering the pager.
   */
  initPager() {
    let num: number[] = [];

    document
      .querySelectorAll<HTMLElement>(".pagination .page")
      .forEach(function (el) {
        const pageNum = el.dataset.pagenum;

        pageNum && num.push(parseFloat(pageNum));
      });

    this.renderPager(Math.max.apply(Math, num));
  }

  /**
   * Renders the pager with the given page count.
   * @param {number} pCount - The total number of pages.
   */
  renderPager(pCount: number) {
    paginator.initialRenderPages(
      parseInt(`${this.jumpToPage}`),
      pCount,
      this.pagerChangeHandler.bind(this)
    );
  }

  /**
   * Handles the change of the pager by fetching and rendering the blog data and updating the browser history.
   * @param {number | string} p - The new page number.
   */
  async pagerChangeHandler(p: number | string) {
    this.jumpToPage = parseInt(`${p}`);
    await this.fetchAndRenderBlogData();
    this.updateBrowserHistory();
  }

  /**
   * Updates the browser history based on the current filter data.
   */
  updateBrowserHistory() {
    let obj = this.getFilterData();

    // remove the "empty" property
    obj = globalizationUtil.deleteNullOrEmptyObjectAttribute(obj);

    if (Object.prototype.hasOwnProperty.call(obj, "lang")) delete obj["lang"];

    if (Object.prototype.hasOwnProperty.call(obj, "pageId"))
      delete obj["pageId"];

    if (Object.prototype.hasOwnProperty.call(obj, "pageSize"))
      delete obj["pageSize"];

    if (
      obj.hasOwnProperty("pageNum") &&
      typeof obj["pageNum"] === "number" &&
      obj["pageNum"] <= 1
    )
      delete obj["pageNum"];

    const urlData = listingPageExtension.buildListingPageQuery(
      obj,
      this.baseRSSUrl
    );
    document
      .querySelector<HTMLAnchorElement>(this.rssLinkSelector)
      ?.setAttribute("href", urlData.rssQuery);

    //Check page enable Rss podcast or not
    if (
      document.querySelectorAll<HTMLElement>(
        "#generic-list-page-feed-rss-podcast"
      ).length
    ) {
      document
        .querySelector<HTMLAnchorElement>(this.rssLinkSelectorRssPodcast)
        ?.setAttribute("href", urlData.rssQuery);
    }

    history.replaceState(null, document.title, urlData.historyUrl);
  }

  /**
   * Fires the search GTM event if the user accessed the link directly and applied any filters.
   */
  fireSearchGTMWhenAccessLinkDirectly() {
    const data = this.getFilterData();

    if (data.query || data.cats || data.locs || data.fromDate || data.toDate) {
      this.fireSearchGTM();
    }
  }

  /**
   * Fires the search GTM event with the current filter data.
   */
  fireSearchGTM() {
    const data = this.getFilterData();
    const pageName = document.querySelector<HTMLElement>(
      this.outPlaceholderSelector
    )?.dataset.pageName;
    let selectedCategories = "";
    let selectedLocations = "";

    if (this.categoryDropdown) {
      selectedCategories = this.categoryDropdown.selectedOptions.join(",");
    }

    if (this.locationDropdown) {
      selectedLocations = this.locationDropdown.selectedOptions.join(",");
    }

    let filterDate = false;

    if (
      (data.fromDate != undefined && data.fromDate != "") ||
      (data.toDate != undefined && data.toDate != "")
    )
      filterDate = true;

    DataLayerService.sendInternalSearchEvent({
      searchPage: pageName,
      searchTerm: data.query,
      filterCategory: selectedCategories,
      filterLocation: selectedLocations,
      filterDate: filterDate,
    });
  }

  /**
   * Gets the current filter data from the DOM.
   * @returns {StateModel} - The current filter data.
   */
  getFilterData() {
    const query = document.querySelector<HTMLInputElement>(
      this.querySelector
    )?.value;
    const fromDate = this.pageData?.displayPublishDateFilter
      ? document.querySelector<HTMLInputElement>(this.fromDateSelector)?.value
      : "";
    const toDate = this.pageData?.displayPublishDateFilter
      ? document.querySelector<HTMLInputElement>(this.toDateSelector)?.value
      : "";
    const categoryIds = this.categoryDropdown
      ? this.categoryDropdown.selectedOptions
      : [];
    const locationIds = this.locationDropdown
      ? this.locationDropdown.selectedOptions
      : [];
    let data: StateModel = {
      query,
      cats: categoryIds ? categoryIds.join(",") : "",
      locs: locationIds ? locationIds.join(",") : "",
      fromDate,
      toDate,
      pageId: document.querySelector<HTMLElement>(this.outPlaceholderSelector)
        ?.dataset.pageId,
      lang: document.documentElement.lang || "",
      pageSize: this.pageSize,
      pageNum: this.jumpToPage,

      // Support additional query parameter on Mini content journey page.
      content: this.getQueryStringValue("content"),
    };
    // clear auto detect location if current page disable location filter
    if (this.pageData?.displayLocationFilter) {
      let disableLocationDetect = false;

      if (!this.isNotOnPageLoad) {
        this.isNotOnPageLoad = true;
      } else {
        disableLocationDetect = true;
      }

      data = { ...data, disableLocationDetect };
    }

    return data;
  }

  /**
   * Gets the value of a query string parameter.
   * @param {string} key - The key of the query string parameter.
   * @returns {string} - The value of the query string parameter.
   */
  getQueryStringValue(key) {
    return decodeURIComponent(
      window.location.search.replace(
        new RegExp(
          "^(?:.*[&\\?]" +
          encodeURIComponent(key).replace(/[.+*]/g, "\\$&") +
          "(?:\\=([^&]*))?)?.*$",
          "i"
        ),
        "$1"
      )
    );
  }
  
  registerHandlebarsGetPreamble() {
      handlebars.registerHelper('truncatePreamble', 
          function (preamble: string, fallback: string) {
              let value = (preamble && String(preamble).trim().length) ? globalizationUtil.cleanHTML(preamble) : globalizationUtil.cleanHTML(fallback);
              const out = globalizationUtil.truncate(value, 150);
              if (typeof handlebars !== 'undefined' && handlebars && handlebars.SafeString) {
                  return new handlebars.SafeString(out);
              }
              return out;
      });
  }
}

const genericListManager = new GenericListManager({
  firstPageNo: 1,
  langMeta: "html",
  feedUrl: GENERIC_LIST_MANAGER_API,
  baseRSSUrl: "feed",
  outPlaceholderSelector: '.generic-list-contents',
  itemsPlaceholderSelector: '.contents-list',
  fromDateSelector: '#dtFrom',
  toDateSelector: '#dtTo',
  querySelector: "#hidQuery",
  searchTextSelector: '#txtSearch',
  searchButtonSelector: '#btnSearch',
  divFilterSelector: '#divFilterSelection',
  clearFiltersSelector: '#clearFilters',
  clearFiltersMobileSelector: '#clearFiltersMobile',
  applyFiltersSelector: '#applyFilters',
  applyFiltersMobileSelector: '#applyFiltersMobile',
  uiPath: window['uibasepath'],
  pageSize: 12,
  overlaySelector: ".generic-list-page",
  rssLinkSelector: "#generic-list-page-feed",
  jumpToPage: 1,
  clickClearFilter: false,
  rssLinkSelectorRssPodcast: "#generic-list-page-feed-rss-podcast",
  keyNavDateFrom: new KeyboardNav(),
  keyNavDateTo: new KeyboardNav(),
});

export default GenericListManager;
export { genericListManager }
