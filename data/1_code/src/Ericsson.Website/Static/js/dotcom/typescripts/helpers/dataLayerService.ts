import { checkConsentLoaded } from "./showConsentScreen";

/**
 * Represents the data layer object.
 */
export interface DataLayerObject {
  [key: string]: any;
}

/**
 * Represents the event data layer names.
 */
export const EventDataLayerNames = {
  CAROUSEL_SHOWN: "carouselShown",
  SMALL_CAROUSEL_SHOWN: "smallCarouselShown",
  CAROUSEL_CLICK: "carouselClick",
  SMALL_CAROUSEL_CLICK: "smallCarouselClick",
  CAROUSEL_HERO_SHOWN: "carouselheroShown",
  CAROUSEL_HERO_CLICK: "carouselheroClick",
  BLOCK_TRACKING_EVENT: "BlockClickEvent",
  LINK_LOADED: "linkLoaded",
  CLICKED_RESULT: "clickedResult",
  RELATED_CONTENT_CLICK: "relatedcontentClick",
  INTERNAL_SEARCH: "internalSearch",
  REQUEST_QUOTE: "requestQuote",
  CANCEL_QUOTE: "cancelQuote",
  SUBMIT_QUOTE: "submitQuote",
  PRODUCT_CLICK: "productClick",
  BUY_DIRECT: "buyDirect",
  CHART_INTERACTION: "chartInteraction",
  HOTSPOT_OPEN: "hotspotOpen",
  HOTSPOT_CLICK: "hotspotClick",
  HOTSPOT_VIDEO_PLAY: "hotspotVideoplay",
  MEGA_MENU: "megaMenu",
  FOOTER: "footer",
  MKTO_LEAD: "mktoLead",
  MINI_CONTENT: "miniContent",
  MINI_CONTACT: "miniContact",
  MINI_NEXT: "miniNext",
  LINKEDIN_VISITOR: "set",
  EXPAND_CLICK: "expandClick",
  CALENDAR_ADD: "calendarAdd",
  KALTURA_PLAYER_EVENT: "kaltura_player_event",
  LEFT_MENU: "leftMenu",
  POPUP_LOADED: "popupLoaded",
  POPUP_CLOSE: "popupClose",
  POPUP_CLICK: "popupClick",
  SECTION_MENU: "sectionMenu",
  HERO_NAVIGATION: "heroNavigation",
  BLOCK_EVENT: "BlockEvent",
  RECOMMENDED_CONTENT_CLICK: "recommendedcontentClick",
  RECOMMENDED_CONTENT_SHOWN: "recommendedcontentShown",
  EXPANDING_TEXT_CLICK: "expandingtextClick",
};

/**
 * Represents the data layer service.
 */
class DataLayerService {
  /**
   * Pushes an event to the data layer.
   * @param {string} eventName - The name of the event.
   * @param {DataLayerObject} [data] - The optional data object.
   * @returns {boolean} Returns true if the event was pushed successfully, otherwise false.
   */
  static push(eventName: string, data?: DataLayerObject): boolean {
    if (!window.dataLayer) {
      return false;
    }

    // we need to consent is loaded before move to data layer
    checkConsentLoaded()
      .finally(() => {
        setTimeout(() => {
          window.dataLayer.push({
            event: eventName,
            ...data,
          });
        }, 100);
      })
      .catch(console.log);

    return true;
  }

  static pushByGtag(...args: any[]) {
    if (!window.gtag) {
      window.gtag = function (...args) {
        window.dataLayer.push(arguments);
      };

      return;
    }

    window.gtag(...args);
  }

  static sendSmallCarouselShownEvent(data: DataLayerObject) {
    this.push(EventDataLayerNames.SMALL_CAROUSEL_SHOWN, data);
  }

  static sendSmallCarouselClickEvent(data: DataLayerObject) {
    this.push(EventDataLayerNames.SMALL_CAROUSEL_CLICK, data);
  }

  /**
   * Sends a carousel shown event to the data layer.
   * @param {DataLayerObject} data - The data object.
   */
  static sendCarouselShownEvent(data: DataLayerObject) {
    this.push(EventDataLayerNames.CAROUSEL_SHOWN, data);
  }

  /**
   * Sends a carousel click event to the data layer.
   * @param {DataLayerObject} data - The data object.
   */
  static sendCarouselClickEvent(data: DataLayerObject) {
    this.push(EventDataLayerNames.CAROUSEL_CLICK, data);
  }

  /**
   * Sends a carousel hero shown event to the data layer.
   * @param {DataLayerObject} data - The data object.
   */
  static sendCarouselHeroShownEvent(data: DataLayerObject) {
    this.push(EventDataLayerNames.CAROUSEL_HERO_SHOWN, data);
  }

