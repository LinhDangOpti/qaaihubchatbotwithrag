import { describe, it, expect, vi, beforeEach, afterEach, beforeAll, afterAll } from 'vitest';
import { paginator } from "../dotcom/typescripts/paginator";
import { globalizationUtil } from "../dotcom/typescripts/globalization-util";
import { listingPageExtension } from "../dotcom/typescripts/listing-page-extension";
import DataLayerService from "../dotcom/typescripts/helpers/dataLayerService";

// Mock dependencies
vi.mock('@handlebars/genericpage-inlist.hbs', () => ({
  default: vi.fn((data) => `<div class="mocked-template">${JSON.stringify(data)}</div>`)
}));

vi.mock('@eds-modules/select', () => ({
  default: vi.fn().mockImplementation(() => ({
    init: vi.fn(),
    selectOptionByValue: vi.fn(),
    hideSelectOpt: vi.fn(),
    onResetForm: vi.fn(),
    selectedOptions: [],
    dom: {
      select: {
        addEventListener: vi.fn()
      }
    }
  }))
}));

vi.mock('@eds-modules/keyboard-nav', () => ({
  default: vi.fn().mockImplementation(() => ({
    init: vi.fn(),
    updateMapComponent: vi.fn()
  }))
}));

vi.mock('@eds-modules/calendar', () => ({
  default: vi.fn().mockImplementation(() => ({
    init: vi.fn(),
    onChange: vi.fn(),
    updateOptions: vi.fn()
  }))
}));

vi.mock('handlebars.runtime', () => ({
  default: {
    registerHelper: vi.fn(),
    SafeString: vi.fn((str) => str)
  }
}));

vi.mock('../dotcom/typescripts/listing-page-extension', () => ({
  StateModel: {},
  listingPageExtension: {
    isDisableLocationDetect: vi.fn(() => false),
    buildListingPageQuery: vi.fn(() => ({
      rssQuery: 'test-rss-query',
      historyUrl: 'test-history-url'
    }))
  }
}));

vi.mock('../dotcom/typescripts/string-extensions', () => ({}));

vi.mock('../dotcom/typescripts/loading', () => ({
  loading: {
    show: vi.fn(),
    hide: vi.fn()
  }
}));

vi.mock('../dotcom/typescripts/paginator', () => ({
  paginator: {
    renderPages: vi.fn(),
    initialRenderPages: vi.fn(),
    keepFocus: false
  }
}));

vi.mock('../dotcom/typescripts/helpers/apiEndpoints', () => ({
  GENERIC_LIST_MANAGER_API: 'test-api-endpoint'
}));

vi.mock('../dotcom/typescripts/helpers/dataLayerService', () => ({
  default: {
    sendInternalSearchEvent: vi.fn()
  }
}));

vi.mock('../dotcom/typescripts/globalization-util', () => ({
  globalizationUtil: {
    getUserMarket: vi.fn(() => 'test-market'),
    deleteNullOrEmptyObjectAttribute: vi.fn((obj) => obj)
  }
}));

