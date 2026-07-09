/**
 * Retrieves the value of a specified cookie.
 *
 * @param {string} name - The name of the cookie.
 * @returns {string|null} The value of the cookie, or null if the cookie does not exist.
 */
function getCookie(name: string) {
    var nameEQ = name + "=";
    var ca = document.cookie.split(';');

    for (var i = 0; i < ca.length; i++) {
        var c = ca[i];
        while (c.charAt(0) === ' ') c = c.substring(1, c.length);
        if (c.indexOf(nameEQ) === 0) return c.substring(nameEQ.length, c.length);
    }

    return null;
}

/**
 * Navigates by arrows.
 */
export const navigateByArrows = () => {
    const thumbUp = '.sticky-feedback-fet:not(.hide) .sff-btn--tu',
        thumbDown = '.sticky-feedback-fet:not(.hide) .sff-btn--td',
        chatbot = '.avaamo__icon-close-icon',
        pause = '.pause-element__toggle:not(.hide)',
        share = '.sticky-share-fn__toggle:not(.hide)';

    const shareItems = 'share-fn-item__link';
    const shareItemsGroup = Array.from(document.getElementsByClassName(shareItems)) as HTMLElement[];
    const shareItemLength = shareItemsGroup.length;

    const pauseItems = 'pause-element__play-pause';
    const pauseElement = document.querySelector('.' + pauseItems) as HTMLElement | null;

    const hasChatbotIcon = document.querySelector(chatbot) as HTMLElement;

    let menuPostition = 0;

    const arrows = ['ArrowUp', 'ArrowDown', 'ArrowLeft', 'ArrowRight'] as const;

    const elems = [
        {
            el: pause,
            ArrowUp: [],
            ArrowDown: [share, chatbot, thumbDown, thumbUp],
            ArrowLeft: [],
            ArrowRight: [],
            open: false,
            openItem: pauseItems,
        },
        {
            el: share,
            ArrowUp: [pause],
            ArrowDown: [],
            ArrowLeft: [chatbot, thumbDown, thumbUp],
            ArrowRight: [],
            open: false,
            openItem: shareItems,
        },
        {
            el: chatbot,
            ArrowUp: [],
            ArrowDown: [],
            ArrowLeft: [thumbDown, thumbUp],
            ArrowRight: [share, pause],
            open: false,
            openItem: null,
        },
        {
            el: thumbDown,
            ArrowUp: [],
            ArrowDown: [],
            ArrowLeft: [thumbUp],
            ArrowRight: [chatbot, share, pause],
            open: false,
            openItem: null,
        },
        {
            el: thumbUp,
            ArrowUp: [],
            ArrowDown: [],
            ArrowLeft: [],
            ArrowRight: [thumbDown, chatbot, share, pause],
            open: false,
            openItem: null,
        }
    ];

    if(hasChatbotIcon == null){
        for (const elem of elems) {
            const el = document.querySelector(elem.el) as HTMLElement;

            const menuItems = document.getElementsByClassName(elem.openItem || '') as HTMLCollectionOf<HTMLElement>;
            const menuLength = menuItems.length;

            if (el !== null) {
                el.addEventListener('keydown', (event: KeyboardEvent) => {
                    let isOpen = elem.open;
                    if (event.key === 'ArrowUp' || event.key === 'ArrowDown') {
                        event.preventDefault();
                        event.stopPropagation();
                    }
                    if (
                        (elem.el === pause && document.querySelector(".pause-element")?.classList.contains("active"))
                        || (elem.el === share && document.querySelector(".sticky-share-fn")?.classList.contains("active"))
                    ) {
                        isOpen = true;
                    } else {
                        isOpen = false;
                    }
                    if (!isOpen) {
                        for (const arrow of arrows) {
                            if (event.key === arrow) {
                                for (const e of elem[arrow]) {
                                    if (!elem[arrow].length) 
                                        break;
                                    const element = document.querySelector(e) as HTMLElement | null;
                                    if (element !== null) {
                                        element.focus();
                                        break;
                                    }
                                }
                            }
                        }
                        menuPostition = 0;
                    } else {
                        if (elem.openItem !== null) {
                            if (event.key === 'ArrowDown') {
                                (menuItems[0] as HTMLElement).focus();
                                menuPostition = 0;
                            } else if (event.key === 'ArrowUp') {
                                (menuItems[menuLength - 1] as HTMLElement).focus();
                                menuPostition = menuLength - 1;
                            }
                        }
                    }
                });
            }

        }
        shareItemsGroup?.forEach(item => {
            item.addEventListener('keydown', (event: KeyboardEvent) => {
                if (event.key === 'ArrowUp' || event.key === 'ArrowDown') {
                    event.preventDefault();
                    event.stopPropagation();
                }
                if (event.key === 'ArrowUp' && menuPostition > 0) {
                    (shareItemsGroup[menuPostition - 1] as HTMLElement).focus();
                    menuPostition--;
                } else if (event.key === 'ArrowDown' && menuPostition < (shareItemLength - 1)) {
                    (shareItemsGroup[menuPostition + 1] as HTMLElement).focus();
                    menuPostition++;
                } else if ((event.key === 'ArrowUp' && menuPostition === 0) || (event.key === 'ArrowDown' && menuPostition === (shareItemLength - 1))) {
                    const element = document.querySelector(share) as HTMLElement | null;
                    if (element !== null) {
                        element.focus();
                        menuPostition = 0;
                    }
                }
            });
        });

        pauseElement?.addEventListener('keydown', (event: KeyboardEvent) => {
            if (event.key === 'ArrowUp' || event.key === 'ArrowDown') {
                event.preventDefault();
                event.stopPropagation();
                const element = document.querySelector(pause) as HTMLElement | null;
                if (element !== null) {
                    element.focus();
                }
            }
        });
    }else{
        const chatbotIcon = document.querySelector(chatbot) as HTMLElement;
        chatbotIcon.onkeydown = (event: KeyboardEvent) => {
            const left = [thumbDown, thumbUp];
            const right = [share, pause];
            if (event.key === 'ArrowLeft') {
                for(const el of left){
                    if(el !== null){
                        (document.querySelector(el) as HTMLElement).focus();
                        break;
                    }
                };
            } else if (event.key === 'ArrowRight') {
                for(const el of right){
                    if(el !== null){
                        (document.querySelector(el) as HTMLElement).focus();
                        break;
                    }
                };
            }
        };
    }
};

