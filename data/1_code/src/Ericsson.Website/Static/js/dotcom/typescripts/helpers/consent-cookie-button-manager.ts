import { getCookiePurposeNames } from "./get-cookie-purpose-names";
import { showConsentScreen, withDrawConsent } from "./showConsentScreen";

/**
 * Class representing a consent cookie button manager.
 */
class ConsentCookieButtonManager {
  CBbuttons: HTMLDivElement | null;

  /**
   * Create a consent cookie button manager.
   * @param {string} buttonSelector - The selector for the button.
   */
  constructor(public buttonSelector: string) {
    this.CBbuttons = document.querySelector<HTMLDivElement>(buttonSelector);
  }

  /**
   * Initialize the consent cookie button manager.
   */
  init() {
    if(!this.CBbuttons) {
      return;
    }

    this.createButtons();
    this.showCookieTypes();
    this.addEvent();
  }

  /**
   * Create the consent and withdraw buttons.
   */
  createButtons() {
    if(!this.CBbuttons) {
      return;
    }

    // create consent element
    const showConsentELem = document.createElement('button');
    showConsentELem.className = 'btn d-block d-lg-inline-block m-0 mt-2 mr-lg-2 mt-lg-0';
    showConsentELem.textContent = 'Show your consent';
    showConsentELem.addEventListener('click', () => {
      showConsentScreen();
    });

    // create withDraw your consent element
    const withDrawConsentELem = document.createElement('button');
    withDrawConsentELem.className = 'btn d-block d-lg-inline-block m-0 mt-2 mr-lg-2 mt-lg-0';
    withDrawConsentELem.textContent = 'Withdraw your consent';
    withDrawConsentELem.addEventListener('click', () => {
      withDrawConsent();
    });

    this.CBbuttons.innerHTML = '';
    this.CBbuttons.append(showConsentELem, withDrawConsentELem);
  }

  /**
   * Show the types of cookies the user has consented to.
   */
  showCookieTypes() {
    const approvedConsentTypeElem = document.querySelector('#approved-cookie-types');

    if(!approvedConsentTypeElem) {
      return;
    }

    const purposeNames = getCookiePurposeNames();

    if(!purposeNames.length) {
      purposeNames.push('Necessary');
    }
    
    approvedConsentTypeElem.innerHTML = `<p>${purposeNames.map(item => item.charAt(0).toUpperCase() + item.slice(1)).join('<br />')}</p>`;
  }

  /**
   * Add event listeners for the consent manager.
   */
  addEvent() {
    if(window.isConsentManagerLoaded) {
      this.addConsentManagerEvent();
    }
  }

  /**
   * Add an event listener for the consent manager.
   */
  addConsentManagerEvent() {
    window.__cmp && window.__cmp("addEventListener", ["consent", this.showCookieTypes.bind(this), false], null);
  }
}

export { ConsentCookieButtonManager };