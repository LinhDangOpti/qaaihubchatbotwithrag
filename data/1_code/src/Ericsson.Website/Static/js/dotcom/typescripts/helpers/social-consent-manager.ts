import { getCookiePurposeNames, isConsentSet } from "./get-cookie-purpose-names";
import { navigateByArrows } from "../globalization-util";

/**
 * Class representing a social consent manager.
 * This class manages the visibility of social elements based on cookie consent.
 */
class SocialConsentManager {
  purposeNames?: string[];

  /**
   * Initialize the social consent manager.
   */
  init() {
    this.addEvent();
  }

  /**
   * Hide social elements.
   */
  hideElement() {
    const share = document.querySelector('.sticky-share-fn');
    const shareToggle = document.querySelector('.sticky-share-fn__toggle');
    const feedBack = document.querySelector('.sticky-feedback-fet');
    const chatWidget = document.querySelector('.avaamo__chat__widget');
    const chatbotFacade = document.querySelector('.facade-chatbot-icon');

    share && share.classList.add('hide');
    shareToggle && shareToggle.setAttribute('tabindex', '-1');
    feedBack && feedBack.classList.add('hide');
    chatWidget && chatWidget.classList.add('hide');
    chatbotFacade && chatbotFacade.classList.add('hide');
  }

  /**
   * Show social elements.
   */
  showElement() {
    this.purposeNames = getCookiePurposeNames();
    const share = document.querySelector('.sticky-share-fn');
    const shareToggle = document.querySelector('.sticky-share-fn__toggle');
    const feedBack = document.querySelector('.sticky-feedback-fet');
    const chatWidget = document.querySelector('.avaamo__chat__widget');
    const chatbotFacade = document.querySelector('.facade-chatbot-icon');

    share && share.classList.remove('hide');
    shareToggle && shareToggle.setAttribute('tabindex', '0');
    feedBack && feedBack.classList.remove('hide');
    chatWidget && this.purposeNames.includes('statistics') && chatWidget.classList.remove('hide');
    chatbotFacade && this.purposeNames.includes('statistics') && chatbotFacade.classList.remove('hide');

    navigateByArrows();
  }

  /**
   * Add event listeners for consent screen.
   */
  addEvent() {
    const isLoggedIn = document.documentElement.classList.contains('logged-in');

    if(!isConsentSet() && !isLoggedIn) {
      this.hideElement();
    } else {
      this.showElement();
    }

    window.__cmp && window.__cmp("addEventListener", ["consentscreen", () => {
      if(!isLoggedIn) {
        this.hideElement();
      }
    }, false], null);

    window.__cmp && window.__cmp("addEventListener", ["consentscreenoff", () => {
      this.showElement();
    }, false], null);
  }
};

export { SocialConsentManager };
