import { navigateByArrows } from "./globalization-util";
import { notificationAudioUrl } from "./helpers/apiEndpoints";

/**
 * Contains customization for ericsson.com. Whenever you update this file, please double check that these customizations still works
* */
function dotcomOnLoaded() {
  const chatbotIconEl = document.getElementsByClassName('avaamo__icon')[0] as HTMLElement;
  const toggle = document.getElementsByClassName('avaamo__icon-close-icon')[0];
  chatbotIconEl.title = 'Need some help? I’m the AI assistant who can guide you.';
  toggle?.setAttribute('tabindex', '0');
  navigateByArrows();
}

/**
 * Loads the Avaamo chatbot and sets up event handlers for opening and closing the chatbox, as well as handling bot messages.
 *
 * @param {string} url - The URL of the chatbot.
 * @param {Function} onLoaded - The callback function to be called when the chatbot is loaded.
 * @return {void}
 */
const loadAvaamoChatbot = function avaamoChatbotLoader(url, onLoaded) {
    let chatIsOpen = false;
    let chatIsClose = false;
    let unreadMsg = 0;
    let notunread = 0;
    let title = document.title;
    
    const vis = (function () {
      let stateKey;
      let eventKey;
      const keys = {
          hidden: "visibilitychange",
          webkitHidden: "webkitvisibilitychange",
          mozHidden: "mozvisibilitychange",
          msHidden: "msvisibilitychange"
      };
    
      for (stateKey in keys) {
          if (stateKey in document) {
              eventKey = keys[stateKey];
    
              break;
          }
      }
    
      return function (c ?: any) {
          if (c) document.addEventListener(eventKey, c);
    
          return !document[stateKey];
      }
    })();
    
    vis(function () {
      const hasVisibilityChanged = vis();
    
      if (hasVisibilityChanged && chatIsOpen) {
          unreadMsg = 0;
          notunread = 0;
      }
    
      document.title = hasVisibilityChanged ? title : '';
    });
    
  try {
      const AvaamoChatBot = function (this: any, t) { function o(t, o) { var n = document.createElement('script'); n.setAttribute('src', t), n.setAttribute('id', 'avm-web-channel'), n.onload = o, document.body.appendChild(n) } return this.options = t || {}, this.load = function (t) { o(this.options.url, function () { window.Avaamo.addFrame(), t && 'function' == typeof (t) && t(window.Avaamo) }) }, this } as (this: any, t: any) => void;

      const chatBox = new AvaamoChatBot({ url });

      chatBox.load(function chatboxLoadEventHandler(avaamo) {
          const d = document.getElementsByClassName('avaamo__icon')[0];
          const n = document.createElement('div');
          const not = document.createElement('div');
          const toggle = document.getElementsByClassName('avaamo__icon-close-icon')[0];

          n.className = 'notification_image';
          d.appendChild(n);

          not.className = 'txt';
          n.appendChild(not);

          avaamo.onChatBoxClose = function chatboxClosedEventHandler() {
              (document.getElementsByClassName('notification_image')[0] as HTMLElement).style.visibility = 'hidden';

              chatIsClose = true;
              chatIsOpen = false;
              toggle?.setAttribute('tabindex', '0');
              setTimeout(() => {
                (toggle as HTMLElement).focus();
              }, 200);
          };

          avaamo.onChatBoxOpen = function chatboxOpenEventHandler() {
              chatIsOpen = true;
              chatIsClose = false;
              unreadMsg = 0;
              notunread = 0;

              (document.getElementsByClassName('notification_image')[0] as HTMLElement).style.visibility = 'hidden';
              toggle?.setAttribute('tabindex', '-1');
          };

          avaamo.onChatIframeLoad = function chatIframeLoadEventHandler() {
              avaamo.onBotMessage = function botMessageHandler(message) {
                  if (chatIsClose) {
                      unreadMsg++;

                      (document.getElementsByClassName("notification_image")[0] as HTMLElement).style.visibility = 'visible';

                      if (unreadMsg > 0)
                          (document.getElementsByClassName("txt")[0] as HTMLElement).innerHTML = `${unreadMsg}`;

                      const audio = new Audio(notificationAudioUrl);
                      audio.play();
                  }
              }
          };

          onLoaded();
          dotcomOnLoaded();
      });
  } catch (botLoadingError: any) {
      console.log('Could not load chatbot', ((botLoadingError.stack) ? botLoadingError.stack : botLoadingError));
  }
};

export default loadAvaamoChatbot;