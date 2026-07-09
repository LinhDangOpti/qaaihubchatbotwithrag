import Select from "@eds-modules/select";
import handlebarsTemplate from "@handlebars/search-hit-inlist.hbs";
import { globalizationUtil } from "./globalization-util";
import "./string-extensions";
import { loading } from "./loading";
import { StateModel } from "./listing-page-extension";
import { htmlEncode } from "./helpers/htmlEncode";
import DataLayerService from "./helpers/dataLayerService";

interface GstSearchManagerConfigModel {
  initIndex: number | string;
  jumpToPage: number | string;
  clickClearFilter: boolean;
  selectedSource: string[];
  selectedContentTypes: string[];
  selectedCategories: string[];
  selectedSort: string[];
  selectedMatch: string[];
  langMeta: string;
  feedUrl: string;
  outPlaceholderSelector: string;
  itemsPlaceholderSelector: string;
  searchTextSelector: string;
  searchButtonSelector: string;
  querySelector: string;
  searchToggleOptionsSelector: string;
  sourceSelector?: Select | null;
  contentTypeSelector?: Select | null;
  categorySelector?: Select | null;
  matchSelector?: Select | null;
  sortSelector?: Select | null;
  clearFiltersSelector: string;
  applyFiltersSelector: string;
  overlaySelector: string;
  totalResultLabelSelector: string;
  btnMoreSelector: string;
}

interface SearchResultModel {
  Hits?: string[];
  Request?: {
    Query?: string;
    Page?: number;
  };
  TotalHits?: number;
  languageAvailable?: string;
}

interface ResponseModel {
  Result?: boolean;
  SearchResult?: SearchResultModel;
}

class GstSearchManager {
  initIndex: number | string;
  jumpToPage: number | string;
  clickClearFilter: boolean;
  selectedSource: string[];
  selectedContentTypes: string[];
  selectedCategories: string[];
  selectedSort: string[];
  selectedMatch: string[];
  langMeta: string;
  feedUrl: string;
  outPlaceholderSelector: string;
  itemsPlaceholderSelector: string;
  searchTextSelector: string;
  searchButtonSelector: string;
  querySelector: string;
  searchToggleOptionsSelector: string;
  sourceSelector?: Select | null;
  contentTypeSelector?: Select | null;
  categorySelector?: Select | null;
  matchSelector?: Select | null;
  sortSelector?: Select | null;
  clearFiltersSelector: string;
  applyFiltersSelector: string;
  overlaySelector: string;
  totalResultLabelSelector: string;
  btnMoreSelector: string;
  emptyResultMessage?: string;
  totalResultString?: string;
  emptyQueryMessage?: string;
  emptyResultForString?: string;
  pageSize: number | string;
  scrollSize: string | number;

  constructor({
    initIndex,
    jumpToPage,
    clickClearFilter,
    selectedSource,
    selectedContentTypes,
    selectedCategories,
    selectedSort,
    selectedMatch,
    langMeta,
    feedUrl,
    outPlaceholderSelector,
    itemsPlaceholderSelector,
    searchTextSelector,
    searchButtonSelector,
    querySelector,
    searchToggleOptionsSelector,
    sourceSelector,
    contentTypeSelector,
    categorySelector,
    matchSelector,
    sortSelector,
    clearFiltersSelector,
    applyFiltersSelector,
    overlaySelector,
    totalResultLabelSelector,
    btnMoreSelector,
  }: GstSearchManagerConfigModel) {
    this.initIndex = initIndex;
    this.jumpToPage = jumpToPage;
    this.clickClearFilter = clickClearFilter;
    this.selectedSource = selectedSource;
    this.selectedContentTypes = selectedContentTypes;
    this.selectedCategories = selectedCategories;
    this.selectedSort = selectedSort;
    this.selectedMatch = selectedMatch;
    this.langMeta = langMeta;
    this.feedUrl = feedUrl;
    this.outPlaceholderSelector = outPlaceholderSelector;
    this.itemsPlaceholderSelector = itemsPlaceholderSelector;
    this.searchTextSelector = searchTextSelector;
    this.searchButtonSelector = searchButtonSelector;
    this.querySelector = querySelector;
    this.searchToggleOptionsSelector = searchToggleOptionsSelector;
    this.sourceSelector = sourceSelector;
    this.contentTypeSelector = contentTypeSelector;
    this.categorySelector = categorySelector;
    this.matchSelector = matchSelector;
    this.sortSelector = sortSelector;
    this.clearFiltersSelector = clearFiltersSelector;
    this.applyFiltersSelector = applyFiltersSelector;
    this.overlaySelector = overlaySelector;
    this.totalResultLabelSelector = totalResultLabelSelector;
    this.btnMoreSelector = btnMoreSelector;
    this.scrollSize =
      document.querySelector<HTMLElement>(this.outPlaceholderSelector)?.dataset
        .scrollSize || 10;
    this.pageSize =
      document.querySelector<HTMLElement>(this.outPlaceholderSelector)?.dataset
        .pageSize || 15;

    this.init();
  }

