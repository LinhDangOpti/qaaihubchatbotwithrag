"use strict";

import { notificationAudioUrl } from "./helpers/apiEndpoints";
import { navigateByArrows } from "./globalization-util";

const loadAvaamoChatbot = function avaamoChatbotLoader(botUrl, onLoaded) {

    let chatIsOpen = false;
    let chatIsClose = false;
    let unreadMsg = 0;
    let notunread = 0;
    let live_agent_on = false;
    let title = document.title;
    
    /**
     * Retrieves a JSON Web Token (JWT) asynchronously by making a GET request to the "/avaamo-bot/get-token" endpoint.
     *
     * @return {Promise<Object | null>} A Promise that resolves with the JSON response from the server if the request is successful,
     *                                  or null if there is an error.
     */
    const getJwtAsync = function () {
        return fetch("/avaamo-bot/get-token").then(function (response) {
            return response.json();
        }, function () {
            console.error("Could not get user data from webserver");
            return null;
        });
    };
    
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
    
        return function (c?: any) {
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
    
        document.title = title;
    });
    
    getJwtAsync()
        .then(function (tokens) {
            if (!tokens) {
                return;
            }

            const queryString = "?theme=avm-messenger&user_info=" + tokens.userInfo;

            try {
                const AvaamoChatBot = function (this: any, t) { function o(t, o) { var n = document.createElement('script'); n.setAttribute('src', t), n.onload = o, document.body.appendChild(n) } return this.options = t || {}, this.load = function (t) { o(this.options.url, function () { window.Avaamo.addFrame(), t && 'function' == typeof (t) && t(window.Avaamo) }) }, this } as (this: any, t: any) => void;

                const chatBox = new AvaamoChatBot({ url: botUrl + queryString });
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
                        const btn = document.querySelector<HTMLElement>('#live-agent-end');
                        btn?.classList.add('hide');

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

                        if (live_agent_on) {
                            const btn = document.querySelector('#live-agent-end');
                            btn?.classList.remove('hide');
                        }

                        fetch("/avaamo-bot/on-open", {
                            method: "POST",
                        }).then(response => response.json());
                    };

                    avaamo.onChatIframeLoad = function chatIframeLoadEventHandler() {
                        const popup = document.querySelector('#avaamo__popup');
                        const botClose = document.querySelector('.avaamo_popup__close');
                        const btn = document.createElement('button');

                        btn.innerHTML = 'End Live Chat';
                        btn.id = 'live-agent-end';
                        btn.classList.add('end-live-chat');
                        btn.classList.add('hide');

                        popup?.appendChild(btn);

                        btn.addEventListener('click', function buttonClickEventHandler() {
                            window.Avaamo.sendMessage('End Live Chat', '#end agent');
                        });

                        let chkMsg = 'If you get stuck, you can always restart our conversation by typing';
                        let sessExpMsg = "session has expired";

                        avaamo.onBotMessage = function botMessageHandler(message) {
                            if (message.hasOwnProperty('content')) {
                                const ellipsisCharacter = String.fromCharCode(8230); // Using ellipsis character in string literal will output distorted character after uglified. See https://github.com/mishoo/UglifyJS/issues/1017
                                if (message.content === "I am now transferring you to an Extranet support live agent. Please wait" + ellipsisCharacter) {
                                    this.live_agent_on = true;
                                    const btn = document.querySelector('#live-agent-end');
                                    btn?.classList.remove('hide');
                                } else if (message.content.includes("Our virtual assistant will now take over the chat")) {
                                    this.live_agent_on = false;
                                    const btn = document.querySelector('#live-agent-end');
                                    btn?.classList.add('hide');
                                } else if (message.content === 'You have already exited live agent conversation'
                                    || message.content === 'reset') {
                                    this.live_agent_on = false;
                                    const btn = document.querySelector('#live-agent-end');
                                    btn?.classList.add('hide');
                                } else if (
                                    message.attachments &&
                                    message.attachments.default_card &&
                                    message.attachments.default_card.description.includes(chkMsg)
                                ) {
                                    this.live_agent_on = false;
                                    const btn = document.querySelector('#live-agent-end');
                                    btn?.classList.add('hide');
                                } else if (
                                    message.attachments &&
                                    message.attachments.default_card &&
                                    message.attachments.default_card.description.includes(sessExpMsg)
                                ) {
                                    const sessionExpireMessageTimeStamp = localStorage.getItem(
                                        "sessionExpireMessageTimeStamp"
                                    );
                                    if (window.parseFloat(sessionExpireMessageTimeStamp || '') < message.timetoken) {
                                        localStorage.setItem(
                                            "sessionExpireMessageTimeStamp",
                                            message.timetoken
                                        );

                                        setTimeout(() => {
                                            location.reload();
                                        }, 5000);
                                    }
                                }
                            }

                            if (chatIsClose) {
                                if (notunread < unreadMsg) {
                                    notunread = unreadMsg;
                                }
                                unreadMsg++;
                                (document.getElementsByClassName('notification_image')[0] as HTMLElement).style.visibility = 'visible';
                                if (unreadMsg > 0) {
                                    (document.getElementsByClassName('txt')[0] as HTMLElement).innerHTML = `${unreadMsg}`;
                                }

                                const audio = new Audio(notificationAudioUrl);
                                audio.play();
                            }

                            if (vis() == false) {
                                notunread++;

                                const audio = new Audio(notificationAudioUrl);
                                audio.play();

                                document.title = '(' + notunread + ') ' + title;
                            }
                        }
                    };

                    onLoaded();
                    toggle?.setAttribute('tabindex', '0');
                    navigateByArrows();
                });
            } catch (botLoadingError: any) {
                console.log('Could not load chatbot', ((botLoadingError.stack) ? botLoadingError.stack : botLoadingError));
            }
        });
};

export default loadAvaamoChatbot;