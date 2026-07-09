import handlebarsTemplate from "@handlebars/channelpartner-inlist.hbs";
import Select from "@eds-modules/select";
import { CHANNEL_PARTNER_LIST_API, PRODUCT_AREA_API } from "./helpers/apiEndpoints";

interface ChannelPartnerListManagerConfigModel {
  channelPartnerFeedUrl: string;
  productAreaFeedUrl: string;
  containerSelector: string;
  preLoaderDivSelector: string;
  locationSelector: string;
  productAreaSelector: string;
  uiPath: string;
  channelPartnerTableBodySelector: string;
  filterBtnSelector: string;
  clearFilterBtnSelector: string;
  areaDropdownSelector: string;
  locationDropdownSelector: string;
}

interface ProductAreaDataResponseItemModel {
  Text?: string;
  Value?: string;
}

interface ChannelPartnerDataResponseModel {
  LocationList?: {
    Text?: string;
    Value?: string;
  }[];
  ChannelPartnerList?: {
    Text?: string;
    Value?: string;
  }[];
  NoResultMessage?: string;
}

/**
 * `ChannelPartnerListManager` is a class responsible for managing the list of channel partners.
 * It provides methods to fetch, render and handle errors related to product area and channel partner data.
 * It also manages the UI interactions for the product area and location dropdowns.
 */
class ChannelPartnerListManager {
   /**
   * @property {string} channelPartnerFeedUrl - Feed URL for channel partners.
   * @property {string} productAreaFeedUrl - Feed URL for product area.
   * @property {?HTMLElement} divContainer - Container for the division.
   * @property {string} preLoaderDivSelector - Selector for pre-loader.
   * @property {?HTMLElement} locationNode - Node for division location.
   * @property {string} uiPath - Path for user interface.
   * @property {?HTMLElement} channelPartnerTableBodyNode - Node for channel partner table body.
   * @property {?HTMLElement} filterBtn - Filter button for nodes.
   * @property {?HTMLElement} clearFilterBtn - Button for clearing filters.
   * @property {Select} AreaDropdown - Dropdown for areas.
   * @property {Select} LocationDropdown - Dropdown for locations.
   * @property {KeyboardNavType} keyNavSelectArea - Key navigation for selected area.
   * @property {KeyboardNavType} keyNavSelectLocation - Key navigation for selected location.
   * @property {?HTMLElement} productAreaNode - Node for product area.
   */

  channelPartnerFeedUrl: string;
  productAreaFeedUrl: string;
  divContainer?: HTMLElement | null;
  preLoaderDivSelector: string;
  locationNode?: HTMLElement | null;
  uiPath: string;
  channelPartnerTableBodyNode?: HTMLElement | null;
  filterBtn?: HTMLElement | null;
  clearFilterBtn?: HTMLElement | null;
  AreaDropdown?: Select | null;
  LocationDropdown?: Select | null;
  areaDropdownSelector: string;
  locationDropdownSelector: string;
  productAreaNode?: HTMLElement | null;

  /**
   * @constructor
   * @param {ChannelPartnerListManagerConfigModel} config - Configuration for the Channel Partner List Manager.
   */
  constructor({
    channelPartnerFeedUrl,
    productAreaFeedUrl,
    containerSelector,
    preLoaderDivSelector,
    locationSelector,
    productAreaSelector,
    uiPath,
    channelPartnerTableBodySelector,
    filterBtnSelector,
    clearFilterBtnSelector,
    areaDropdownSelector,
    locationDropdownSelector,
  }: ChannelPartnerListManagerConfigModel) {
    this.channelPartnerFeedUrl = channelPartnerFeedUrl;
    this.productAreaFeedUrl = productAreaFeedUrl;
    this.divContainer = document.querySelector(containerSelector);
    this.preLoaderDivSelector = preLoaderDivSelector;
    this.locationNode = document.querySelector(locationSelector)?.querySelector(".options-list");
    this.productAreaNode = document.querySelector(productAreaSelector)?.querySelector(".options-list");
    this.uiPath = uiPath;
    this.channelPartnerTableBodyNode = document.querySelector(channelPartnerTableBodySelector);
    this.filterBtn = document.querySelector(filterBtnSelector);
    this.clearFilterBtn = document.querySelector(clearFilterBtnSelector);
    this.areaDropdownSelector = areaDropdownSelector;
    this.locationDropdownSelector = locationDropdownSelector;

    this.init();
  }

  /**
   * Initializes the application.
   * - Registers event listeners.
   * - Fetches and renders product area data.
   * - Fetches and renders channel partner data.
   */
  init() {
    this.registerListeners();
    this.fetchAndRenderProductAreaData();
    this.fetchAndRenderChannelPartner(this.renderLocationData.bind(this), this.handleLocationError.bind(this));
  }