  init() {
    this.registerListeners();
    this.initializeFilters(location.href);
    this.fetchAndRenderBlogData();
    this.fireSearchGTMWhenAccessLinkDirectly();
  }

  fireSearchGTMWhenAccessLinkDirectly() {
    var data = this.getData();

    if (data.q || data.sources || data.contentTypes || data.cats) {
      this.fireSearchGTM();
    }
  }

  getQueryObject(qryStr: string): { [key: string]: string | string[] } | null {
    if (!qryStr) return null;

    const nvPairs = qryStr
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
        ...newObj,
      };
    }, {});
  }

  initializeFilters(url: string) {
    const qryStr = url.split("?")[1];
    const qryObj = this.getQueryObject(qryStr);
    const catSelect = this.categorySelector;
    const sourceSelect = this.sourceSelector;
    const contentTypeSelect = this.contentTypeSelector;
    const matchSelect = this.matchSelector;
    const sortSelect = this.sortSelector;

    // fill-in query text
    if (qryObj && qryObj.q) {
      this.setValueInput(this.searchTextSelector, qryObj.q.toString());
      this.setValueInput(this.querySelector, qryObj.q.toString());
    }

    // init select component
    catSelect?.init();
    sourceSelect?.init();
    contentTypeSelect?.init();
    matchSelect?.init();
    sortSelect?.init();

    if (qryObj && qryObj.cats) {
      this.selectedCategories = qryObj.cats as string[];
      catSelect?.selectOptionByValue(this.selectedCategories);
      catSelect?.hideSelectOpt();
    }

    if (qryObj && qryObj.sources) {
      this.selectedSource = qryObj.sources as string[];
      sourceSelect?.selectOptionByValue(this.selectedSource);
      sourceSelect?.hideSelectOpt();
    }

    if (qryObj && qryObj.contentTypes) {
      this.selectedContentTypes = qryObj.contentTypes as string[];
      contentTypeSelect?.selectOptionByValue(this.selectedContentTypes);
      contentTypeSelect?.hideSelectOpt();
    }

    if (qryObj && qryObj.sort) {
      const sanitized = qryObj.sort[0].replace("#", "");

      this.selectedSort = [sanitized];
      sortSelect?.selectOptionByValue(this.selectedSort);
      sortSelect?.hideSelectOpt();
    }

    if (qryObj && qryObj.match) {
      this.selectedMatch = qryObj.match as string[];
      matchSelect?.selectOptionByValue(this.selectedMatch);
      matchSelect?.hideSelectOpt();
    }

    sourceSelect?.dom.select.addEventListener('selectOption', () => {
      this.setSourceDependantFiltersState();
    });

    this.setSourceDependantFiltersState();

    // END init select component
    const pgIdx =
      qryObj && qryObj.page && Array.isArray(qryObj.page)
        ? parseInt(qryObj.page.slice(0, 1).shift() || "1")
        : this.initIndex;
    this.jumpToPage = pgIdx;
    this.replaceState();
  }

  clearFilterFunc(e) {
    e.preventDefault();
    let changed = false;
    const catSelect = this.categorySelector;
    const sourceSelect = this.sourceSelector;
    const contentTypeSelect = this.contentTypeSelector;
    const matchSelect = this.matchSelector;
    const sortSelect = this.sortSelector;

    if (this.selectedCategories.length > 0) {
      this.selectedCategories = [];
      changed = true;
    }

    catSelect?.onResetForm();

    if (this.selectedSource.length > 0) {
      this.selectedSource = [];
      changed = true;
    }

    sourceSelect?.onResetForm();

    if (this.selectedContentTypes.length > 0) {
      this.selectedContentTypes = [];
      changed = true;
    }

    // set filter to default locations if different with the current selected
    contentTypeSelect?.onResetForm();

    if (!this.selectedMatch.equals([initialSelectMatch])) {
      this.selectedMatch = [initialSelectMatch];
      changed = true;
    }

    if (matchSelect?.selectedOptions[0] !== initialSelectMatch) {
      matchSelect?.selectOptionByValue([initialSelectMatch]);
      matchSelect?.hideSelectOpt();
    }

    if (!this.selectedSort.equals(["score"])) {
      this.selectedSort = ["score"];
      changed = true;
    }

    if (sortSelect?.selectedOptions[0] !== "score") {
      sortSelect?.selectOptionByValue(["score"]);
      sortSelect?.hideSelectOpt();
    }

    if (changed === true) {
      this.setSourceDependantFiltersState();
      this.jumpToPage = this.initIndex;
      this.replaceState();
      this.fetchAndRenderBlogData();
      this.fireSearchGTM();
    }

    this.clickClearFilter = false;
  }

  fireSearchGTM() {
    const data = this.getData();

    DataLayerService.sendInternalSearchEvent({
      searchPage: data.searchPageName,
      searchTerm: data.q,
      filterSource: data.sources,
      filterContenttype: data.contentTypes,
      filterCategory: data.cats,
    });
  }

  replaceState() {
    let obj = this.getData();

    // remove the "empty" property
    obj = globalizationUtil.deleteNullOrEmptyObjectAttribute(obj);

    if (obj.hasOwnProperty("searchPageId")) delete obj["searchPageId"];
    if (obj.hasOwnProperty("lang")) delete obj["lang"];
    if (obj.hasOwnProperty("page") && obj["page"] && obj["page"] <= 1)
      delete obj["page"];

    // build query from the valued filters
    let query = Object.entries(obj).reduce((accumulator, [key, value], currentIndex) => {
      return `${accumulator}${currentIndex === 0 ? "" : "&"}${key}=${encodeURIComponent(value)}`;
    }, '');
    query = query ? "?" + query : location.pathname;

    history.replaceState(null, document.title, query);
  }

  setSourceDependantFiltersState() {
    if (
      this.sourceSelector?.selectedOptions.length &&
      !this.sourceSelector.selectedOptions.includes("Ericsson.com")
    ) {
      // content type & category filer is not applicable to other source than Ericsson.com
      this.contentTypeSelector?.onResetForm();
      this.contentTypeSelector?.setDisabled(true);

      this.categorySelector?.onResetForm();
      this.categorySelector?.setDisabled(true);
    } else {
      this.contentTypeSelector?.setDisabled(false);
      this.categorySelector?.setDisabled(false);
    }
  }

  registerListeners() {
    document
      .querySelectorAll<HTMLElement>(this.clearFiltersSelector)
      .forEach((el) => {
        el.addEventListener("click", (e) => {
          this.clickClearFilter = true;
          this.clearFilterFunc(e);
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
        el.addEventListener("keyup", (event: KeyboardEvent) => {
          if (event.key === "Enter") {
            this.triggerSearchBox();
          }
        });
      });

    document
      .querySelectorAll<HTMLElement>(this.applyFiltersSelector)
      .forEach((el) => {
        el.addEventListener("click", (e) => {
          this.triggerSearchBox();
        });
      });

    document
      .querySelectorAll<HTMLElement>(this.btnMoreSelector)
      .forEach((el) => {
        el.addEventListener("click", (evt) => {
          evt.preventDefault();
          this.jumpToPage = parseInt(`${this.jumpToPage}` || "1") + 1;
          this.replaceState();
          this.fetchAndRenderBlogData();
        });
      });

    // Attach event on search toggle options
    document
      .querySelectorAll<HTMLElement>(this.searchToggleOptionsSelector)
      .forEach((el) => {
        el.addEventListener("click", (evt) => {
          evt.preventDefault();
          el.closest(".search-page__form-bottom")?.classList.toggle(
            "show-options"
          );
        });
      });

    // listen select change and update state
    this.sourceSelector?.dom.select.addEventListener('selectOption', () => {
      this.replaceState();
    });
    this.contentTypeSelector?.dom.select.addEventListener('selectOption', () => {
      this.replaceState();
    });
    this.categorySelector?.dom.select.addEventListener('selectOption', () => {
      this.replaceState();
    });
    this.matchSelector?.dom.select.addEventListener('selectOption', () => {
      this.replaceState();
    });
    this.sortSelector?.dom.select.addEventListener('selectOption', () => {
      this.replaceState();
    });
  }

  triggerSearchBox() {
    const query = this.getValueInput(this.searchTextSelector).trim();

    this.setValueInput(this.searchTextSelector, query);

    // Clear autocomplete if it is present
    document
      .querySelectorAll<HTMLElement>(
        `${this.outPlaceholderSelector} .sac-results`
      )
      .forEach((el) => {
        el.innerHTML = "";
        el.classList.remove("active");
      });

    const autocompleteOuterElement = document.querySelectorAll<HTMLElement>(
      `${this.outPlaceholderSelector} .search-input-wrap,.search__input-wrap`
    );

    if (autocompleteOuterElement.length)
      autocompleteOuterElement[0].itemIndex = -1;

    const newCategories = this.categorySelector?.selectedOptions ? Array.from(this.categorySelector?.selectedOptions) : [];
    const newSource = this.sourceSelector?.selectedOptions ? Array.from(this.sourceSelector?.selectedOptions) : [];
    const newContentTypes = this.contentTypeSelector?.selectedOptions ? Array.from(this.contentTypeSelector?.selectedOptions): [];
    const newMatch = this.matchSelector?.selectedOptions ? Array.from(this.matchSelector?.selectedOptions) : [];
    const newSort = this.sortSelector?.selectedOptions ? Array.from(this.sortSelector?.selectedOptions): [];
    const prevQuery = this.getValueInput(this.querySelector);

    if (
      prevQuery !== query ||
      !newCategories?.equals(this.selectedCategories) ||
      !newSource?.equals(this.selectedSource) ||
      !newContentTypes?.equals(this.selectedContentTypes) ||
      !newMatch?.equals(this.selectedMatch) ||
      !newSort?.equals(this.selectedSort)
    ) {
      this.selectedSource = newSource || [];
      this.selectedContentTypes = newContentTypes || [];
      this.selectedCategories = newCategories || [];
      this.selectedMatch = newMatch || [];
      this.selectedSort = newSort || [];

      this.setValueInput(this.querySelector, query);
      this.jumpToPage = this.initIndex;
      this.replaceState();
      this.fetchAndRenderBlogData();
      this.fireSearchGTM();
    }
  }

  async fetchAndRenderBlogData() {
    try {
      this.addLoading();

      document
        .querySelectorAll<HTMLElement>(this.outPlaceholderSelector)
        .forEach(async (contentArea) => {
          const data = await this.fetchBlogData(contentArea);
          this.renderBlogData(data, contentArea);
          this.removeLoading();
        });
    } catch (error) {
      this.handelBlogError(error);
      this.removeLoading();
    }
  }

  async fetchBlogData(contentArea: HTMLElement) {
    this.emptyResultMessage = contentArea.dataset.emptyMessage;
    this.totalResultString = contentArea.dataset.resultFor;
    this.emptyResultForString = contentArea.dataset.emptyResultFor;
    this.emptyQueryMessage = contentArea.dataset.emptyQueryMessage;

    const data = this.getData();
    const newData = {
      searchPageId: data.searchPageId,
      lang: data.lang,
      query: data.q,
      page: data.page,
      sort: data.sort,
      match: data.match,
      sources: data.sources,
      categories: data.cats,
      contentTypes: data.contentTypes,
      userMarketId: globalizationUtil.getUserMarket(),
    };
    const stringifiedObj = Object.keys(newData).reduce((newObj, key) => {
      newObj[key] = String(newData[key]);

      return newObj;
    }, {});
    const response = await fetch(
      this.feedUrl + "?" + new URLSearchParams(Object.entries(stringifiedObj))
    );
    const json: ResponseModel = await response.json();

    return json;
  }

  getData(): StateModel {
    const query = this.getValueInput(this.querySelector);
    const searchPageId = document.querySelector<HTMLElement>(
      this.outPlaceholderSelector
    )?.dataset.pageId;
    const searchPageName = document.querySelector<HTMLElement>(
      this.outPlaceholderSelector
    )?.dataset.pageName;
    const catIds = this.categorySelector?.selectedOptions;
    const sources = this.sourceSelector?.selectedOptions;
    const contentTypes = this.contentTypeSelector?.selectedOptions;
    const sort = this.sortSelector?.selectedOptions;
    const criteria = this.matchSelector?.selectedOptions;

    return {
      searchPageId: searchPageId,
      searchPageName: searchPageName,
      lang: document.documentElement.lang || "",
      q: query,
      cats: catIds ? catIds.join(",") : "",
      sources: sources ? sources.join(",") : "",
      contentTypes: contentTypes ? contentTypes.join(",") : "",
      match: criteria ? criteria.join(",") : "",
      sort: sort ? sort.join(",") : "",
      page: parseInt(`${this.jumpToPage}` || "1"),
    };
  }

  renderBlogData(data: ResponseModel, contentArea: HTMLElement) {
    const itemsPlaceholder = contentArea.querySelectorAll<HTMLElement>(
      this.itemsPlaceholderSelector
    );
    const totalResultLabel = contentArea.querySelectorAll<HTMLElement>(
      this.totalResultLabelSelector
    );

    // Clear all data in the placeholder
    if (data.SearchResult?.Request?.Page === 1) {
      itemsPlaceholder.forEach((el) => (el.innerHTML = ""));
    }

    // Hide "More" button if nothing left to retrieve
    const showMoreButton =
      data.SearchResult?.Request?.Page === 1
        ? (data?.SearchResult?.Hits?.length || 0) >=
          (this.pageSize ? parseInt(`${this.pageSize}`) : 15)
        : (data?.SearchResult?.Hits?.length || 0) >=
          (this.scrollSize ? parseInt(`${this.scrollSize}`) : 10);

    if (showMoreButton) {
      contentArea
        .querySelectorAll<HTMLElement>(this.btnMoreSelector)
        .forEach((el) => (el.style.display = ""));
    } else {
      contentArea
        .querySelectorAll<HTMLElement>(this.btnMoreSelector)
        .forEach((el) => (el.style.display = "none"));
    }

    // Append new data
    if (data.Result && data?.SearchResult?.Hits?.length) {
      // Set the available language message
      const availableLanguageMessage = document.querySelector<HTMLElement>(
        this.outPlaceholderSelector
      )?.dataset.availableLanguageMessage;
      data.SearchResult = {
        ...data.SearchResult,
        languageAvailable: availableLanguageMessage,
      };

      // Calculate current position
      const scrollTop = document.documentElement.scrollTop;
      const html = handlebarsTemplate(data.SearchResult);

      itemsPlaceholder.forEach((el) => {
        el.innerHTML += html;

        const searchItem = el.querySelector<HTMLElement>(
          ".search-page__results-item"
        );

        if (searchItem) {
          searchItem.style.opacity = "0";
          searchItem.style.transition = "opacity 2s";
          searchItem.style.opacity = "1";
        }
      });

      document.documentElement.scrollTop = scrollTop;

      totalResultLabel.forEach((el) => {
        el.innerHTML =
          this.totalResultString?.format(data?.SearchResult?.TotalHits || 0) +
          " <b>" +
          htmlEncode(data?.SearchResult?.Request?.Query || "") +
          "</b>";
      });

      // focus on first new item after click Show more
      let items = document.querySelectorAll<HTMLElement>('.search-page__results-item'),
          listLength = items.length;
      if(document.querySelectorAll<HTMLElement>('.search-page__results-item').length > 16){
        let firstNewItem = ".search-page__results-item:nth-child(" + (listLength - 9) + ") .search-item__title";
        document.querySelector<HTMLElement>(firstNewItem)?.setAttribute('tabindex', '0');
        document.querySelector<HTMLElement>(firstNewItem)?.focus();
      }
    }
    // show the text if data empty
    else {
      if (
        data?.SearchResult?.Request?.Query != undefined &&
        data?.SearchResult?.Request?.Query != ""
      ) {
        if (data.SearchResult.Request.Page === 1) {
          totalResultLabel.forEach((el) => {
            el.innerHTML =
              "{0} {1}".format(
                data?.SearchResult?.TotalHits || 0,
                this.emptyResultForString
              ) +
              " <b>" +
              htmlEncode(data?.SearchResult?.Request?.Query || "") +
              "</b>";
          });
          itemsPlaceholder.forEach((el) => {
            el.innerHTML = this.emptyResultMessage || "";
          });
        } else {
          totalResultLabel.forEach((el) => {
            el.innerHTML =
              this.totalResultString?.format(data?.SearchResult?.TotalHits || 0) +
              " <b>" +
              htmlEncode(data?.SearchResult?.Request?.Query || "") +
              "</b>";
          });
        }
      } else {
        if (data?.SearchResult?.Request?.Page === 1) {
          itemsPlaceholder.forEach((el) => {
            el.innerHTML = "";
          });
          totalResultLabel.forEach((el) => {
            el.innerHTML = this.emptyQueryMessage || "";
          });
        }
      }
    }
  }

  getValueInput(selector: string) {
    const el = document.querySelector<HTMLInputElement>(selector);

    return el ? el.value : "";
  }

  setValueInput(selector: string, value: string) {
    const el = document.querySelector<HTMLInputElement>(selector);

    el && (el.value = value);
  }

  handelBlogError(error) {
    console.log("Error: " + JSON.stringify(error));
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
}

// attach the .equals method to Array's prototype to call it on any array
Array.prototype.equals = function (array) {
  // if the other array is a falsy value, return
  if (!array) return false;

  // compare lengths - can save a lot of time
  if (this.length != array.length) return false;

  for (var i = 0, l = this.length; i < l; i++) {
    // Check if we have nested arrays
    if (this[i] instanceof Array && array[i] instanceof Array) {
      // recurse into the nested arrays
      if (!this[i].equals(array[i])) return false;
    } else if (this[i] != array[i]) {
      // Warning - two different object instances will never be equal: {x:20} != {x:20}
      return false;
    }
  }
  return true;
};

// Hide method from for-in loops
Object.defineProperty(Array.prototype, "equals", { enumerable: false });

const selectSource = document.querySelector<HTMLElement>("#selectSource");
const selectContentType = document.querySelector<HTMLElement>("#selectContentType");
const selectCategory = document.querySelector<HTMLElement>("#selectCategory");
const selectMatch = document.querySelector<HTMLElement>("#selectMatch");
const selectSort = document.querySelector<HTMLElement>("#selectSort");
const sourcePillContainer = document.querySelector<HTMLElement>("#sourcePills");
const contentTypePillContainer = document.querySelector<HTMLElement>("#contentTypePills");
const categoryPillContainer = document.querySelector<HTMLElement>("#categoryPills");
const initialSelectMatch = selectMatch?.dataset.matchType ?? "any";

const gstSearchManager = new GstSearchManager({
  initIndex: 1,
  jumpToPage: 1,
  clickClearFilter: false,
  selectedSource: [],
  selectedContentTypes: [],
  selectedCategories: [],
  selectedSort: ["score"],
  selectedMatch: [initialSelectMatch],
  langMeta: "html",
  feedUrl: "/api/gstSearchContents",
  outPlaceholderSelector: '.search-page',
  itemsPlaceholderSelector: '.search-page__results-list',
  searchTextSelector: '#search-textfield',
  searchButtonSelector: '#search-submitbutton',
  querySelector: "#hidQuery",
  searchToggleOptionsSelector: "#searchToggleOptions",
  sourceSelector: selectSource && new Select(selectSource, sourcePillContainer),
  contentTypeSelector: selectContentType && new Select(selectContentType, contentTypePillContainer),
  categorySelector: selectCategory && new Select(selectCategory, categoryPillContainer),
  matchSelector: selectMatch && new Select(selectMatch),
  sortSelector: selectSort && new Select(selectSort),
  clearFiltersSelector: '#clearFilters',
  applyFiltersSelector: '#applyFilters',
  overlaySelector: ".search-page",
  totalResultLabelSelector: ".search-total-results",
  btnMoreSelector: "#btnMore",
})

export default GstSearchManager;
export { gstSearchManager }
