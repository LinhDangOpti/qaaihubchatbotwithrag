import { SocialConsentManager } from './helpers/social-consent-manager';
import { ConsentCookieButtonManager } from './helpers/consent-cookie-button-manager';
import { ChatbotConsentManager } from './helpers/chatbot-consent-manager';
import { CookieListConsentManager } from './helpers/cookie-list-consent-manager';
import { isConsentSet } from './helpers/get-cookie-purpose-names';
import LinkedinConsentManager from './helpers/linkedin-consent-manager';

type SocialConsentManagerModel = typeof SocialConsentManager;
type ConsentCookieButtonManagerModel = typeof ConsentCookieButtonManager;
type ChatbotConsentManagerModel = typeof ChatbotConsentManager;
type CookieListConsentManagerModel = typeof CookieListConsentManager;
type LinkedinConsentManagerModel = typeof LinkedinConsentManager;

class ConsentManager {
  public consentCookieButtonManager: InstanceType<ConsentCookieButtonManagerModel>;
  public chatbotConsentManager: InstanceType<ChatbotConsentManagerModel>;
  public socialConsentManager: InstanceType<SocialConsentManagerModel>;
  public cookieListConsentManager: InstanceType<CookieListConsentManagerModel>;
  public linkedinConsentManager: InstanceType<LinkedinConsentManagerModel>;

  constructor({
    ConsentCookieButtonManager,
    ChatbotConsentManager,
    SocialConsentManager,
    CookieListConsentManager,
    LinkedinConsentManager
  }: {
    ConsentCookieButtonManager: ConsentCookieButtonManagerModel,
    ChatbotConsentManager: ChatbotConsentManagerModel,
    SocialConsentManager: SocialConsentManagerModel,
    CookieListConsentManager: CookieListConsentManagerModel,
    LinkedinConsentManager: LinkedinConsentManagerModel
  }) {
    this.consentCookieButtonManager = new ConsentCookieButtonManager('#CBbuttons');
    this.chatbotConsentManager = new ChatbotConsentManager(
      window.chatBotConfigs || { type: '', url: '' },
      this.onChatbotLoaded.bind(this)
    );
    this.socialConsentManager = new SocialConsentManager();
    this.cookieListConsentManager = new CookieListConsentManager({
      footerConsentSelector: '#update-cookie-consent',
      cookieListSelector: '#ericsson-cookie-info'
    });
    this.linkedinConsentManager = new LinkedinConsentManager();
  }

  init() {
    // init logic show and hide element
    this.socialConsentManager.init();

    // init logic for consent cookie button
    this.consentCookieButtonManager.init();

    // init for chatbot consent manager
    this.chatbotConsentManager.init();

    // init for cookie list consent manager
    this.cookieListConsentManager.init();

    // init linkedin consent manager
    this.linkedinConsentManager.init();

    // limit data layer push
    this.limitDataLayerPush();

    // remove old Cookie
    this.removeOldCookie();
  }

  onChatbotLoaded() {
    const isLoggedIn = document.documentElement.classList.contains('logged-in');

    // chatbot is load after consent manager, so we need to re-check the chatbot icon
    if(!isConsentSet() && !isLoggedIn) {
      this.socialConsentManager.hideElement();
    }
  }

  limitDataLayerPush() {
    const isLoggedIn = document.documentElement.classList.contains('logged-in');

    if(window.cmpmngr && isLoggedIn) {
      const notifyTCFChange = window.cmpmngr.notifyTCFChange;

      window.cmpmngr.notifyTCFChange = (tracking = false) => {
        if(!tracking) {
          return;
        }

        notifyTCFChange();
      }
    }
  }

  removeOldCookie() {
    document.cookie = 'CookieConsent=;expires=Thu, 01 Jan 1970 00:00:00 GMT; path=/';
    document.cookie = 'CrossConsent=;expires=Thu, 01 Jan 1970 00:00:00 GMT; path=/';
  }
}

const consentManager = new ConsentManager({
  ConsentCookieButtonManager,
  ChatbotConsentManager,
  SocialConsentManager,
  CookieListConsentManager,
  LinkedinConsentManager
});

export default consentManager;
export { ConsentManager };