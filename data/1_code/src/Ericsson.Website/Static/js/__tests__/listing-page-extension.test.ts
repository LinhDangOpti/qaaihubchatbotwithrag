import { afterEach, beforeEach, describe, expect, it, vi } from "vitest";

describe("ListingPageExtension", () => {
  let ListingPageExtension: any;
  let instance: any;

  beforeEach(async () => {
    // Dynamic import of the ListingPageExtension class
    const module = await import("@dotcom/typescripts/listing-page-extension");
    ListingPageExtension = module.default;

    instance = new ListingPageExtension();
  });

  afterEach(() => {
    vi.clearAllMocks();
  });

  describe("Constructor", () => {
    it("should create a new instance", () => {
      expect(instance).toBeInstanceOf(ListingPageExtension);
    });
  });

  describe("isDisableLocationDetect", () => {
    it("should return true when disableLocationDetect parameter is 'true'", () => {
      vi.spyOn(window, 'location', 'get').mockReturnValue({
          href: 'http://localhost:29898/test-page?disableLocationDetect=true',
      } as Location);

      expect(instance.isDisableLocationDetect()).toBe(true);
    });

    it("should return true when disableLocationDetect parameter is 'TRUE' (case insensitive)", () => {
      vi.spyOn(window, 'location', 'get').mockReturnValue({
          href: 'http://localhost:29898/test-page?disableLocationDetect=TRUE',
      } as Location);

      expect(instance.isDisableLocationDetect()).toBe(true);
    });

    it("should return false when disableLocationDetect parameter is 'false'", () => {
      vi.spyOn(window, 'location', 'get').mockReturnValue({
          href: 'http://localhost:29898/test-page?disableLocationDetect=false',
      } as Location);

      expect(instance.isDisableLocationDetect()).toBe(false);
    });

    it("should return false when disableLocationDetect parameter is not present", () => {
      vi.spyOn(window, 'location', 'get').mockReturnValue({
          href: 'http://localhost:29898/test-page',
      } as Location);

      expect(instance.isDisableLocationDetect()).toBe(false);
    });

    it("should return false when disableLocationDetect parameter is empty", () => {
      vi.spyOn(window, 'location', 'get').mockReturnValue({
          href: 'http://localhost:29898/test-page?disableLocationDetect=',
      } as Location);

      expect(instance.isDisableLocationDetect()).toBe(false);
    });
  });

  describe("buildListingPageQuery", () => {
    beforeEach(() => {
      vi.spyOn(window, 'location', 'get').mockReturnValue({
        href: 'http://localhost:29898/test-page',
        pathname: '/test-page',
        search: ''
      } as Location);
    });

    it("should return empty result when data is null", () => {
      const result = instance.buildListingPageQuery(null);
      expect(result).toEqual({ rssQuery: '', historyUrl: '' });
    });

    it("should return empty result when data is undefined", () => {
      const result = instance.buildListingPageQuery(undefined);
      expect(result).toEqual({ rssQuery: '', historyUrl: '' });
    });

    it("should build query with basic parameters", () => {
      const data = {
        cats: 'technology',
        authors: 'john',
        page: 1
      };

      const result = instance.buildListingPageQuery(data);

      expect(result.rssQuery).toBe('/test-page/feed?cats=technology&authors=john&page=1');
      expect(result.historyUrl).toBe('/test-page?cats=technology&authors=john&page=1');
    });

    it("should remove disableLocationDetect from data when it's not true", () => {
      const data = {
        cats: 'technology',
        disableLocationDetect: false,
        page: 1
      };

      const result = instance.buildListingPageQuery(data);

      expect(result.rssQuery).toBe('/test-page/feed?cats=technology&page=1');
      expect(result.historyUrl).toBe('/test-page?cats=technology&page=1');
    });

    it("should keep disableLocationDetect in data when it's true", () => {
      const data = {
        cats: 'technology',
        disableLocationDetect: true,
        page: 1
      };

      const result = instance.buildListingPageQuery(data);

      expect(result.rssQuery).toBe('/test-page/feed?cats=technology&disableLocationDetect=true&page=1');
      expect(result.historyUrl).toBe('/test-page?cats=technology&page=1');
    });

    it("should use custom base RSS URL", () => {
      const data = {
        cats: 'technology',
        page: 1
      };

      const result = instance.buildListingPageQuery(data, 'custom-feed');

      expect(result.rssQuery).toBe('/test-page/custom-feed?cats=technology&page=1');
      expect(result.historyUrl).toBe('/test-page?cats=technology&page=1');
    });

    it("should handle complex data with various types", () => {
      const data = {
        cats: 'technology',
        authors: 'john,doe',
        locs: 'US,UK',
        query: 'test search',
        page: 2,
        size: 20,
        features: 'feature1,feature2',
        sorting: 'date',
        match: 'all',
        pageSize: '25',
        pageNum: '3',
        customParam: 'customValue'
      };

      const result = instance.buildListingPageQuery(data);

      expect(result.rssQuery).toContain('/test-page/feed?');
      expect(result.rssQuery).toContain('cats=technology');
      expect(result.rssQuery).toContain('authors=john,doe');
      expect(result.rssQuery).toContain('locs=US,UK');
      expect(result.rssQuery).toContain('query=test+search');
      expect(result.rssQuery).toContain('page=2');
      expect(result.rssQuery).toContain('size=20');
      expect(result.rssQuery).toContain('features=feature1,feature2');
      expect(result.rssQuery).toContain('sorting=date');
      expect(result.rssQuery).toContain('match=all');
      expect(result.rssQuery).toContain('pageSize=25');
      expect(result.rssQuery).toContain('pageNum=3');
      expect(result.rssQuery).toContain('customParam=customValue');

      expect(result.historyUrl).toContain('/test-page?');
      expect(result.historyUrl).toContain('cats=technology');
      expect(result.historyUrl).toContain('authors=john,doe');
      expect(result.historyUrl).toContain('locs=US,UK');
      expect(result.historyUrl).toContain('query=test+search');
      expect(result.historyUrl).toContain('page=2');
      expect(result.historyUrl).toContain('size=20');
      expect(result.historyUrl).toContain('features=feature1,feature2');
      expect(result.historyUrl).toContain('sorting=date');
      expect(result.historyUrl).toContain('match=all');
      expect(result.historyUrl).toContain('pageSize=25');
      expect(result.historyUrl).toContain('pageNum=3');
      expect(result.historyUrl).toContain('customParam=customValue');
    });

    it("should handle empty data object", () => {
      const data = {};

      const result = instance.buildListingPageQuery(data);

      expect(result.rssQuery).toBe('/test-page/feed');
      expect(result.historyUrl).toBe('/test-page');
    });

    it("should handle URL with existing search parameters", () => {
      vi.spyOn(window, 'location', 'get').mockReturnValue({
        href: 'http://localhost:29898/test-page?existing=param',
        pathname: '/test-page',
        search: '?existing=param'
      } as Location);

      const data = {
        cats: 'technology',
        page: 1
      };

      const result = instance.buildListingPageQuery(data);

      expect(result.rssQuery).toBe('/test-page/feed?cats=technology&page=1');
      expect(result.historyUrl).toBe('/test-page?cats=technology&page=1');
    });

    it("should handle special characters in parameters", () => {
      const data = {
        query: 'test & search',
        cats: 'tech&science',
        authors: 'john@doe.com'
      };

      const result = instance.buildListingPageQuery(data);

      expect(result.rssQuery).toBe('/test-page/feed?query=test+&+search&cats=tech&science&authors=john@doe.com');
      expect(result.historyUrl).toBe('/test-page?query=test+&+search&cats=tech&science&authors=john@doe.com');
    });
  });

  describe("setAttributeElement", () => {
    beforeEach(() => {
      document.body.innerHTML = `
        <div class="test-element">Element 1</div>
        <div class="test-element">Element 2</div>
        <div class="test-element">Element 3</div>
        <div class="other-element">Other Element</div>
      `;
    });

    it("should set attribute on all matching elements", () => {
      const querySelectorAllSpy = vi.spyOn(document, 'querySelectorAll');
      const setAttributeSpy = vi.spyOn(HTMLElement.prototype, 'setAttribute');

      instance.setAttributeElement('.test-element', 'data-test', 'value');

      expect(querySelectorAllSpy).toHaveBeenCalledWith('.test-element');
      expect(setAttributeSpy).toHaveBeenCalledTimes(3);
      expect(setAttributeSpy).toHaveBeenCalledWith('data-test', 'value');
    });

    it("should not set attribute on non-matching elements", () => {
      const setAttributeSpy = vi.spyOn(HTMLElement.prototype, 'setAttribute');

      instance.setAttributeElement('.other-element', 'data-test', 'value');

      expect(setAttributeSpy).toHaveBeenCalledTimes(1);
    });

    it("should handle empty selector result", () => {
      const setAttributeSpy = vi.spyOn(HTMLElement.prototype, 'setAttribute');

      instance.setAttributeElement('.non-existent', 'data-test', 'value');

      expect(setAttributeSpy).not.toHaveBeenCalled();
    });

    it("should set multiple attributes on same elements", () => {
      const setAttributeSpy = vi.spyOn(HTMLElement.prototype, 'setAttribute');

      instance.setAttributeElement('.test-element', 'data-test1', 'value1');
      instance.setAttributeElement('.test-element', 'data-test2', 'value2');

      expect(setAttributeSpy).toHaveBeenCalledWith('data-test1', 'value1');
      expect(setAttributeSpy).toHaveBeenCalledWith('data-test2', 'value2');
    });
  });

  describe("Integration tests", () => {
    it("should work with real DOM elements", () => {
      document.body.innerHTML = `
        <div class="test-element" id="element1">Element 1</div>
        <div class="test-element" id="element2">Element 2</div>
      `;

      instance.setAttributeElement('.test-element', 'data-processed', 'true');

      const element1 = document.getElementById('element1');
      const element2 = document.getElementById('element2');

      expect(element1?.getAttribute('data-processed')).toBe('true');
      expect(element2?.getAttribute('data-processed')).toBe('true');
    });

    it("should handle complex URL scenarios", () => {
      vi.spyOn(window, 'location', 'get').mockReturnValue({
        href: 'http://localhost:29898/complex/path/with/multiple/segments',
        pathname: '/complex/path/with/multiple/segments',
        search: ''
      } as Location);

      const data = {
        cats: 'technology',
        authors: 'john',
        page: 1
      };

      const result = instance.buildListingPageQuery(data, 'rss-feed');

      expect(result.rssQuery).toBe('/complex/path/with/multiple/segments/rss-feed?cats=technology&authors=john&page=1');
      expect(result.historyUrl).toBe('/complex/path/with/multiple/segments?cats=technology&authors=john&page=1');
    });
  });
});