  /**
   * Sends a carousel hero click event to the data layer.
   * @param {DataLayerObject} data - The data object.
   */
  static sendCarouselHeroClickEvent(data: DataLayerObject) {
    this.push(EventDataLayerNames.CAROUSEL_HERO_CLICK, data);
  }

  /**
   * Sends a block tracking event.
   * @param {DataLayerObject} data - The data to be sent with the event.
   * @returns {void}
   */
  static sendBlockTrackingEvent(data: DataLayerObject): void {
    this.push(EventDataLayerNames.BLOCK_TRACKING_EVENT, data);
  }

  /**
   * Sends a link loaded event to the data layer.
   * @returns {boolean} Returns true if the event was pushed successfully, otherwise false.
   */
  static sendLinkLoaded(): boolean {
    return this.push(EventDataLayerNames.LINK_LOADED);
  }

  /**
   * Sends a clicked result event to the data layer.
   * @param {DataLayerObject} data - The data object.
   * @returns {boolean} Returns true if the event was pushed successfully, otherwise false.
   */
  static sendClickedResult(data: DataLayerObject): boolean {
    return this.push(EventDataLayerNames.CLICKED_RESULT, data);
  }

  /**
   * Sends a related content click event to the data layer.
   * @param {DataLayerObject} data - The data object.
   * @returns {boolean} Returns true if the event was pushed successfully, otherwise false.
   */
  static sendRelatedContentClick(data: DataLayerObject): boolean {
    return this.push(EventDataLayerNames.RELATED_CONTENT_CLICK, data);
  }

  /**
   * Sends an internal search event to the data layer.
   * @param {DataLayerObject} data - The data object.
   * @returns {boolean} Returns true if the event was pushed successfully, otherwise false.
   */
  static sendInternalSearchEvent(data: DataLayerObject): boolean {
    return this.push(EventDataLayerNames.INTERNAL_SEARCH, data);
  }

  /**
   * Sends a request quote event to the data layer.
   * @param {DataLayerObject} data - The data object.
   * @returns {boolean} Returns true if the event was pushed successfully, otherwise false.
   */
  static sendRequestQuoteEvent(data: DataLayerObject): boolean {
    return this.push(EventDataLayerNames.REQUEST_QUOTE, data);
  }

  /**
   * Sends a cancel quote event to the data layer.
   * @param {DataLayerObject} data - The data object.
   * @returns {boolean} Returns true if the event was pushed successfully, otherwise false.
   */
  static sendCancelQuoteEvent(data: DataLayerObject): boolean {
    return this.push(EventDataLayerNames.CANCEL_QUOTE, data);
  }

  /**
   * Sends a submit quote event to the data layer.
   * @param {DataLayerObject} data - The data object.
   * @returns {boolean} Returns true if the event was pushed successfully, otherwise false.
   */
  static sendSubmitQuoteEvent(data: DataLayerObject): boolean {
    return this.push(EventDataLayerNames.SUBMIT_QUOTE, data);
  }

  /**
   * Sends a product click event to the data layer.
   * @param {DataLayerObject} data - The data object.
   * @returns {boolean} Returns true if the event was pushed successfully, otherwise false.
   */
  static sendProductClickEvent(data: DataLayerObject): boolean {
    return this.push(EventDataLayerNames.PRODUCT_CLICK, data);
  }

  /**
   * Sends a buy direct event to the data layer.
   * @param {DataLayerObject} data - The data object.
   * @returns {boolean} Returns true if the event was pushed successfully, otherwise false.
   */
  static sendBuyDirectEvent(data: DataLayerObject): boolean {
    return this.push(EventDataLayerNames.BUY_DIRECT, data);
  }

  /**
   * Sends a chart interaction event to the data layer.
   * @param {DataLayerObject} data - The data object.
   * @returns {boolean} Returns true if the event was pushed successfully, otherwise false.
   */
  static sendChartInteraction(data: DataLayerObject): boolean {
    return this.push(EventDataLayerNames.CHART_INTERACTION, data);
  }

  /**
   * Sends a hotspot open event to the data layer.
   */
  static sendHotspotOpenEvent(data: DataLayerObject) {
    this.push(EventDataLayerNames.HOTSPOT_OPEN, data);
  }

  /**
   * Sends a hotspot click event to the data layer.
   */
  static sendHotspotClickEvent(data: DataLayerObject) {
    this.push(EventDataLayerNames.HOTSPOT_CLICK, data);
  }

