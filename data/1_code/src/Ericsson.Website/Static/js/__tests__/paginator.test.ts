import { afterEach, beforeEach, describe, expect, it, vi } from "vitest";

// Mock the handlebars template
vi.mock("@handlebars/paginator.hbs", () => ({
  default: vi.fn((data) => {
    const pages = data.pages || [];
    return `<ul class="pagination">${pages.map((page: any) => 
      `<li class="page" data-pagenum="${page.value}" tabindex="0">${page.text}</li>`
    ).join('')}</ul>`;
  })
}));

describe("Paginator", () => {
  let Paginator: any;
  let instance: any;

  beforeEach(async () => {
    // Dynamic import of the Paginator class
    const module = await import("@dotcom/typescripts/paginator");
    Paginator = module.default;

    // Mock window.innerWidth
    Object.defineProperty(window, 'innerWidth', {
      writable: true,
      configurable: true,
      value: 1024
    });

    // Mock window.addEventListener
    vi.spyOn(window, 'addEventListener').mockImplementation(() => {});

    // Setup DOM
    document.body.innerHTML = `
      <nav class="paginator">
        <div class="pagination-group-js">
          <div class="pagination"></div>
        </div>
      </nav>
      <div id="paginationCounter" size="10"></div>
    `;

    instance = new Paginator({
      outerSelector: '.pagination-group-js .pagination',
      pageItemsSelector: '.pagination-group-js .pagination .page',
      activeItemSelector: '.pagination-group-js .pagination>li.active',
      prevSelector: '.pagination-group-js .pagination>li.arrow-left',
      nextSelector: '.pagination-group-js .pagination>li.arrow-right',
      prevHtml: '<li data-value="left" class="arrow-left" tabindex="0" aria-label="Previous page"><i class="icon icon-arrow-left"></i></li>',
      nextHtml: '<li data-value="right" class="arrow-right" tabindex="0" aria-label="Next page"><i class="icon icon-arrow-right"></i></li>',
      counterSelector: '#paginationCounter',
      desktopItemCount: 7,
      mobileItemCount: 5,
      paginatorSelector: 'nav.paginator .pagination-group-js',
      htmlTemplate: '<ul class="pagination">{{#each pages}}<li class="page" data-pagenum="{{this.value}}" tabindex="0">{{this.text}}</li>{{/ each}}</ul>',
      pageCount: 0
    });
  });

  afterEach(() => {
    vi.restoreAllMocks();
    document.body.innerHTML = '';
  });

  describe("Constructor", () => {
    it("should initialize with correct properties", () => {
      expect(instance.outerSelector).toBe('.pagination-group-js .pagination');
      expect(instance.pageItemsSelector).toBe('.pagination-group-js .pagination .page');
      expect(instance.activeItemSelector).toBe('.pagination-group-js .pagination>li.active');
      expect(instance.prevSelector).toBe('.pagination-group-js .pagination>li.arrow-left');
      expect(instance.nextSelector).toBe('.pagination-group-js .pagination>li.arrow-right');
      expect(instance.counterSelector).toBe('#paginationCounter');
      expect(instance.desktopItemCount).toBe(7);
      expect(instance.mobileItemCount).toBe(5);
      expect(instance.paginatorSelector).toBe('nav.paginator .pagination-group-js');
      expect(instance.shownItems).toBe(7); // Desktop width
    });

    it("should set shownItems based on mobile width", () => {
      Object.defineProperty(window, 'innerWidth', {
        writable: true,
        configurable: true,
        value: 375
      });

      const mobileInstance = new Paginator({
        outerSelector: '.pagination-group-js .pagination',
        pageItemsSelector: '.pagination-group-js .pagination .page',
        activeItemSelector: '.pagination-group-js .pagination>li.active',
        prevSelector: '.pagination-group-js .pagination>li.arrow-left',
        nextSelector: '.pagination-group-js .pagination>li.arrow-right',
        prevHtml: '<li data-value="left" class="arrow-left" tabindex="0" aria-label="Previous page"><i class="icon icon-arrow-left"></i></li>',
        nextHtml: '<li data-value="right" class="arrow-right" tabindex="0" aria-label="Next page"><i class="icon icon-arrow-right"></i></li>',
        counterSelector: '#paginationCounter',
        desktopItemCount: 7,
        mobileItemCount: 5,
        paginatorSelector: 'nav.paginator .pagination-group-js',
        pageCount: 0
      });

      expect(mobileInstance.shownItems).toBe(5);
    });

    it("should add resize event listener", () => {
      expect(window.addEventListener).toHaveBeenCalledWith('resize', expect.any(Function), false);
    });
  });

  describe("getRange", () => {
    it("should return empty array for single page", () => {
      const result = instance.getRange(1, 1);
      expect(result).toEqual([]);
    });

    it("should return correct range for small number of pages", () => {
      const result = instance.getRange(1, 3);
      expect(result).toEqual([
        { text: 1, value: 1 },
        { text: 2, value: 2 },
        { text: 3, value: 3 }
      ]);
    });

    it("should return correct range for current page in middle", () => {
      const result = instance.getRange(5, 10);
      expect(result.length).toBeGreaterThan(0);
      expect(result.some((page: any) => page.text === 5 && page.value === 5)).toBe(true);
    });

    it("should include dots for large ranges", () => {
      const result = instance.getRange(5, 20);
      expect(result.some((page: any) => page.text === '...' && page.value === null)).toBe(true);
    });

    it("should handle current page at start", () => {
      const result = instance.getRange(1, 10);
      expect(result[0]).toEqual({ text: 1, value: 1 });
    });

    it("should handle current page at end", () => {
      const result = instance.getRange(10, 10);
      expect(result[result.length - 1]).toEqual({ text: 10, value: 10 });
    });
  });

  describe("initialRenderPages", () => {
    it("should render pages and register listeners", () => {
      const changeCallback = vi.fn();
      const querySelectorAllSpy = vi.spyOn(document, 'querySelectorAll');
      const registerListenersSpy = vi.spyOn(instance, 'registerListeners');
      const removeOldPaginationSpy = vi.spyOn(instance, 'removeOldPagination');

      instance.initialRenderPages(1, 5, changeCallback);

      expect(instance.pageCount).toBe(5);
      expect(querySelectorAllSpy).toHaveBeenCalledWith('nav.paginator .pagination-group-js');
      expect(registerListenersSpy).toHaveBeenCalledWith(1, 5, changeCallback);
      expect(removeOldPaginationSpy).toHaveBeenCalled();
    });
  });

  describe("renderPages", () => {
    it("should render pages with counter and register listeners", () => {
      const changeCallback = vi.fn();
      const querySelectorAllSpy = vi.spyOn(document, 'querySelectorAll');
      const registerListenersSpy = vi.spyOn(instance, 'registerListeners');
      const showCounterSpy = vi.spyOn(instance, 'showCounter');
      const removeOldPaginationSpy = vi.spyOn(instance, 'removeOldPagination');

      instance.renderPages(1, 5, 50, changeCallback);

      expect(instance.pageCount).toBe(5);
      expect(querySelectorAllSpy).toHaveBeenCalledWith('nav.paginator .pagination-group-js');
      expect(registerListenersSpy).toHaveBeenCalledWith(1, 5, changeCallback);
      expect(showCounterSpy).toHaveBeenCalledWith(1, 50);
      expect(removeOldPaginationSpy).toHaveBeenCalled();
    });
  });

  describe("removeOldPagination", () => {
    it("should remove hidden pagination groups", () => {
      document.body.innerHTML = `
        <nav class="paginator">
          <div class="pagination-group-js">
            <div class="pagination"></div>
          </div>
          <div class="pagination-group hidden">
            <div class="pagination"></div>
          </div>
        </nav>
      `;

      const removeSpy = vi.spyOn(Element.prototype, 'remove');
      instance.removeOldPagination();

      expect(removeSpy).toHaveBeenCalled();
    });
  });

  describe("gotoPage", () => {
    it("should call pageChange callback when provided", () => {
      const pageChange = vi.fn();
      instance.gotoPage(3, pageChange);
      expect(pageChange).toHaveBeenCalledWith(3);
    });

    it("should not call pageChange when undefined", () => {
      const pageChange = vi.fn();
      instance.gotoPage(3, undefined);
      expect(pageChange).not.toHaveBeenCalled();
    });
  });

  describe("showPrev", () => {
    it("should add previous button when not present", () => {
      const insertAdjacentHTMLSpy = vi.spyOn(Element.prototype, 'insertAdjacentHTML');
      instance.showPrev();
      expect(insertAdjacentHTMLSpy).toHaveBeenCalledWith('afterbegin', instance.prevHtml);
    });

    it("should not add previous button when already present", () => {
      document.body.innerHTML = `
        <div class="pagination-group-js">
          <div class="pagination-diff">
            <li class="arrow-left"></li>
          </div>
        </div>
      `;

      const insertAdjacentHTMLSpy = vi.spyOn(Element.prototype, 'insertAdjacentHTML');
      instance.showPrev();
      expect(insertAdjacentHTMLSpy).not.toHaveBeenCalled();
    });
  });

  describe("showNext", () => {
    it("should add next button when not present", () => {
      const insertAdjacentHTMLSpy = vi.spyOn(Element.prototype, 'insertAdjacentHTML');
      instance.showNext();
      expect(insertAdjacentHTMLSpy).toHaveBeenCalledWith('beforeend', instance.nextHtml);
    });

    it("should not add next button when already present", () => {
      document.body.innerHTML = `
        <div class="pagination-group-js">
          <div class="pagination-diff">
            <li class="arrow-right"></li>
          </div>
        </div>
      `;

      const insertAdjacentHTMLSpy = vi.spyOn(Element.prototype, 'insertAdjacentHTML');
      instance.showNext();
      expect(insertAdjacentHTMLSpy).not.toHaveBeenCalled();
    });
  });

  describe("registerListeners", () => {
    beforeEach(() => {
      document.body.innerHTML = `
        <nav class="paginator">
          <div class="pagination-group-js">
            <div class="pagination">
              <li class="page" data-pagenum="1" tabindex="0">1</li>
              <li class="page" data-pagenum="2" tabindex="0">2</li>
              <li class="page" data-pagenum="3" tabindex="0">3</li>
            </div>
          </div>
        </nav>
      `;
    });

    it("should set active class on current page", () => {
      instance.registerListeners(2, 3);
      const activeElement = document.querySelector('.page[data-pagenum="2"]');
      expect(activeElement?.classList.contains('active')).toBe(true);
      expect(activeElement?.getAttribute('aria-current')).toBe('page');
    });

    it("should add click event listeners to page items", () => {
      const pageChange = vi.fn();
      const addEventListenerSpy = vi.spyOn(Element.prototype, 'addEventListener');
      
      instance.registerListeners(1, 3, pageChange);
      
      expect(addEventListenerSpy).toHaveBeenCalledWith('click', expect.any(Function));
    });

    it("should add keydown event listeners to page items", () => {
      const pageChange = vi.fn();
      const addEventListenerSpy = vi.spyOn(Element.prototype, 'addEventListener');
      
      instance.registerListeners(1, 3, pageChange);
      
      expect(addEventListenerSpy).toHaveBeenCalledWith('keydown', expect.any(Function));
    });

    it("should show prev and next buttons when pageCount > 1", () => {
      const showPrevSpy = vi.spyOn(instance, 'showPrev');
      const showNextSpy = vi.spyOn(instance, 'showNext');
      
      instance.registerListeners(1, 3);
      
      expect(showPrevSpy).toHaveBeenCalled();
      expect(showNextSpy).toHaveBeenCalled();
    });

    it("should not show prev and next buttons when pageCount <= 1", () => {
      const showPrevSpy = vi.spyOn(instance, 'showPrev');
      const showNextSpy = vi.spyOn(instance, 'showNext');
      
      instance.registerListeners(1, 1);
      
      expect(showPrevSpy).not.toHaveBeenCalled();
      expect(showNextSpy).not.toHaveBeenCalled();
    });

    it("should disable prev button on first page", () => {
      document.body.innerHTML = `
        <nav class="paginator">
          <div class="pagination-group-js">
            <div class="pagination">
              <li class="arrow-left"></li>
            </div>
          </div>
        </nav>
      `;

      instance.registerListeners(1, 3);
      const prevButton = document.querySelector('.arrow-left');
      expect(prevButton?.classList.contains('disabled')).toBe(true);
    });

    it("should disable next button on last page", () => {
      document.body.innerHTML = `
        <nav class="paginator">
          <div class="pagination-group-js">
            <div class="pagination">
              <li class="arrow-right"></li>
            </div>
          </div>
        </nav>
      `;

      instance.registerListeners(3, 3);
      const nextButton = document.querySelector('.arrow-right');
      expect(nextButton?.classList.contains('disabled')).toBe(true);
    });
  });

  describe("showCounter", () => {
    beforeEach(() => {
      document.body.innerHTML = `
        <div id="paginationCounter" size="10"></div>
      `;
    });

    it("should show correct counter for first page", () => {
      instance.showCounter(1, 25);
      const counter = document.querySelector('#paginationCounter');
      expect(counter?.innerHTML).toBe('1 - 10 of 25');
    });

    it("should show correct counter for middle page", () => {
      instance.showCounter(2, 25);
      const counter = document.querySelector('#paginationCounter');
      expect(counter?.innerHTML).toBe('11 - 20 of 25');
    });

    it("should show correct counter for last page", () => {
      instance.showCounter(3, 25);
      const counter = document.querySelector('#paginationCounter');
      expect(counter?.innerHTML).toBe('21 - 25 of 25');
    });

    it("should show correct counter when total is less than page size", () => {
      instance.showCounter(1, 5);
      const counter = document.querySelector('#paginationCounter');
      expect(counter?.innerHTML).toBe('1 - 5 of 5');
    });

    it("should show empty string when pageSize is 0", () => {
      document.body.innerHTML = `
        <div id="paginationCounter" size="0"></div>
      `;
      instance.showCounter(1, 25);
      const counter = document.querySelector('#paginationCounter');
      expect(counter?.innerHTML).toBe('');
    });

    it("should show empty string when total is 0", () => {
      instance.showCounter(1, 0);
      const counter = document.querySelector('#paginationCounter');
      expect(counter?.innerHTML).toBe('');
    });
  });

  describe("Event handling", () => {
    beforeEach(() => {
      document.body.innerHTML = `
        <nav class="paginator">
          <div class="pagination-group-js">
            <div class="pagination">
              <li class="page" data-pagenum="1" tabindex="0">1</li>
              <li class="page" data-pagenum="2" tabindex="0">2</li>
              <li class="arrow-left"></li>
              <li class="arrow-right"></li>
            </div>
          </div>
        </nav>
      `;
    });

    it("should handle page click event", () => {
      const pageChange = vi.fn();
      const preventDefaultSpy = vi.spyOn(Event.prototype, 'preventDefault');
      
      instance.registerListeners(1, 3, pageChange);
      
      const pageElement = document.querySelector('.page[data-pagenum="2"]') as HTMLElement;
      const clickEvent = new Event('click');
      pageElement.dispatchEvent(clickEvent);
      
      expect(preventDefaultSpy).toHaveBeenCalled();
      expect(pageChange).toHaveBeenCalledWith("2");
    });

    it("should handle page keydown event with Enter key", () => {
      const pageChange = vi.fn();
      const preventDefaultSpy = vi.spyOn(Event.prototype, 'preventDefault');
      
      instance.registerListeners(1, 3, pageChange);
      
      const pageElement = document.querySelector('.page[data-pagenum="2"]') as HTMLElement;
      const keydownEvent = new KeyboardEvent('keydown', { keyCode: 13 });
      pageElement.dispatchEvent(keydownEvent);
      
      expect(preventDefaultSpy).toHaveBeenCalled();
      expect(pageChange).toHaveBeenCalledWith("2");
      expect(instance.keepFocus).toBe(true);
    });

    it("should not handle page keydown event with non-Enter key", () => {
      const pageChange = vi.fn();
      
      instance.registerListeners(1, 3, pageChange);
      
      const pageElement = document.querySelector('.page[data-pagenum="2"]') as HTMLElement;
      const keydownEvent = new KeyboardEvent('keydown', { keyCode: 27 });
      pageElement.dispatchEvent(keydownEvent);
      
      expect(pageChange).not.toHaveBeenCalled();
    });

    it("should not handle click on active page", () => {
      const pageChange = vi.fn();
      
      instance.registerListeners(1, 3, pageChange);
      
      const activePage = document.querySelector('.page[data-pagenum="1"]') as HTMLElement;
      const clickEvent = new Event('click');
      activePage.dispatchEvent(clickEvent);
      
      expect(pageChange).not.toHaveBeenCalled();
    });

    it("should handle prev button click", () => {
      const pageChange = vi.fn();
      
      instance.registerListeners(2, 3, pageChange);
      
      const prevButton = document.querySelector('.arrow-left') as HTMLElement;
      const clickEvent = new Event('click');
      prevButton.dispatchEvent(clickEvent);
      
      expect(pageChange).toHaveBeenCalledWith(1);
    });

    it("should handle next button click", () => {
      const pageChange = vi.fn();
      
      instance.registerListeners(2, 3, pageChange);
      
      const nextButton = document.querySelector('.arrow-right') as HTMLElement;
      const clickEvent = new Event('click');
      nextButton.dispatchEvent(clickEvent);
      
      expect(pageChange).toHaveBeenCalledWith(3);
    });

    it("should not handle click on disabled prev button", () => {
      const pageChange = vi.fn();
      
      instance.registerListeners(1, 3, pageChange);
      
      const prevButton = document.querySelector('.arrow-left') as HTMLElement;
      const clickEvent = new Event('click');
      prevButton.dispatchEvent(clickEvent);
      
      expect(pageChange).not.toHaveBeenCalled();
    });

    it("should not handle click on disabled next button", () => {
      const pageChange = vi.fn();
      
      instance.registerListeners(3, 3, pageChange);
      
      const nextButton = document.querySelector('.arrow-right') as HTMLElement;
      const clickEvent = new Event('click');
      nextButton.dispatchEvent(clickEvent);
      
      expect(pageChange).not.toHaveBeenCalled();
    });
  });
});
