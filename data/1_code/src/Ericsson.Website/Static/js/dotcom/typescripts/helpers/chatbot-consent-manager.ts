import { getCookiePurposeNames, isConsentSet, isFullConsent } from "./get-cookie-purpose-names";
import anonymousChatbot from '../anonymous-chatbot-manager';
import authenticatedChatbot from '../authenticated-chatbot-manager';
import { fixIconsOnScroll } from "./fix-icons-on-scroll";

/**
 * Interface for chatbot configuration model.
 */
interface chatbotConfigModel {
  type: string;
  url: string;
}

/**
 * Class representing a chatbot consent manager.
 */
class ChatbotConsentManager {
  initializedChatbot = false;
  chatBotManager?: (url: any, onLoaded: any) => void;
  onLoadCallBack?: () => void;
  purposeNames?: string[];

  /**
   * Create a chatbot consent manager.
   * @param {chatbotConfigModel} chatBotConfigs - The chatbot configuration.
   * @param {() => void} onLoadCallBack - The callback to execute when the chatbot is loaded.
   */
  constructor(public chatBotConfigs: chatbotConfigModel, onLoadCallBack?: () => void) {
    if(this.chatBotConfigs.type === 'anonymous') {
      this.chatBotManager = anonymousChatbot;
    } else if(this.chatBotConfigs.type === 'authenticated') {
      this.chatBotManager = authenticatedChatbot;
    }

    this.onLoadCallBack = onLoadCallBack;
  }

  /**
   * Initialize the chatbot consent manager.
   */
  init() {
    this.initChatBot();
    this.forceConsentForUserLoggedIn();

    window.__cmp && window.__cmp("addEventListener", ["settings", () => {
      this.initChatBot();
      this.forceConsentForUserLoggedIn();
    }, false], null);

    window.__cmp && window.__cmp("addEventListener", ["consent", () => {
      this.initChatBot();
    }, false], null);

    window.__cmp && window.__cmp("addEventListener", ["consentscreenoff", () => {
      this.forceConsentForUserLoggedIn();
    }, false], null);
  }

  /**
   * Initialize the chatbot.
   */
  initChatBot() {
    this.purposeNames = getCookiePurposeNames();

    if(this.isEnabledChatbot()) {
      document.body.classList.remove('no-chatbot-icon');
      !this.initializedChatbot && this.loadChatBot();
    } else {
      document.body.classList.add('no-chatbot-icon');
    }
  }

  /**
   * Force consent for logged in user.
   */
  forceConsentForUserLoggedIn() {
    const isLoggedIn = document.documentElement.classList.contains('logged-in');

    if(window.__cmp && isLoggedIn) {
      setTimeout(() => {
        if(!isFullConsent()) {
          window.__cmp('setConsent', 1);
          window.cmpmngr?.notifyTCFChange(true);
        }
      });
    }
  }

  /**
   * Load the chatbot.
   */
  loadChatBot() {
    this.initializedChatbot = true;

    if(this.chatBotManager) {
      this.chatBotManager(this.chatBotConfigs.url, this.onChatbotLoaded.bind(this))
    }
  }

  /**
   * Execute when the chatbot is loaded.
   */
  onChatbotLoaded() {
    const facadeChatbotIcon = document.querySelector('.facade-chatbot-icon');

    fixIconsOnScroll();
    facadeChatbotIcon && facadeChatbotIcon.remove();

    this.setDisplayChatbotIconOnLoad();

    this.onLoadCallBack && this.onLoadCallBack();
  }

  setDisplayChatbotIconOnLoad() {
    const isLoggedIn = document.documentElement.classList.contains('logged-in');

    if(!isConsentSet() && !isLoggedIn) {
      this.hideChatbotIconOnLoad();
    } else {
      this.showChatbotIconOnLoad();
    }
  }

  hideChatbotIconOnLoad() {
    const isLoggedIn = document.documentElement.classList.contains('logged-in');
    const chatWidget = document.querySelector('.avaamo__chat__widget');

    chatWidget && !isLoggedIn && chatWidget.classList.add('hide');
  }

  showChatbotIconOnLoad() {
    const chatWidget = document.querySelector('.avaamo__chat__widget');

    chatWidget && this.purposeNames?.includes('statistics') && chatWidget.classList.remove('hide');
  }

  isEnabledChatbot() {
    const isLoggedIn = document.documentElement.classList.contains('logged-in');

    return !!this.chatBotConfigs.url && (this.purposeNames?.includes('statistics') || !!isLoggedIn);
  }
}

export { ChatbotConsentManager };