async function waitForYouTubeIframeAPIReady() {
  return new Promise((resolve) => {
    const interval = setInterval(() => {
      if(globalThis.window.youTubeIframeAPIReady) {
        clearInterval(interval);
        resolve(true);
      }
    }, 500);
  });
}


class GlobalizationUtil {
    length?: number;

    /**
     * Retrieves the user's market information from a cookie.
     *
     * This method uses the "UserMarket" cookie to determine the user's market.
     * The market information can be used to customize the user's experience, such as showing content in their language or showing region-specific content.
     *
     * @returns {string|null} The user's market, represented as a string, or null if the "UserMarket" cookie does not exist.
     */
    getUserMarket() {
        let userMarket = getCookie("UserMarket");

        return userMarket;
    }

    /**
     * Creates a debounced function that delays invoking the provided function until after `wait` milliseconds have elapsed since the last time the debounced function was invoked.
     *
     * @param {Function} func - The function to debounce.
     * @param {number} wait - The number of milliseconds to delay.
     * @param {boolean} [immediate=false] - Specify invoking on the leading edge of the timeout.
     * @returns {Function} Returns the new debounced function.
     */
    debounce(func: Function, wait: number, immediate?: boolean) {
        let timeout: NodeJS.Timeout | null;

        return function () {
            const later = function () {
                timeout = null;

                if (!immediate) func(arguments);
            };
            const callNow = immediate && !timeout;

            timeout && clearTimeout(timeout);
            timeout = setTimeout(later, wait);

            if (callNow) func(arguments);
        };
    }

    /**
     * Checks if the current array is equal to another array.
     *
     * This method compares the lengths of the arrays and each element in the arrays.
     * If the arrays have different lengths or different elements, they are not equal.
     * If the arrays have the same length and the same elements, they are equal.
     *
     * @param {Array<any>} array - The array to compare with the current array.
     * @returns {boolean} True if the arrays are equal, false otherwise.
     */
    isEquals(array: Array<any>) {
        // if the other array is a falsy value, return
        if (!array)
            return false;

        // compare lengths - can save a lot of time 
        if (this.length != array.length)
            return false;

        for (var i = 0, l = this.length; i < l; i++) {
            // Check if we have nested arrays
            if (this[i] instanceof Array && array[i] instanceof Array) {
                // recurse into the nested arrays
                if (!this[i].equals(array[i]))
                    return false;
            }
            else if (this[i] != array[i]) {
                // Warning - two different object instances will never be equal: {x:20} != {x:20}
                return false;
            }
        }

        return true;
    }

    /**
     * Deletes null, undefined, or empty string attributes from an object.
     *
     * This method iterates over the attributes of an object and deletes any attribute that is null, undefined, or an empty string.
     *
     * @param {Object} obj - The object to delete null, undefined, or empty string attributes from.
     * @returns {Object} The object without null, undefined, or empty string attributes.
     */
    deleteNullOrEmptyObjectAttribute(obj: Object) {
        for (var key in obj) {
            if (obj[key] === null || obj[key] === undefined || obj[key] === '') {
                delete obj[key];
            }
        }

        return obj;
    }

    /**
     * Truncates a string to a specified maximum length, attempting to cut at a natural break point.
     *
     * @param {string} text - The input string to truncate.
     * @param {number} max - The maximum length of the truncated string.
     * @returns {string} The truncated string with an ellipsis if truncation occurred.
     */
    truncate(text: string, max: number): string {
        if (!text) return '';
        text = String(text).trim();
        if (text.length <= max) return text;

        // Take a little extra to help find a natural break (avoid cutting right before punctuation)
        const probe = text.slice(0, Math.min(text.length, max + 8));

        // Prefer last whitespace as natural break
        let idx = probe.lastIndexOf(' ');

        // If no whitespace found, try common sentence punctuation as break
        if (idx === -1) {
            const punctuations = ['.', '!', '?', ';', ','];
            idx = punctuations
                .map(p => probe.lastIndexOf(p))
                .reduce((a, b) => Math.max(a, b), -1);
            // if we found punctuation, cut after it
            if (idx !== -1) idx = idx + 1;
        }

        // Fallback: hard cut at max
        if (idx === -1 || idx === 0) idx = max;

        let out = text.slice(0, idx).trimEnd();

        // Ensure we didn't return an empty string
        if (!out) out = text.slice(0, max).trimEnd();

        return out + '…';
    }
    
    cleanHTML(input: string): string {
        
        if (!input) {
            return '';
        }
        
        const parser = new DOMParser();
        const doc = parser.parseFromString(input, 'text/html');
        return doc.body.textContent || '';
    }
}

const globalizationUtil = new GlobalizationUtil();

export default GlobalizationUtil;
export { globalizationUtil, waitForYouTubeIframeAPIReady };
