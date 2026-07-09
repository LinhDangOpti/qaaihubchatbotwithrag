import { describe, it, expect, vi, beforeEach, afterEach } from 'vitest';
import DataLayerService, { EventDataLayerNames, DataLayerObject } from '../dotcom/typescripts/helpers/dataLayerService';
import { checkConsentLoaded } from '../dotcom/typescripts/helpers/showConsentScreen';

// Mock the checkConsentLoaded function
vi.mock('../dotcom/typescripts/helpers/showConsentScreen', () => ({
  checkConsentLoaded: vi.fn()
}));

// Mock window.dataLayer and window.gtag
const mockDataLayer: any[] = [];
const mockGtag = vi.fn();

describe('DataLayerService', () => {
  beforeEach(() => {
    // Setup window mocks
    global.window.dataLayer = mockDataLayer;
    global.window.gtag = mockGtag;
    
    // Clear dataLayer
    mockDataLayer.length = 0;
    
    // Mock checkConsentLoaded to resolve immediately
    (checkConsentLoaded as any).mockResolvedValue(true);
  });

  afterEach(() => {
    vi.clearAllMocks();
  });

  describe('EventDataLayerNames', () => {
    it('should have all required event names', () => {
      expect(EventDataLayerNames.CAROUSEL_SHOWN).toBe('carouselShown');
      expect(EventDataLayerNames.CAROUSEL_CLICK).toBe('carouselClick');
      expect(EventDataLayerNames.BLOCK_TRACKING_EVENT).toBe('BlockClickEvent');
      expect(EventDataLayerNames.LINK_LOADED).toBe('linkLoaded');
      expect(EventDataLayerNames.CLICKED_RESULT).toBe('clickedResult');
      expect(EventDataLayerNames.INTERNAL_SEARCH).toBe('internalSearch');
      expect(EventDataLayerNames.REQUEST_QUOTE).toBe('requestQuote');
      expect(EventDataLayerNames.PRODUCT_CLICK).toBe('productClick');
      expect(EventDataLayerNames.BUY_DIRECT).toBe('buyDirect');
      expect(EventDataLayerNames.CHART_INTERACTION).toBe('chartInteraction');
      expect(EventDataLayerNames.MEGA_MENU).toBe('megaMenu');
      expect(EventDataLayerNames.FOOTER).toBe('footer');
      expect(EventDataLayerNames.MKTO_LEAD).toBe('mktoLead');
      expect(EventDataLayerNames.MINI_CONTENT).toBe('miniContent');
      expect(EventDataLayerNames.MINI_CONTACT).toBe('miniContact');
      expect(EventDataLayerNames.MINI_NEXT).toBe('miniNext');
      expect(EventDataLayerNames.EXPAND_CLICK).toBe('expandClick');
      expect(EventDataLayerNames.CALENDAR_ADD).toBe('calendarAdd');
      expect(EventDataLayerNames.KALTURA_PLAYER_EVENT).toBe('kaltura_player_event');
      expect(EventDataLayerNames.LEFT_MENU).toBe('leftMenu');
      expect(EventDataLayerNames.POPUP_LOADED).toBe('popupLoaded');
      expect(EventDataLayerNames.POPUP_CLOSE).toBe('popupClose');
      expect(EventDataLayerNames.POPUP_CLICK).toBe('popupClick');
      expect(EventDataLayerNames.SECTION_MENU).toBe('sectionMenu');
      expect(EventDataLayerNames.HERO_NAVIGATION).toBe('heroNavigation');
      expect(EventDataLayerNames.BLOCK_EVENT).toBe('BlockEvent');
    });
  });

  describe('push()', () => {
    it('should push event to dataLayer when dataLayer exists', async () => {
      const eventName = 'testEvent';
      const data = { key: 'value' };
      
      const result = DataLayerService.push(eventName, data);
      
      expect(result).toBe(true);
      
      // Wait for the async operation to complete
      await new Promise(resolve => setTimeout(resolve, 150));
      
      expect(mockDataLayer).toHaveLength(1);
      expect(mockDataLayer[0]).toEqual({
        event: eventName,
        key: 'value'
      });
    });

    it('should push event without data when no data provided', async () => {
      const eventName = 'testEvent';
      
      const result = DataLayerService.push(eventName);
      
      expect(result).toBe(true);
      
      // Wait for the async operation to complete
      await new Promise(resolve => setTimeout(resolve, 150));
      
      expect(mockDataLayer).toHaveLength(1);
      expect(mockDataLayer[0]).toEqual({
        event: eventName
      });
    });

    it('should return false when dataLayer does not exist', () => {
      global.window.dataLayer = undefined as any;
      
      const result = DataLayerService.push('testEvent');
      
      expect(result).toBe(false);
    });

    it('should handle consent check failure gracefully', async () => {
      (checkConsentLoaded as any).mockRejectedValue(new Error('Consent not loaded'));
      
      const consoleSpy = vi.spyOn(console, 'log').mockImplementation(() => {});
      
      const result = DataLayerService.push('testEvent');
      
      expect(result).toBe(true);
      
      // Wait for the async operation to complete
      await new Promise(resolve => setTimeout(resolve, 150));
      
      expect(consoleSpy).toHaveBeenCalled();
      consoleSpy.mockRestore();
    });

    it('should wait for consent to be loaded before pushing to dataLayer', async () => {
      let resolveConsent: (value: any) => void;
      const consentPromise = new Promise(resolve => {
        resolveConsent = resolve;
      });
      
      (checkConsentLoaded as any).mockReturnValue(consentPromise);
      
      const eventName = 'testEvent';
      const data = { key: 'value' };
      
      DataLayerService.push(eventName, data);
      
      // DataLayer should be empty before consent is resolved
      expect(mockDataLayer).toHaveLength(0);
      
      // Resolve consent
      resolveConsent!(true);
      
      // Wait for the async operation to complete
      await new Promise(resolve => setTimeout(resolve, 150));
      
      expect(mockDataLayer).toHaveLength(1);
      expect(mockDataLayer[0]).toEqual({
        event: eventName,
        key: 'value'
      });
    });
  });

  describe('pushByGtag()', () => {
    it('should call gtag when gtag exists', () => {
      const args = ['event', 'test_event', { key: 'value' }];
      
      DataLayerService.pushByGtag(...args);
      
      expect(mockGtag).toHaveBeenCalledWith(...args);
    });

    it('should create gtag function when it does not exist', () => {
      global.window.gtag = undefined as any;
      
      const args = ['event', 'test_event', { key: 'value' }];
      
      DataLayerService.pushByGtag(...args);
      
      expect(global.window.gtag).toBeDefined();
      expect(typeof global.window.gtag).toBe('function');
    });
  });

  describe('Carousel Events', () => {
    it('should send carousel shown event', async () => {
      const data = { carouselId: 'test-carousel' };
      
      DataLayerService.sendCarouselShownEvent(data);
      
      await new Promise(resolve => setTimeout(resolve, 150));
      
      expect(mockDataLayer).toHaveLength(1);
      expect(mockDataLayer[0]).toEqual({
        event: EventDataLayerNames.CAROUSEL_SHOWN,
        carouselId: 'test-carousel'
      });
    });

    it('should send carousel click event', async () => {
      const data = { carouselId: 'test-carousel', itemId: 'item-1' };
      
      DataLayerService.sendCarouselClickEvent(data);
      
      await new Promise(resolve => setTimeout(resolve, 150));
      
      expect(mockDataLayer).toHaveLength(1);
      expect(mockDataLayer[0]).toEqual({
        event: EventDataLayerNames.CAROUSEL_CLICK,
        carouselId: 'test-carousel',
        itemId: 'item-1'
      });
    });

    it('should send carousel hero shown event', async () => {
      const data = { heroId: 'test-hero' };
      
      DataLayerService.sendCarouselHeroShownEvent(data);
      
      await new Promise(resolve => setTimeout(resolve, 150));
      
      expect(mockDataLayer).toHaveLength(1);
      expect(mockDataLayer[0]).toEqual({
        event: EventDataLayerNames.CAROUSEL_HERO_SHOWN,
        heroId: 'test-hero'
      });
    });

    it('should send carousel hero click event', async () => {
      const data = { heroId: 'test-hero', itemId: 'hero-item-1' };
      
      DataLayerService.sendCarouselHeroClickEvent(data);
      
      await new Promise(resolve => setTimeout(resolve, 150));
      
      expect(mockDataLayer).toHaveLength(1);
      expect(mockDataLayer[0]).toEqual({
        event: EventDataLayerNames.CAROUSEL_HERO_CLICK,
        heroId: 'test-hero',
        itemId: 'hero-item-1'
      });
    });
  });

  describe('Block Events', () => {
    it('should send block tracking event', async () => {
      const data = { blockId: 'test-block', action: 'click' };
      
      DataLayerService.sendBlockTrackingEvent(data);
      
      await new Promise(resolve => setTimeout(resolve, 150));
      
      expect(mockDataLayer).toHaveLength(1);
      expect(mockDataLayer[0]).toEqual({
        event: EventDataLayerNames.BLOCK_TRACKING_EVENT,
        blockId: 'test-block',
        action: 'click'
      });
    });

    it('should send block event', async () => {
      const data = { blockId: 'test-block', eventType: 'view' };
      
      DataLayerService.sendBlockEvent(data);
      
      await new Promise(resolve => setTimeout(resolve, 150));
      
      expect(mockDataLayer).toHaveLength(1);
      expect(mockDataLayer[0]).toEqual({
        event: EventDataLayerNames.BLOCK_EVENT,
        blockId: 'test-block',
        eventType: 'view'
      });
    });
  });

  describe('Link and Content Events', () => {
    it('should send link loaded event', async () => {
      const result = DataLayerService.sendLinkLoaded();
      
      expect(result).toBe(true);
      
      await new Promise(resolve => setTimeout(resolve, 150));
      
      expect(mockDataLayer).toHaveLength(1);
      expect(mockDataLayer[0]).toEqual({
        event: EventDataLayerNames.LINK_LOADED
      });
    });

    it('should send clicked result event', async () => {
      const data = { resultId: 'result-1', query: 'test query' };
      
      const result = DataLayerService.sendClickedResult(data);
      
      expect(result).toBe(true);
      
      await new Promise(resolve => setTimeout(resolve, 150));
      
      expect(mockDataLayer).toHaveLength(1);
      expect(mockDataLayer[0]).toEqual({
        event: EventDataLayerNames.CLICKED_RESULT,
        resultId: 'result-1',
        query: 'test query'
      });
    });

    it('should send related content click event', async () => {
      const data = { contentId: 'content-1', contentType: 'blog' };
      
      const result = DataLayerService.sendRelatedContentClick(data);
      
      expect(result).toBe(true);
      
      await new Promise(resolve => setTimeout(resolve, 150));
      
      expect(mockDataLayer).toHaveLength(1);
      expect(mockDataLayer[0]).toEqual({
        event: EventDataLayerNames.RELATED_CONTENT_CLICK,
        contentId: 'content-1',
        contentType: 'blog'
      });
    });
  });

  describe('Search Events', () => {
    it('should send internal search event', async () => {
      const data = { query: 'test search', results: 10 };
      
      const result = DataLayerService.sendInternalSearchEvent(data);
      
      expect(result).toBe(true);
      
      await new Promise(resolve => setTimeout(resolve, 150));
      
      expect(mockDataLayer).toHaveLength(1);
      expect(mockDataLayer[0]).toEqual({
        event: EventDataLayerNames.INTERNAL_SEARCH,
        query: 'test search',
        results: 10
      });
    });
  });

  describe('Quote Events', () => {
    it('should send request quote event', async () => {
      const data = { productId: 'product-1', quantity: 5 };
      
      const result = DataLayerService.sendRequestQuoteEvent(data);
      
      expect(result).toBe(true);
      
      await new Promise(resolve => setTimeout(resolve, 150));
      
      expect(mockDataLayer).toHaveLength(1);
      expect(mockDataLayer[0]).toEqual({
        event: EventDataLayerNames.REQUEST_QUOTE,
        productId: 'product-1',
        quantity: 5
      });
    });

    it('should send cancel quote event', async () => {
      const data = { quoteId: 'quote-1' };
      
      const result = DataLayerService.sendCancelQuoteEvent(data);
      
      expect(result).toBe(true);
      
      await new Promise(resolve => setTimeout(resolve, 150));
      
      expect(mockDataLayer).toHaveLength(1);
      expect(mockDataLayer[0]).toEqual({
        event: EventDataLayerNames.CANCEL_QUOTE,
        quoteId: 'quote-1'
      });
    });

    it('should send submit quote event', async () => {
      const data = { quoteId: 'quote-1', total: 1000 };
      
      const result = DataLayerService.sendSubmitQuoteEvent(data);
      
      expect(result).toBe(true);
      
      await new Promise(resolve => setTimeout(resolve, 150));
      
      expect(mockDataLayer).toHaveLength(1);
      expect(mockDataLayer[0]).toEqual({
        event: EventDataLayerNames.SUBMIT_QUOTE,
        quoteId: 'quote-1',
        total: 1000
      });
    });
  });

  describe('Product Events', () => {
    it('should send product click event', async () => {
      const data = { productId: 'product-1', category: 'electronics' };
      
      const result = DataLayerService.sendProductClickEvent(data);
      
      expect(result).toBe(true);
      
      await new Promise(resolve => setTimeout(resolve, 150));
      
      expect(mockDataLayer).toHaveLength(1);
      expect(mockDataLayer[0]).toEqual({
        event: EventDataLayerNames.PRODUCT_CLICK,
        productId: 'product-1',
        category: 'electronics'
      });
    });

    it('should send buy direct event', async () => {
      const data = { productId: 'product-1', price: 500 };
      
      const result = DataLayerService.sendBuyDirectEvent(data);
      
      expect(result).toBe(true);
      
      await new Promise(resolve => setTimeout(resolve, 150));
      
      expect(mockDataLayer).toHaveLength(1);
      expect(mockDataLayer[0]).toEqual({
        event: EventDataLayerNames.BUY_DIRECT,
        productId: 'product-1',
        price: 500
      });
    });
  });

  describe('Chart and Hotspot Events', () => {
    it('should send chart interaction event', async () => {
      const data = { chartId: 'chart-1', interaction: 'hover' };
      
      const result = DataLayerService.sendChartInteraction(data);
      
      expect(result).toBe(true);
      
      await new Promise(resolve => setTimeout(resolve, 150));
      
      expect(mockDataLayer).toHaveLength(1);
      expect(mockDataLayer[0]).toEqual({
        event: EventDataLayerNames.CHART_INTERACTION,
        chartId: 'chart-1',
        interaction: 'hover'
      });
    });

    it('should send hotspot open event', async () => {
      const data = { hotspotId: 'hotspot-1', position: { x: 100, y: 200 } };
      
      DataLayerService.sendHotspotOpenEvent(data);
      
      await new Promise(resolve => setTimeout(resolve, 150));
      
      expect(mockDataLayer).toHaveLength(1);
      expect(mockDataLayer[0]).toEqual({
        event: EventDataLayerNames.HOTSPOT_OPEN,
        hotspotId: 'hotspot-1',
        position: { x: 100, y: 200 }
      });
    });

    it('should send hotspot click event', async () => {
      const data = { hotspotId: 'hotspot-1', action: 'click' };
      
      DataLayerService.sendHotspotClickEvent(data);
      
      await new Promise(resolve => setTimeout(resolve, 150));
      
      expect(mockDataLayer).toHaveLength(1);
      expect(mockDataLayer[0]).toEqual({
        event: EventDataLayerNames.HOTSPOT_CLICK,
        hotspotId: 'hotspot-1',
        action: 'click'
      });
    });

    it('should send hotspot video play event', async () => {
      const data = { hotspotId: 'hotspot-1', videoId: 'video-1' };
      
      DataLayerService.sendHotspotVideoPlayEvent(data);
      
      await new Promise(resolve => setTimeout(resolve, 150));
      
      expect(mockDataLayer).toHaveLength(1);
      expect(mockDataLayer[0]).toEqual({
        event: EventDataLayerNames.HOTSPOT_VIDEO_PLAY,
        hotspotId: 'hotspot-1',
        videoId: 'video-1'
      });
    });
  });

  describe('Menu and Navigation Events', () => {
    it('should send mega menu event', async () => {
      const data = { menuId: 'mega-menu-1', action: 'open' };
      
      DataLayerService.sendMegaMenuEvent(data);
      
      await new Promise(resolve => setTimeout(resolve, 150));
      
      expect(mockDataLayer).toHaveLength(1);
      expect(mockDataLayer[0]).toEqual({
        event: EventDataLayerNames.MEGA_MENU,
        menuId: 'mega-menu-1',
        action: 'open'
      });
    });

    it('should send footer event', async () => {
      const data = { linkId: 'footer-link-1', section: 'footer' };
      
      DataLayerService.sendFooterEvent(data);
      
      await new Promise(resolve => setTimeout(resolve, 150));
      
      expect(mockDataLayer).toHaveLength(1);
      expect(mockDataLayer[0]).toEqual({
        event: EventDataLayerNames.FOOTER,
        linkId: 'footer-link-1',
        section: 'footer'
      });
    });

    it('should send left menu event', async () => {
      const data = { menuId: 'left-menu-1', action: 'expand' };
      
      DataLayerService.sendLeftMenuEvent(data);
      
      await new Promise(resolve => setTimeout(resolve, 150));
      
      expect(mockDataLayer).toHaveLength(1);
      expect(mockDataLayer[0]).toEqual({
        event: EventDataLayerNames.LEFT_MENU,
        menuId: 'left-menu-1',
        action: 'expand'
      });
    });

    it('should send section menu event', async () => {
      const data = { sectionId: 'section-1', action: 'navigate' };
      
      DataLayerService.sendSectionMenuEvent(data);
      
      await new Promise(resolve => setTimeout(resolve, 150));
      
      expect(mockDataLayer).toHaveLength(1);
      expect(mockDataLayer[0]).toEqual({
        event: EventDataLayerNames.SECTION_MENU,
        sectionId: 'section-1',
        action: 'navigate'
      });
    });

    it('should send hero navigation event', async () => {
      const data = { heroId: 'hero-1', direction: 'next' };
      
      DataLayerService.sendHeroNavigationEvent(data);
      
      await new Promise(resolve => setTimeout(resolve, 150));
      
      expect(mockDataLayer).toHaveLength(1);
      expect(mockDataLayer[0]).toEqual({
        event: EventDataLayerNames.HERO_NAVIGATION,
        heroId: 'hero-1',
        direction: 'next'
      });
    });
  });

  describe('Marketing and Lead Events', () => {
    it('should send mkto lead event', async () => {
      const data = { leadId: 'lead-1', source: 'form' };
      
      DataLayerService.sendMktoLeadEvent(data);
      
      await new Promise(resolve => setTimeout(resolve, 150));
      
      expect(mockDataLayer).toHaveLength(1);
      expect(mockDataLayer[0]).toEqual({
        event: EventDataLayerNames.MKTO_LEAD,
        leadId: 'lead-1',
        source: 'form'
      });
    });

    it('should send LinkedIn visitor event', () => {
      const args = ['set', 'linkedin_partner_id', '123456'];
      
      DataLayerService.sendLinkedinVisitor(...args);
      
      expect(mockGtag).toHaveBeenCalledWith(...args);
    });
  });

  describe('Mini Content Events', () => {
    it('should send mini content event', async () => {
      const data = { contentId: 'mini-content-1', type: 'article' };
      
      DataLayerService.sendMiniContentEvent(data);
      
      await new Promise(resolve => setTimeout(resolve, 150));
      
      expect(mockDataLayer).toHaveLength(1);
      expect(mockDataLayer[0]).toEqual({
        event: EventDataLayerNames.MINI_CONTENT,
        contentId: 'mini-content-1',
        type: 'article'
      });
    });

    it('should send mini contact event', async () => {
      const data = { contactId: 'contact-1', method: 'email' };
      
      DataLayerService.sendMiniContactEvent(data);
      
      await new Promise(resolve => setTimeout(resolve, 150));
      
      expect(mockDataLayer).toHaveLength(1);
      expect(mockDataLayer[0]).toEqual({
        event: EventDataLayerNames.MINI_CONTACT,
        contactId: 'contact-1',
        method: 'email'
      });
    });

    it('should send mini next event', async () => {
      const data = { journeyId: 'journey-1', step: 2 };
      
      DataLayerService.sendMiniNextEvent(data);
      
      await new Promise(resolve => setTimeout(resolve, 150));
      
      expect(mockDataLayer).toHaveLength(1);
      expect(mockDataLayer[0]).toEqual({
        event: EventDataLayerNames.MINI_NEXT,
        journeyId: 'journey-1',
        step: 2
      });
    });
  });

  describe('Interactive Events', () => {
    it('should send expand click event', async () => {
      const data = { elementId: 'expand-1', action: 'expand' };
      
      DataLayerService.sendExpandClick(data);
      
      await new Promise(resolve => setTimeout(resolve, 150));
      
      expect(mockDataLayer).toHaveLength(1);
      expect(mockDataLayer[0]).toEqual({
        event: EventDataLayerNames.EXPAND_CLICK,
        elementId: 'expand-1',
        action: 'expand'
      });
    });

    it('should send calendar add event', async () => {
      const data = { eventId: 'event-1', calendar: 'google' };
      
      DataLayerService.sendCalendarAdd(data);
      
      await new Promise(resolve => setTimeout(resolve, 150));
      
      expect(mockDataLayer).toHaveLength(1);
      expect(mockDataLayer[0]).toEqual({
        event: EventDataLayerNames.CALENDAR_ADD,
        eventId: 'event-1',
        calendar: 'google'
      });
    });
  });

  describe('Media Events', () => {
    it('should send Kaltura player event', async () => {
      const data = { videoId: 'video-1', action: 'play' };
      
      DataLayerService.sendKalturaPlayerEvent(data);
      
      await new Promise(resolve => setTimeout(resolve, 150));
      
      expect(mockDataLayer).toHaveLength(1);
      expect(mockDataLayer[0]).toEqual({
        event: EventDataLayerNames.KALTURA_PLAYER_EVENT,
        videoId: 'video-1',
        action: 'play'
      });
    });
  });

  describe('Popup Events', () => {
    it('should send popup loaded event', async () => {
      const data = { popupId: 'popup-1', type: 'modal' };
      
      DataLayerService.sendPopupLoadedEvent(data);
      
      await new Promise(resolve => setTimeout(resolve, 150));
      
      expect(mockDataLayer).toHaveLength(1);
      expect(mockDataLayer[0]).toEqual({
        event: EventDataLayerNames.POPUP_LOADED,
        popupId: 'popup-1',
        type: 'modal'
      });
    });

    it('should send popup close event', async () => {
      const data = { popupId: 'popup-1', method: 'close-button' };
      
      DataLayerService.sendPopupCloseEvent(data);
      
      await new Promise(resolve => setTimeout(resolve, 150));
      
      expect(mockDataLayer).toHaveLength(1);
      expect(mockDataLayer[0]).toEqual({
        event: EventDataLayerNames.POPUP_CLOSE,
        popupId: 'popup-1',
        method: 'close-button'
      });
    });

    it('should send popup click event', async () => {
      const data = { popupId: 'popup-1', elementId: 'button-1' };
      
      DataLayerService.sendPopupClickEvent(data);
      
      await new Promise(resolve => setTimeout(resolve, 150));
      
      expect(mockDataLayer).toHaveLength(1);
      expect(mockDataLayer[0]).toEqual({
        event: EventDataLayerNames.POPUP_CLICK,
        popupId: 'popup-1',
        elementId: 'button-1'
      });
    });
  });

  describe('Multiple Events', () => {
    it('should handle multiple events in sequence', async () => {
      const events = [
        { method: 'sendCarouselShownEvent', data: { carouselId: 'carousel-1' } },
        { method: 'sendCarouselClickEvent', data: { carouselId: 'carousel-1', itemId: 'item-1' } },
        { method: 'sendProductClickEvent', data: { productId: 'product-1' } }
      ];

      for (const event of events) {
        (DataLayerService as any)[event.method](event.data);
      }

      await new Promise(resolve => setTimeout(resolve, 150));

      expect(mockDataLayer).toHaveLength(3);
      expect(mockDataLayer[0].event).toBe(EventDataLayerNames.CAROUSEL_SHOWN);
      expect(mockDataLayer[1].event).toBe(EventDataLayerNames.CAROUSEL_CLICK);
      expect(mockDataLayer[2].event).toBe(EventDataLayerNames.PRODUCT_CLICK);
    });
  });
});
