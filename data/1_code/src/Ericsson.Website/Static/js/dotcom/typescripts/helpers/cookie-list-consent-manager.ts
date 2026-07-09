import { showConsentScreen } from "./showConsentScreen";

/**
 * Class representing a cookie list consent manager.
 */
class CookieListConsentManager {
  footerConsentNode: HTMLAnchorElement | null;
  cookieListNode: HTMLElement | null;

  /**
   * Create a cookie list consent manager.
   * @param {Object} param0 - The selectors for the footer consent and cookie list.
   * @param {string} param0.footerConsentSelector - The selector for the footer consent.
   * @param {string} param0.cookieListSelector - The selector for the cookie list.
   */
  constructor({
    footerConsentSelector,
    cookieListSelector
  }: {
    footerConsentSelector: string,
    cookieListSelector: string
  }) {
    this.footerConsentNode = document.querySelector<HTMLAnchorElement>(footerConsentSelector);
    this.cookieListNode = document.querySelector<HTMLElement>(cookieListSelector);
  }

  /**
   * Initialize the cookie list consent manager.
   */
  init() {
    this.footerConsentEvent();
    this.initCookieListScript();
  }

  /**
   * Add an event listener for the footer consent.
   */
  footerConsentEvent() {
    if(!this.footerConsentNode) {
      return;
    }

    this.footerConsentNode.tabIndex = 0;

    this.footerConsentNode.href = 'javascript:void(0)';

    this.footerConsentNode.addEventListener('click', (event: Event) => {
      event.preventDefault();
      showConsentScreen();
    });
    this.footerConsentNode.addEventListener('keydown', (event: KeyboardEvent) => {
      if (event.key === 'Enter') {
        event.preventDefault();
        this.footerConsentNode?.click();
      }
    });
  }

  /**
   * Initialize the cookie list script.
   */
  initCookieListScript() {
    if(!this.cookieListNode) {
      return;
    }

    const scriptAlreadyExist = document.getElementById('CookieDeclaration');

    if(scriptAlreadyExist) {
      return;
    }

    const script = document.createElement('script');
    script.async = true;
    script.id = 'CookieDeclaration';

    if(window.isConsentManagerLoaded) {
      script.src = '/delivery/cookieinfo';
      
      //get category description from consent manager and populate them to the table. if not available, fallback to data in site setting
      script.onload = () => {
        if(window.cmp_config_data &&
            window.cmp_config_data.purposes &&
            window.cmp_config_data.purposes.length > 0){

          window.cmp_config_data.purposes.forEach(item => {
            const purposeDescElement = document.getElementById('cookie-purpose_' + item.nt.toLowerCase());

            if(purposeDescElement == null)
              return;

            purposeDescElement.innerHTML = item.dt;
          });

        }
      }
      
    }

    // load script node after cookie list node
    this.cookieListNode.after(script);
  }
}

export { CookieListConsentManager };