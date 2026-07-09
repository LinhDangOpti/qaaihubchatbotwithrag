interface BrowserDetectionManagerConfigModel {
    closeButtonClickedCookie: string;
    closeButtonSelector: string;
    warningSelector: string;
    inFormOrLink: boolean;
    versions: { [key: string]: RegExp };
    browsers: { [key: string]: RegExp };
}

class BrowserDetectionManager {
    closeButtonClickedCookie: string;
    closeButtonSelector: string;
    warningSelector: string;
    inFormOrLink: boolean;
    versions: { [key: string]: RegExp };
    browsers: { [key: string]: RegExp };
    source: string;
    browserName: string;
    browserVersion: string;

    constructor({
        closeButtonClickedCookie,
        closeButtonSelector,
        warningSelector,
        inFormOrLink,
        versions,
        browsers
    }: BrowserDetectionManagerConfigModel) {
        this.closeButtonClickedCookie = closeButtonClickedCookie;
        this.closeButtonSelector = closeButtonSelector;
        this.warningSelector = warningSelector;
        this.inFormOrLink = inFormOrLink;
        this.versions = versions;
        this.browsers = browsers;

        this.source = navigator.userAgent.replace(/^\s*/, '').replace(/\s*$/, '');

        this.browserName = this.getBrowserName(this.source);

        this.browserVersion = this.getBrowserVersion(this.source);

        this.init();
    }

    init() {
        const sessionData = this.getCookie(this.closeButtonClickedCookie);

        if (sessionData) {
            const warning = document.querySelector(this.warningSelector);

            if (warning) {
                warning.classList.add("hidden");
            }
        }

        this.registerEventHandler();
        this.showWarning();
    }

    registerEventHandler() {
        const warning = document.querySelector(this.warningSelector);

        if (warning) {
            warning.classList.add("hidden");
        }

        // add event for anchors
        const allAnchors = document.querySelectorAll<HTMLAnchorElement>("a");

        allAnchors.forEach((anchor) => {
            anchor.addEventListener('click', () => {
                this.inFormOrLink = true;
            });
        });
        
        // add event for forms
        const allForms = document.querySelectorAll<HTMLFormElement>("form");

        allForms.forEach(form => {
            form.addEventListener('submit', () => {
                this.inFormOrLink = true;
            });
        });

        // add event for close button
        const closeBtn = document.querySelector<HTMLElement>(this.closeButtonSelector);

        closeBtn?.addEventListener('click', () => {
            this.setCookie(this.closeButtonClickedCookie, true);

            //hide warning message
            if (warning != null) {
                warning.classList.add("hidden");
            }
        });

        // add event for onbeforeunload
        window.addEventListener('beforeunload', () => {
            if (!this.inFormOrLink) {
                this.deleteCookie(this.closeButtonClickedCookie);
            }
        });
    }

    setCookie(cName: string, cValue: string | boolean, expireDays?: number) {
        if (expireDays !== undefined) {
            const d = new Date();

            d.setTime(d.getTime() + (expireDays * 24 * 60 * 60 * 1000));

            const expires = "expires=" + d.toUTCString();

            document.cookie = cName + "=" + cValue + ";" + expires + ";path=/";
        } else {
            document.cookie = cName + "=" + cValue + ";path=/;";
        }
    }

    getCookie(cName: string) {
        const name = cName + "=";
        const ca = document.cookie.split(';');

        for (let i = 0; i < ca.length; i++) {
            let c = ca[i];

            while (c.charAt(0) == ' ') {
                c = c.substring(1);
            }

            if (c.indexOf(name) == 0) {
                return c.substring(name.length, c.length);
            }
        }

        return "";
    }

    showWarning() {
        const isCloseButtonClicked = this.getCookie(this.closeButtonClickedCookie);
        const isSupported = this.isSupportedBrowser();

        if (!isSupported && !isCloseButtonClicked) {
            const warning = document.querySelector(this.warningSelector);

            if (warning != null) {
                warning.classList.remove("hidden");
            }
        }
    }

    deleteCookie(cName: string) {
        document.cookie = cName + '=; expires=Thu, 01 Jan 1970 00:00:01 GMT;path=/;';
    }

    isSupportedBrowser() {
        if (this.browserName == 'Edge Legacy' ||
            this.browserName == 'IE' ||
            this.browserName == 'IE 11') {
            return false;
        }

        return true;
    }

    getBrowserName(source: string) {
        if (this.browsers.Edge.test(source)) {
            return 'Edge';
        } else if (this.browsers.EdgeLegacy.test(source)) {
            return 'Edge Legacy';
        } else if (this.browsers.Chrome.test(source)) {
            return 'Chrome';
        } else if (this.browsers.Safari.test(source)) {
            return 'Safari';
        } else if (this.browsers.IE.test(source)) {
            return 'IE';
        } else if (this.browsers.IE11.test(source)) {
            return 'IE 11';
        } else if (this.browsers.Opera.test(source)) {
            return 'Opera';
        } else if (this.browsers.Firefox.test(source)) {
            return 'FireFox';
        }

        return 'unknown';
    }

    getBrowserVersion(source) {
        var regex;
        switch (this.browserName) {
        case 'Chrome':
                if (this.versions.Chrome.test(source)) {
                return RegExp.$1;
            }
            break;
        case 'Safari':
                if (this.versions.Safari.test(source)) {
                return RegExp.$1;
            }
            break;
        case 'FireFox':
                if (this.versions.Firefox.test(source)) {
                return RegExp.$1;
            }
            break;
        case 'IE':
                if (this.versions.IE.test(source)) {
                return RegExp.$1;
            }
            break;
        case 'Edge':
            if (this.versions.Edge.test(source)) {
                return RegExp.$1;
            }
            break;
        case 'Edge Legacy':
            if (this.versions.EdgeLegacy.test(source)) {
                return RegExp.$1;
            }
            break;
        default:
            regex = /#\{name\}[\/ ]([\d\w\.\-]+)/i;
                if (regex.test(source)) {
                return RegExp.$1;
            }
        }

        return "";
    }
}

const browserDetectionManager = new BrowserDetectionManager({
    closeButtonClickedCookie: "CloseButtonClicked",
    closeButtonSelector: '.legacy-banner__atn',
    warningSelector: '.legacy-banner',
    inFormOrLink: false,
    versions: {
        Firefox: /firefox\/([\d\w\.\-]+)/i,
        IE: /msie\s([\d\.]+[\d])/i,
        Chrome: /chrome\/([\d\w\.\-]+)/i,
        Safari: /version\/([\d\w\.\-]+)/i,
        Edge: /edg\s([\d\.]+[\d])/i,
        EdgeLegacy: /edge\s([\d\.]+[\d])/i
    },
    browsers: {
        Chrome: /chrome/i,
        Safari: /safari/i,
        IE: /msie/i,
        Edge: /edg\//i,
        EdgeLegacy: /edge/i,
        Opera: /opera/i,
        Firefox: /firefox/i,
        IE11: /trident/i
    },
});

export default BrowserDetectionManager;
export { browserDetectionManager };