  /**
   * Registers event listeners for the filter button and clear filter button.
   * - The filter button triggers the fetchAndRenderChannelPartner method to update the channel partner data.
   * - The clear filter button resets the area and location dropdowns and triggers the fetchAndRenderChannelPartner method to update the channel partner data.
   */
  registerListeners() {
    this.filterBtn?.addEventListener("click", (event: Event) => {
      event.preventDefault();
      this.fetchAndRenderChannelPartner(this.renderChannelPartnerData.bind(this), this.handleCommonError.bind(this));
    });

    this.clearFilterBtn?.addEventListener("click", (event: Event) => {
      event.preventDefault();
      
      this.AreaDropdown?.onResetForm();
      this.LocationDropdown?.onResetForm();
      this.fetchAndRenderChannelPartner(this.renderChannelPartnerData.bind(this), this.handleCommonError.bind(this));
    });
  }

  /**
   * Fetches and renders product area data.
   * @returns {Promise<void>} - A promise that resolves when the data is fetched and rendered.
   */
  async fetchAndRenderProductAreaData(): Promise<void> {
    try {
      const data = await this.fetchProductAreaData();
      this.renderProductAreaData(data);
    } catch (error) {
      this.handleProductAreaError();
    }
  }

  /**
   * Fetches and renders channel partner data.
   * @param {Function} callbackSuccess - The callback function to be called on successful data retrieval.
   * @param {Function} callbackError - The callback function to be called in case of an error.
   * @returns {Promise<void>} - A promise that resolves when the data is fetched and rendered.
   */  
  async fetchAndRenderChannelPartner(callbackSuccess: Function, callbackError: Function): Promise<void> {
    this.showPreloader();

    try {
      const data = await this.fetchChannelPartnerData();
      callbackSuccess(data);
      this.hidePreloader();
    } catch (error) {
      callbackError(error);
      this.hidePreloader();
    }
  }

  /**
   * Fetches product area data from the specified URL.
   * @returns {Promise<Object>} - A promise that resolves with the fetched product area data.
   * @throws {Error} - If an error occurs during the fetch operation.
   */
  async fetchProductAreaData(): Promise<ProductAreaDataResponseItemModel[]> {
    try {
      const response = await fetch(this.productAreaFeedUrl);

      return await response.json();
    } catch (error) {
      console.log("Error" + error);

      throw error;
    }
  }

  /**
   * Fetches channel partner data from the specified URL based on the selected dropdown values.
   * @returns {Promise<Object>} - A promise that resolves with the fetched channel partner data.
   * @throws {Error} - If an error occurs during the fetch operation.
   */  
  async fetchChannelPartnerData(): Promise<object> {
    const dropdownSelectedValues = this.getDropDownSelectedValue();
    const searchParams = new URLSearchParams(dropdownSelectedValues);

    try {
      const response = await fetch(`${this.channelPartnerFeedUrl}?${searchParams.toString()}`);

      return await response.json();
    } catch (error) {
      console.log("Error" + error);

      throw error;
    }
  }

  /**
   * Renders the channel partner data on the page.
   * @param {ChannelPartnerDataResponseModel} data - The channel partner data to be rendered.
   * @returns {void}
   */
  renderChannelPartnerData(data: ChannelPartnerDataResponseModel): void {
    const channelPartnerList = data.LocationList || [];

    if(channelPartnerList && channelPartnerList.length > 0) {
      this.channelPartnerTableBodyNode && (this.channelPartnerTableBodyNode.innerHTML = handlebarsTemplate(data));
    } else {
      this.channelPartnerTableBodyNode && (this.channelPartnerTableBodyNode.innerHTML = handlebarsTemplate({
        ...data,
        NoResultMessage: this.channelPartnerTableBodyNode.getAttribute("data-no-result-text")
      }))
    }

    this.renderLocationData(data);

    this.setClearFilterButtonVisibility();
  }

  /**
   * Renders the product area data on the page.
   * @param {ProductAreaDataResponseItemModel[]} data - The product area data to be rendered.
   * @returns {void}
   */
  renderProductAreaData(data: ProductAreaDataResponseItemModel[]): void {
    this.appendPlaceholderForProductAreaDropdown();

    if(data.length > 0) {
      data.forEach((item, index) => {
        const option = document.createElement('div');

        option.classList.add("item");
        option.id = 'productAreaDropDown-' + index;
        option.role = 'option';
        option.setAttribute('data-value', item.Value || "");
        option.innerHTML = item.Text || "";

        this.productAreaNode?.appendChild(option);
      });
    }

    this.initAreaDropdown();
  }

