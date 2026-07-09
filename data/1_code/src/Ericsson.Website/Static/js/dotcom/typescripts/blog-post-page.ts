import CommonUtils from "./common-utils";

const BlogPostPage = {
    notification: ".notification",
    closePopupIconSelector: ".notification .close",
    ctaBtnSelector: ".notification .btn",
    subscriptionPopupClosedCookie: "Ericsson_Subscription_Popup_Closed",
    showPopupAfter: 0,
    
    /**
     * Determines if the current device is a mobile device based on the screen width.
     *
     * @return {boolean} Returns true if the screen width is less than or equal to 1024 pixels, otherwise false.
     */
    isOnMobile: (): boolean => {
        const screenWidthDevice = Math.max(document.documentElement.clientWidth, window.innerWidth || 0);
        if (screenWidthDevice <= 1024) {
            return true;
        }
        return false;
    },
    
    /**
     * Initializes the function.
     *
     * @return {void}
     */
    init: function() {
        var base = this;
        let resizeTimeout: number;

        function handleResize(): void {
            clearTimeout(resizeTimeout);
            resizeTimeout = window.setTimeout(() => {
                if (base.isOnMobile()) {
                    base.initToggleContributors();
                }
            }, 250);
        }
        window.addEventListener('resize', handleResize);

        var cookieData = CommonUtils.getCookie(this.subscriptionPopupClosedCookie);

        //No cookie found, show subscription popup
        if (!cookieData && document.querySelector(base.notification) !== null) {
            const divNotification = document.querySelector(base.notification) as HTMLDivElement;
            const showAfterValue = divNotification.dataset.showafter;

            if (showAfterValue !== undefined) {
                base.showPopupAfter = parseInt(showAfterValue, 10);
            }

            setTimeout(()=> {
                divNotification.classList.add('open');
                divNotification.focus();

                //Add GTM data layer
                window.dataLayer = window.dataLayer || [];
                window['dataLayer'].push({
                    'event': 'popupLoaded',
                    'popupId': 'Blog-subscription'
                });
            }, base.showPopupAfter * 1000);

        }

        base.registerEventHandler();

        if (base.isOnMobile()) {
            base.initToggleContributors();
        }
    },    
    
    /**
     * Handles the click event for the contributors list items in the accordion.
     *
     * @param {MouseEvent} event - The click event object.
     * @return {void} This function does not return anything.
     */
    handleClick: (event: MouseEvent) => {
        const contributorsListItem = document.querySelectorAll(".accordion-contributors-list .contributors-list-item");
        const contributorTitleItem = event.target as HTMLDivElement;

        if (!contributorTitleItem.classList.contains("open")) {
            contributorTitleItem.classList.add("open");
            contributorsListItem.forEach((item) => {
                (item as HTMLDivElement).style.display = "block";
            });
        } else {
            contributorTitleItem.classList.remove("open");
            contributorsListItem.forEach((item) => {
                (item as HTMLDivElement).style.display = "none";
            });
        }
    },

    /**
     * Initializes the toggle functionality for contributors list.
     */
    initToggleContributors: function() {
        const contributorsListTitle = document.querySelectorAll(".accordion-contributors-list .contributors-list-title");

        contributorsListTitle.forEach( (title) => {
            (title as HTMLDivElement).removeEventListener("click", this.handleClick);
            (title as HTMLDivElement).addEventListener("click", this.handleClick);
        });


    },
    
    /**
     * Registers event handlers for the close popup button and the CTA button.
     * Sets a cookie to track if the subscription popup has been closed.
     * Adds data to the GTM data layer for tracking popup events.
     *
     * @return {void} This function does not return anything.
     */
    registerEventHandler: function() {
        const self = this;

        const closePopupBtn = document.querySelector(self.closePopupIconSelector);
        const ctaBtn = document.querySelector(self.ctaBtnSelector);

        closePopupBtn?.addEventListener('click', function () {
            CommonUtils.setCookie(self.subscriptionPopupClosedCookie, "true", 90);

            // Add GTM data layer
            if (window['dataLayer']) {
                window['dataLayer'].push({
                    'event': 'popupClose',
                    'popupId': 'Blog-subscription'
                });
            }
        });

        ctaBtn?.addEventListener('click', function () {
            CommonUtils.setCookie(self.subscriptionPopupClosedCookie, "true", 540);

            // Add GTM data layer
            if (window['dataLayer']) {
                window['dataLayer'].push({
                    'event': 'popupClick',
                    'popupId': 'Blog-subscription'
                });
            }
        });

    }
}

BlogPostPage.init();

export default BlogPostPage;