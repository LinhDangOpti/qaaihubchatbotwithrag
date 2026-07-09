import DataLayerService from "./helpers/dataLayerService";
import { scrollDelay } from "./helpers/scroll-delay";

interface MiniContentJourneyConfigModel {
    navItemAnchorSelector: string;
    sidebarToggleSelector: string;
    contactButtonSelector: string;
    nextButtonSelector: string;
    sectionMenuSelector: string;
}

class MiniContentJourney {
    navItemAnchor: NodeListOf<HTMLElement>;
    sidebarToggle: NodeListOf<HTMLElement>;
    contactButton: NodeListOf<HTMLElement>;
    nextButton: NodeListOf<HTMLElement>;
    sectionMenu: NodeListOf<HTMLElement>;

    constructor({
        navItemAnchorSelector,
        sidebarToggleSelector,
        contactButtonSelector,
        nextButtonSelector,
        sectionMenuSelector
    }: MiniContentJourneyConfigModel) {
        this.navItemAnchor = document.querySelectorAll<HTMLElement>(navItemAnchorSelector);
        this.sidebarToggle = document.querySelectorAll<HTMLElement>(sidebarToggleSelector);
        this.contactButton = document.querySelectorAll<HTMLElement>(contactButtonSelector);
        this.nextButton = document.querySelectorAll<HTMLElement>(nextButtonSelector);
        this.sectionMenu = document.querySelectorAll<HTMLElement>(sectionMenuSelector);

        this.init();
    }

    /**
     * Initializes the component by calling the necessary methods to set up the journey,
     * add event listeners for sidebar toggle, contact button, and next button, and
     * send data layer information.
     */
    init() {
        this.initJourney();
        this.addSidebarToggleEvent();
        this.addContactButtonEvent();
        this.addNextButtonEvent();
        this.sendDataLayer();
    }

    /**
     * Sends data layer information for the mini content journey.
     *
     * This function uses the `DataLayerService` to send an event with the following
     * properties:
     * - `contentPage`: The current page URL.
     * - `contentTopic`: The topic of the content.
     * - `currentSection`: The current section of the content.
     * - `parentPage`: The URL of the parent page.
     */
    sendDataLayer() {
        DataLayerService.sendMiniContentEvent({
            'contentPage': window.location.pathname,
            'contentTopic': window.contentTopic,
            'currentSection': window.currentSection,
            'parentPage': window.targetUrl
        });
    }

    /**
     * Adds an event listener to the sidebar toggle elements to toggle the active class and update the title attribute.
     *
     * @return {void}
     */
    addSidebarToggleEvent() {
        this.sidebarToggle.forEach(item => {
            item.addEventListener("click", (e) => {
                e.preventDefault();

                const wrapper = item.closest('.mcj-page__sbar');

                wrapper?.classList.toggle('active');

                if (wrapper?.classList.contains('active')) {
                    item.setAttribute('title', 'Close');
                } else {
                    item.setAttribute('title', 'Open menu');
                }
            });
        });
    }

    /**
     * Adds an event listener to each contact button and handles the click event.
     * Prevents the default behavior of the event and sends a data layer event
     * using the DataLayerService.
     *
     * @return {void}
     */
    addContactButtonEvent() {
        this.contactButton.forEach(item => {
            item.addEventListener("click", (evt) => {
                evt.preventDefault();

                const href = item.getAttribute("href");

                DataLayerService.sendMiniContactEvent({
                    'contentPage': window.location.pathname,
                    'contentTopic': window.contentTopic,
                    'currentSection': window.currentSection,
                    'parentPage': window.targetUrl,
                    'eventCallback': function () {
                        window.location.href = href || "";
                    }
                });
            });
        });
    }

    /**
     * Adds an event listener to each next button and handles the click event.
     * Prevents the default behavior of the event and sends a data layer event
     * using the DataLayerService.
     *
     * @return {void}
     */
    addNextButtonEvent() {
        this.nextButton.forEach(item => {
            item.addEventListener('click', (evt) => {
                evt.preventDefault();

                const href = item.getAttribute("href");

                DataLayerService.sendMiniNextEvent({
                    'contentPage': window.location.pathname,
                    'contentTopic': window.contentTopic,
                    'currentSection': window.currentSection,
                    'parentPage': window.targetUrl,
                    'eventCallback': function () {
                        window.location.href = href || "";
                    }
                });
            });
        });
    }

    /**
     * Initializes the journey if the window.journey hash is present.
     *
     * @return {void} 
     */
    initJourney() {
        if(window.journey && window.journey.hash) {
            this.addNavItemAnchorEvent();
            this.processJourney();
        }
    }

    /**
     * Adds an event listener to each navigation item anchor to prevent default click behavior.
     *
     * @return {void}
     */
    addNavItemAnchorEvent() {
        this.navItemAnchor.forEach(item => {
            item.addEventListener('click', (e) => {
                e.preventDefault();
            });
        });
    }

    /**
     * Processes the journey by iterating over the sectionMenu array and scrolling to each item.
     * If the window.journey object exists and has the sectionLoaded property, it immediately calls the scrollDelay function.
     * Otherwise, it adds an event listener to the document for the 'SECTIONMENU_LOADED' event and calls the scrollDelay function when the event is triggered.
     * If the sectionMenu array is empty, it calls the scrollDelay function without any parameters.
     *
     * @return {void} This function does not return anything.
     */
    processJourney() {
        this.sectionMenu.forEach(item => {
            if (window.journey && window.journey.sectionLoaded) {
                scrollDelay(item);
            } else {
                document.addEventListener('SECTIONMENU_LOADED', () => {
                    scrollDelay(item);
                });
            }
        });

        if(!this.sectionMenu.length) {
            scrollDelay();
        }
    }
}

const miniContentJourney = new MiniContentJourney({
    navItemAnchorSelector: ".mcj-content-nav__item.active a",
    sidebarToggleSelector: ".mcj-sidebar-xs-toggle",
    contactButtonSelector: ".mcj-sidebar__contact .btn",
    nextButtonSelector: ".mcj-next__btn",
    sectionMenuSelector: ".section-menu",
});

export default MiniContentJourney;
export { miniContentJourney };