  /**
   * Renders the location data on the page.
   * @param {ChannelPartnerDataResponseModel} data - The channel partner data containing the location list.
   * @returns {void}
   */
  renderLocationData(data: ChannelPartnerDataResponseModel): void {
    const locationList = data.LocationList || [];

    if(locationList && locationList.length > 0 && this.locationNode?.querySelectorAll(".item").length === 0) {
      locationList.forEach((item, index) => {
        const option = document.createElement('div');

        option.classList.add("item");
        option.id = 'locationDropDown-' + index;
        option.role = 'option';
        option.setAttribute('data-value', item.Value || "");
        option.innerHTML = item.Text || "";

        this.locationNode?.appendChild(option);
      });

      this.initLocationDropdown();
    }
  }

  /**
   * Handles common errors and updates the UI accordingly.
   * @param {ChannelPartnerDataResponseModel} data - The channel partner data containing the error information.
   * @returns {void}
   */
  handleCommonError(data: ChannelPartnerDataResponseModel): void {
    if(this.channelPartnerTableBodyNode) {
      this.channelPartnerTableBodyNode.innerHTML = handlebarsTemplate({
        ...data,
        NoResultMessage: this.channelPartnerTableBodyNode.getAttribute("data-no-result-text")
      })
    }

    this.initLocationDropdown();
  }

  initLocationDropdown() {
    const locationDropDown = document.querySelector<HTMLElement>(this.locationDropdownSelector);

    this.LocationDropdown = locationDropDown && new Select(locationDropDown);

    this.LocationDropdown?.init();
  }

  initAreaDropdown() {
    const areaDropDown = document.querySelector<HTMLElement>(this.areaDropdownSelector);

    this.AreaDropdown = areaDropDown && new Select(areaDropDown);

    this.AreaDropdown?.init();
  }

  /**
   * Handles errors related to the product area and updates the UI accordingly.
   * @returns {void}
   */
  handleProductAreaError(): void {
    this.appendPlaceholderForProductAreaDropdown();
    this.initAreaDropdown();
  }

  /**
   * Handles errors related to the location and updates the UI accordingly.
   * @returns {void}
   */
  handleLocationError(): void {
    this.initLocationDropdown();
  }

  /**
   * Shows the preloader by removing the "hidden" class from the preloader element.
   * @returns {void}
   */
  showPreloader(): void {
    this.divContainer?.querySelector(this.preLoaderDivSelector)?.classList.remove("hidden");
  }

  /**
   * Retrieves the selected values from the dropdowns.
   * @returns {{ productArea: string, location: string }} The selected product area and location.
   */
  getDropDownSelectedValue(): { productArea: string; location: string; } {
    const selectedProductArea = this.AreaDropdown?.selectedOptions;
    const selectedLocation = this.LocationDropdown?.selectedOptions;

    return {
      productArea: selectedProductArea?.length ? selectedProductArea[0] : "",
      location: selectedLocation?.length ? selectedLocation[0] : "",
    }
  }

  /**
   * Hides the preloader by adding the "hidden" class to the preloader element.
   * @returns {void}
   */
  hidePreloader(): void {
    this.divContainer?.querySelector(this.preLoaderDivSelector)?.classList.add("hidden");
  }

  /**
   * Appends a placeholder option to the product area dropdown.
   * @returns {void}
   */
  appendPlaceholderForProductAreaDropdown(): void {
    const placeholderText = this.productAreaNode?.getAttribute("data-placeholder");
    const placeholderOpt = new Option(placeholderText || '', "");

    placeholderOpt.disabled = true;
    placeholderOpt.selected = true;
    placeholderOpt.hidden = true;

    this.productAreaNode?.prepend(placeholderOpt);
  }

  /**
   * Sets the visibility of the clear filter button based on the selected options in the area and location dropdowns.
   * @returns {void}
   */
  setClearFilterButtonVisibility(): void {
    if(this.AreaDropdown?.selectedOptions?.length || this.LocationDropdown?.selectedOptions?.length) {
      this.clearFilterBtn?.classList.remove("hidden");
    } else {
      this.clearFilterBtn?.classList.add("hidden");
    }
  }
}

const channelPartnerListManager = new ChannelPartnerListManager({
  channelPartnerFeedUrl: CHANNEL_PARTNER_LIST_API,
  productAreaFeedUrl: PRODUCT_AREA_API,
  containerSelector: ".channel-partner-list-container",
  preLoaderDivSelector: ".preloader",
  locationSelector: "#locationDropDown",
  productAreaSelector: "#productAreaDropDown",
  uiPath: window['uibasepath'] || "",
  channelPartnerTableBodySelector: "#channel-partner-body",
  filterBtnSelector: "#filterBtn",
  clearFilterBtnSelector: "#clearFilterBtn",
  areaDropdownSelector: '#productAreaDropDown',
  locationDropdownSelector: '#locationDropDown',
});

export default channelPartnerListManager;
export { ChannelPartnerListManager };