  /**
   * Sends a hotspot video play event to the data layer.
   */
  static sendHotspotVideoPlayEvent(data: DataLayerObject) {
    this.push(EventDataLayerNames.HOTSPOT_VIDEO_PLAY, data);
  }

  /**
   * Sends a mega menu event to the data layer.
   */
  static sendMegaMenuEvent(data: DataLayerObject) {
    this.push(EventDataLayerNames.MEGA_MENU, data);
  }

  /**
   * Sends a footer event to the data layer.
   */
  static sendFooterEvent(data: DataLayerObject) {
    this.push(EventDataLayerNames.FOOTER, data);
  }

  /**
   * sends a mkto lead event to the data layer
   * @param data
   */
  static sendMktoLeadEvent(data: DataLayerObject) {
    this.push(EventDataLayerNames.MKTO_LEAD, data);
  }

  /**
   * sends a mini content event to the data layer
   * @param data
   */
  static sendMiniContentEvent(data: DataLayerObject) {
    this.push(EventDataLayerNames.MINI_CONTENT, data);
  }

  /**
   * sends a mini contact event to the data layer
   * @param data
   */
  static sendMiniContactEvent(data: DataLayerObject) {
    this.push(EventDataLayerNames.MINI_CONTACT, data);
  }

  /**
   * sends a mini next event to the data layer
   * @param data
   */
  static sendMiniNextEvent(data: DataLayerObject) {
    this.push(EventDataLayerNames.MINI_NEXT, data);
  }

  /**
   * sends a mini next event to the data layer
   * @param data
   */
  static sendLinkedinVisitor(...args: any[]) {
    this.pushByGtag(...args);
  }

  /**
   * sends a mini previous event to the data layer
   */
  static sendExpandClick(data: DataLayerObject) {
    this.push(EventDataLayerNames.EXPAND_CLICK, data);
  }

  /**
   * sends a calendar add event to the data layer
   */
  static sendCalendarAdd(data: DataLayerObject) {
    this.push(EventDataLayerNames.CALENDAR_ADD, data);
  }

  /**
   * sends a kaltura player event to the data layer
   */
  static sendKalturaPlayerEvent(data: DataLayerObject) {
    this.push(EventDataLayerNames.KALTURA_PLAYER_EVENT, data);
  }

  /**
   * send a left menu event to the data layer
   */
  static sendLeftMenuEvent(data: DataLayerObject) {
    this.push(EventDataLayerNames.LEFT_MENU, data);
  }

  /**
   * send a popup loaded event to the data layer
   */
  static sendPopupLoadedEvent(data: DataLayerObject) {
    this.push(EventDataLayerNames.POPUP_LOADED, data);
  }

  /**
   * send a popup close event to the data layer
   */
  static sendPopupCloseEvent(data: DataLayerObject) {
    this.push(EventDataLayerNames.POPUP_CLOSE, data);
  }

  /**
   * send a popup click event to the data layer
   */
  static sendPopupClickEvent(data: DataLayerObject) {
    this.push(EventDataLayerNames.POPUP_CLICK, data);
  }

  /**
   * send a section Menu event to the data layer
   */
  static sendSectionMenuEvent(data: DataLayerObject) {
    this.push(EventDataLayerNames.SECTION_MENU, data);
  }

  /**
   * send a hero Navigation event to the data layer
   */
  static sendHeroNavigationEvent(data: DataLayerObject) {
    this.push(EventDataLayerNames.HERO_NAVIGATION, data);
  }

  /**
   * send a BlockEvent event to the data layer
   */
  static sendBlockEvent(data: DataLayerObject) {
    this.push(EventDataLayerNames.BLOCK_EVENT, data);
  }

  /**
   * Sends a recommend content click event to the data layer.
   * @param {DataLayerObject} data - The data object.
   * @returns {boolean} Returns true if the event was pushed successfully, otherwise false.
   */
  static sendRecommendedContentClick(data: DataLayerObject): boolean {
    return this.push(EventDataLayerNames.RECOMMENDED_CONTENT_CLICK, data);
  }

  /**
   * Sends a recommend content shown event to the data layer.
   * @returns {boolean} Returns true if the event was pushed successfully, otherwise false.
   */

  static sendRecommendedContentShown(data: DataLayerObject): boolean {
    return this.push(EventDataLayerNames.RECOMMENDED_CONTENT_SHOWN, data);
  }

  /**
   * Sends a expanding text click event to the data layer.
   * @param {DataLayerObject} data - The data object.
   * @returns {boolean} Returns true if the event was pushed successfully, otherwise false.
   */
  static sendExpandingTextClick(data: DataLayerObject): boolean {
    return this.push(EventDataLayerNames.EXPANDING_TEXT_CLICK, data);
  }
}

export default DataLayerService;
