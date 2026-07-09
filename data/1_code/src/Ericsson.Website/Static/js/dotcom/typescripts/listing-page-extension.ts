export interface StateModel {
  cats?: string;
  authors?: string;
  locs?: string;
  query?: string;
  page?: number;
  disableLocationDetect?: boolean;
  id?: number;
  ypetagid?: string;
  lang?: string;
  size?: number;
  features?: string;
  sorting?: string;
  match?: string;
  pageSize?: string | number;
  pageNum?: string | number;
  [key: string]: any;
}

class ListingPageExtension {
  /**
   * Checks if location detection is disabled.
   *
   * This method retrieves the 'disableLocationDetect' parameter from the current URL and checks if its value is 'true'.
   * If the parameter is not present or its value is not 'true', location detection is not disabled.
   *
   * @returns {boolean} True if location detection is disabled, false otherwise.
   */
  isDisableLocationDetect() {
    return (new URL(window.location.href).searchParams.get('disableLocationDetect') || 'false').toLocaleLowerCase() === 'true';
  }

  /**
   * Builds a listing page query from a state model and a base RSS URL.
   *
   * This method constructs a query string from the attributes of the state model and appends it to the base RSS URL.
   * If the 'disableLocationDetect' attribute of the state model is not true, it is removed from the state model.
   * The resulting query string is URL-encoded and appended to the base RSS URL to form the dynamic RSS URL.
   * The method returns an object with the dynamic RSS URL and an empty history URL.
   *
   * @param {StateModel} data - The state model to build the query from.
   * @param {string} [baseRSSUrl='feed'] - The base RSS URL to append the query to.
   * @returns {{ rssQuery: string, historyUrl: string }} An object with the dynamic RSS URL and an empty history URL.
   */
  buildListingPageQuery(data: StateModel, baseRSSUrl: string = 'feed') {
    let result = { rssQuery: '', historyUrl: '' };

    if (!data) {
      return result;
    }

    if (!data.disableLocationDetect) {
      delete data['disableLocationDetect'];
    }

    // build query from the valued filters
    let paramData = new URLSearchParams(Object.entries(data));
    let filterQuery = decodeURIComponent(paramData.toString());

    const url = new URL(window.location.href);
    url.search = filterQuery;

    const dynamicRssUrl = `${url.pathname}/${baseRSSUrl}${url.search}`;
    result.rssQuery = dynamicRssUrl;

    delete data['disableLocationDetect'];
    paramData = new URLSearchParams(Object.entries(data));
    filterQuery = decodeURIComponent(paramData.toString());
    url.search = filterQuery;

    const query = `${url.pathname}${url.search}`;
    console.log('query: ' + query);
    result.historyUrl = query;

    return result;
  }

  /**
   * Sets an attribute for all elements matching the given selector.
   * @param {string} selector - The selector of the element.
   * @param {string} key - The key of the attribute.
   * @param {string} value - The value of the attribute.
   */
  setAttributeElement(selector: string, key: string, value: string) {
    document.querySelectorAll<HTMLElement>(selector).forEach(function (el: HTMLElement) {
      el.setAttribute(key, value);
    });
  }
}

const listingPageExtension = new ListingPageExtension();

export default ListingPageExtension;
export { listingPageExtension };