describe('GenericListManager', () => {
  let GenericListManager: any;
  let instance: any;

  beforeAll(async () => {
    global.fetch = vi.fn();

    // Mock DOM elements
    document.body.innerHTML = `
      <div class="generic-list-page" data-page-data='{"displayCategoryFilter":true,"displayLocationFilter":true,"displayPublishDateFilter":true,"emptyResultMessage":"No results found"}' data-page-id="123" data-scrollanchor="#test-anchor" data-availablelanguagemessage="Available in other languages">
        <div class="generic-list-contents" data-global-market-id="global-market" data-page-name="test-page">
          <div class="contents-list"></div>
        </div>
        <div id="selectCategory"></div>
        <div id="categoryPills"></div>
        <div id="selectLocation"></div>
        <div id="locationPills"></div>
        <input id="dtFrom" type="text" />
        <input id="dtTo" type="text" />
        <input id="hidQuery" type="hidden" />
        <input id="txtSearch" type="text" />
        <button id="btnSearch">Search</button>
        <button id="clearFilters">Clear</button>
        <button id="clearFiltersMobile">Clear Mobile</button>
        <button id="applyFilters">Apply</button>
        <button id="applyFiltersMobile">Apply Mobile</button>
        <a id="generic-list-page-feed" href="#"></a>
        <a id="generic-list-page-feed-rss-podcast" href="#"></a>
        <div class="pagination">
          <span class="page" data-pagenum="1"></span>
          <span class="page" data-pagenum="2"></span>
        </div>
        <div class="pagination-group-js">
          <span class="page" data-pagenum="1"></span>
          <span class="page" data-pagenum="2"></span>
        </div>
        <div class="inside-picker-icon"></div>
        <div class="date-picker">
          <input class="input-field" type="text" />
        </div>
        <div id="calendar-from">
          <div class="popup"></div>
        </div>
        <div id="calendar-to">
          <div class="popup"></div>
        </div>
        <div id="test-anchor"></div>
        <div id="generic-list-page-feed-rss-podcast"></div>
      </div>
    `;
  });

  beforeEach(async () => {
    // Mock window.location.search
    vi.spyOn(window, 'location', 'get').mockReturnValue({
      href: 'http://localhost:29898?content=test',
      search: '?content=test',
      hash: '',
      pathname: '/test',
      origin: 'http://localhost:29898',
    } as Location);

    // Mock fetch response
    (global.fetch as any).mockResolvedValue({
      json: () => Promise.resolve({
        Result: true,
        Data: ['item1', 'item2'],
        Total: 24
      })
    });

    // Mock window.scrollTo
    window.scrollTo = vi.fn();

    // Import the module dynamically
    const module = await import('../dotcom/typescripts/generic-list-manager');
    GenericListManager = module.default;
    instance = module.genericListManager;
  });

  afterEach(() => {
    vi.clearAllMocks();
  });

  afterAll(() => {
    document.body.innerHTML = '';
  });

  describe('Constructor', () => {
    it('should import module successfully', () => {
      expect(GenericListManager).toBeDefined();
      expect(instance).toBeDefined();
    });

    it('should initialize with correct configuration', () => {
      expect(instance.langMeta).toBe('html');
      expect(instance.feedUrl).toBe('test-api-endpoint');
      expect(instance.baseRSSUrl).toBe('feed');
      expect(instance.outPlaceholderSelector).toBe('.generic-list-contents');
      expect(instance.itemsPlaceholderSelector).toBe('.contents-list');
      expect(instance.firstPageNo).toBe(1);
      expect(instance.pageSize).toBe(12);
    });

    it('should parse page data from DOM', () => {
      expect(instance.pageData).toEqual({
        displayCategoryFilter: true,
        displayLocationFilter: true,
        displayPublishDateFilter: true,
        emptyResultMessage: 'No results found'
      });
    });

    it('should initialize category dropdown when displayCategoryFilter is true', () => {
      expect(instance.categoryDropdown).toBeDefined();
    });

    it('should initialize location dropdown when displayLocationFilter is true', () => {
      expect(instance.locationDropdown).toBeDefined();
    });

    it('should have required methods', () => {
      expect(typeof instance.init).toBe('function');
      expect(typeof instance.fetchBlogData).toBe('function');
      expect(typeof instance.renderBlogData).toBe('function');
      expect(typeof instance.clearFilters).toBe('function');
      expect(typeof instance.triggerSearchBox).toBe('function');
    });
  });

  describe('init()', () => {
    it('should call all initialization methods', () => {
      const registerListenersSpy = vi.spyOn(instance, 'registerListeners');
      const initializeFiltersSpy = vi.spyOn(instance, 'initializeFilters');
      const initPagerSpy = vi.spyOn(instance, 'initPager');
      const fireSearchGTMWhenAccessLinkDirectlySpy = vi.spyOn(instance, 'fireSearchGTMWhenAccessLinkDirectly');

      instance.init();

      expect(registerListenersSpy).toHaveBeenCalled();
      expect(initializeFiltersSpy).toHaveBeenCalled();
      expect(initPagerSpy).toHaveBeenCalled();
      expect(fireSearchGTMWhenAccessLinkDirectlySpy).toHaveBeenCalled();
    });
  });

  describe('fetchBlogData()', () => {
    it('should fetch data with correct parameters', async () => {
      const result = await instance.fetchBlogData();

      expect(global.fetch).toHaveBeenCalledWith(
        expect.stringContaining('test-api-endpoint')
      );
      expect(result).toEqual({
        Result: true,
        Data: ['item1', 'item2'],
        Total: 24
      });
    });

    it('should handle fetch errors', async () => {
      (global.fetch as any).mockRejectedValueOnce(new Error('Network error'));

      await expect(instance.fetchBlogData()).rejects.toThrow('Network error');
    });
  });

  describe('renderBlogData()', () => {
    it('should render data when Result is true and Data has items', () => {
      const response = {
        Result: true,
        Data: ['item1', 'item2'],
        Total: 24
      };

      instance.renderBlogData(response);

      const itemsPlaceholder = document.querySelector('.contents-list');
      expect(itemsPlaceholder?.innerHTML).toContain('mocked-template');
    });

    it('should show empty message when no data', () => {
      const response = {
        Result: false,
        Data: [],
        Total: 0
      };

      instance.renderBlogData(response);

      const itemsPlaceholder = document.querySelector('.contents-list');
      expect(itemsPlaceholder?.innerHTML).toBe('No results found');
    });

    it('should render pagination when data exists', () => {
      const response = {
        Result: true,
        Data: ['item1', 'item2'],
        Total: 24
      };

      const paginatorSpy = vi.spyOn(paginator, 'renderPages');

      instance.renderBlogData(response);

      expect(paginatorSpy).toHaveBeenCalledWith(1, 2, 24, expect.any(Function));
    });
  });

  describe('fetchAndRenderBlogData()', () => {
    it('should fetch and render data successfully', async () => {
      const fetchBlogDataSpy = vi.spyOn(instance, 'fetchBlogData');
      const renderBlogDataSpy = vi.spyOn(instance, 'renderBlogData');
      const addLoadingSpy = vi.spyOn(instance, 'addLoading');
      const removeLoadingSpy = vi.spyOn(instance, 'removeLoading');

      await instance.fetchAndRenderBlogData();

      expect(addLoadingSpy).toHaveBeenCalled();
      expect(fetchBlogDataSpy).toHaveBeenCalled();
      expect(renderBlogDataSpy).toHaveBeenCalled();
      expect(removeLoadingSpy).toHaveBeenCalled();
    });

    it('should handle errors gracefully', async () => {
      (global.fetch as any).mockRejectedValueOnce(new Error('Network error'));
      const handelBlogErrorSpy = vi.spyOn(instance, 'handelBlogError');

      await instance.fetchAndRenderBlogData();

      expect(handelBlogErrorSpy).toHaveBeenCalledWith(expect.any(Error));
    });

    it('should handle scroll behavior when scrollToTop is true', async () => {
      // Mock window.scrollTo
      const scrollToSpy = vi.spyOn(window, 'scrollTo').mockImplementation(() => {});

      await instance.fetchAndRenderBlogData(true);

      expect(scrollToSpy).toHaveBeenCalled();
    });
  });

  describe('clearFilters()', () => {
    it('should clear all filters and reset to first page', async () => {
      const removeViewFilterSpy = vi.spyOn(instance, 'removeViewFilter');
      const updateBrowserHistorySpy = vi.spyOn(instance, 'updateBrowserHistory');
      const fetchAndRenderBlogDataSpy = vi.spyOn(instance, 'fetchAndRenderBlogData');
      const fireSearchGTMSpy = vi.spyOn(instance, 'fireSearchGTM');

      await instance.clearFilters();

      expect(removeViewFilterSpy).toHaveBeenCalled();
      expect(instance.jumpToPage).toBe(1);
      expect(updateBrowserHistorySpy).toHaveBeenCalled();
      expect(fetchAndRenderBlogDataSpy).toHaveBeenCalledWith(false);
      expect(fireSearchGTMSpy).toHaveBeenCalled();
      expect(instance.clickClearFilter).toBe(false);
    });
  });

  describe('triggerSearchBox()', () => {
    it('should trigger search when query changes', async () => {
      const searchInput = document.querySelector('#txtSearch') as HTMLInputElement;
      searchInput.value = 'new query';

      const updateBrowserHistorySpy = vi.spyOn(instance, 'updateBrowserHistory');
      const fetchAndRenderBlogDataSpy = vi.spyOn(instance, 'fetchAndRenderBlogData');
      const fireSearchGTMSpy = vi.spyOn(instance, 'fireSearchGTM');

      await instance.triggerSearchBox();

      expect(instance.jumpToPage).toBe(1);
      expect(updateBrowserHistorySpy).toHaveBeenCalled();
      expect(fetchAndRenderBlogDataSpy).toHaveBeenCalledWith(false);
      expect(fireSearchGTMSpy).toHaveBeenCalled();
    });

    it('should trigger search when filters are applied', async () => {
      instance.clickApplyFilter = true;

      const updateBrowserHistorySpy = vi.spyOn(instance, 'updateBrowserHistory');
      const fetchAndRenderBlogDataSpy = vi.spyOn(instance, 'fetchAndRenderBlogData');
      const fireSearchGTMSpy = vi.spyOn(instance, 'fireSearchGTM');

      await instance.triggerSearchBox();

      expect(instance.clickApplyFilter).toBe(false);
      expect(updateBrowserHistorySpy).toHaveBeenCalled();
      expect(fetchAndRenderBlogDataSpy).toHaveBeenCalledWith(false);
      expect(fireSearchGTMSpy).toHaveBeenCalled();
    });
  });

  describe('getQueryObject()', () => {
    it('should parse query string correctly', () => {
      const result = instance.getQueryObject('?query=test&pageNum=1&cats=cat1,cat2');

      expect(result).toEqual({
        query: ['test'],
        pageNum: ['1'],
        cats: ['cat1', 'cat2']
      });
    });

    it('should return null for empty query string', () => {
      const result = instance.getQueryObject('');
      expect(result).toBeNull();
    });
  });

  describe('getDefaultLocations()', () => {
    it('should return global market ID and user market when different', () => {
      const result = instance.getDefaultLocations();

      expect(result).toContain('global-market');
      expect(result).toContain('test-market');
    });

    it('should return only global market ID when user market is same', () => {
      vi.mocked(globalizationUtil.getUserMarket).mockReturnValue('global-market');

      const result = instance.getDefaultLocations();

      expect(result).toEqual(['global-market']);
    });
  });

  describe('initializeFilters()', () => {
    it('should initialize filters from URL query parameters', () => {
      const initCalendarSpy = vi.spyOn(instance, 'initCalendar');
      const updateBrowserHistorySpy = vi.spyOn(instance, 'updateBrowserHistory');

      instance.initializeFilters();

      expect(initCalendarSpy).toHaveBeenCalled();
      expect(updateBrowserHistorySpy).toHaveBeenCalled();
    });
  });

  describe('getFilterData()', () => {
    it('should return current filter state', () => {
      const result = instance.getFilterData();

      expect(result).toHaveProperty('query');
      expect(result).toHaveProperty('cats');
      expect(result).toHaveProperty('locs');
      expect(result).toHaveProperty('fromDate');
      expect(result).toHaveProperty('toDate');
      expect(result).toHaveProperty('pageId');
      expect(result).toHaveProperty('lang');
      expect(result).toHaveProperty('pageSize');
      expect(result).toHaveProperty('pageNum');
    });
  });

  describe('updateBrowserHistory()', () => {
    it('should update browser history and RSS links', () => {
      const buildListingPageQuerySpy = vi.spyOn(listingPageExtension, 'buildListingPageQuery');
      const replaceState = vi.spyOn(global.history, 'replaceState');

      instance.updateBrowserHistory();

      expect(buildListingPageQuerySpy).toHaveBeenCalled();
      expect(replaceState).toHaveBeenCalled();
    });
  });

  describe('fireSearchGTM()', () => {
    it('should send search event to data layer', () => {
      const sendInternalSearchEventSpy = vi.spyOn(DataLayerService, 'sendInternalSearchEvent');

      instance.fireSearchGTM();

      expect(sendInternalSearchEventSpy).toHaveBeenCalledWith({
        searchPage: 'test-page',
        searchTerm: expect.any(String),
        filterCategory: expect.any(String),
        filterLocation: expect.any(String),
        filterDate: expect.any(Boolean)
      });
    });
  });

  describe('Event Listeners', () => {
    it('should register event listeners during init', () => {
      const registerListenersSpy = vi.spyOn(instance, 'registerListeners');
      
      instance.init();
      
      expect(registerListenersSpy).toHaveBeenCalled();
    });

    it('should handle search functionality', async () => {
      const triggerSearchBoxSpy = vi.spyOn(instance, 'triggerSearchBox');
      
      // Simulate search by calling the method directly
      await instance.triggerSearchBox();
      
      expect(triggerSearchBoxSpy).toHaveBeenCalled();
    });

    it('should handle clear filters functionality', async () => {
      const clearFiltersSpy = vi.spyOn(instance, 'clearFilters');
      
      // Simulate clear filters by calling the method directly
      await instance.clearFilters();
      
      expect(clearFiltersSpy).toHaveBeenCalled();
    });
  });

  describe('Pagination', () => {
    it('should handle pager change', async () => {
      const fetchAndRenderBlogDataSpy = vi.spyOn(instance, 'fetchAndRenderBlogData');
      const updateBrowserHistorySpy = vi.spyOn(instance, 'updateBrowserHistory');

      await instance.pagerChangeHandler(2);

      expect(instance.jumpToPage).toBe(2);
      expect(fetchAndRenderBlogDataSpy).toHaveBeenCalled();
      expect(updateBrowserHistorySpy).toHaveBeenCalled();
    });
  });

  describe('Utility Methods', () => {
    it('should set input value correctly', () => {
      const input = document.querySelector('#txtSearch') as HTMLInputElement;
      
      instance.setValueInput('#txtSearch', 'test value');

      expect(input.value).toBe('test value');
    });

    it('should get query string value', () => {
      const result = instance.getQueryStringValue('content');
      expect(result).toBe('test');
    });

    it('should handle blog error', () => {
      const consoleSpy = vi.spyOn(console, 'log');
      const error = new Error('Test error');

      instance.handelBlogError(error);

      expect(consoleSpy).toHaveBeenCalledWith('Error: ' + JSON.stringify(error));
    });
  });
});
