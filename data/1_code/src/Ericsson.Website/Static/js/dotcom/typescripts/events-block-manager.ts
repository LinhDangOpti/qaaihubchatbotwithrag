import Handlebars from 'handlebars';
import BaseListingManager from './base-listing-manager';
import handlebarsTemplate from "@handlebars/event-block-item.hbs";
import { PAST_EVENT_API, UPCOMING_EVENT_API } from './helpers/apiEndpoints';

const EventBlockManager = {
    init() {
        const eventBlocks = document.querySelectorAll<HTMLElement>('.event-block');

        eventBlocks.forEach((eventBlock) => {
            const tabTitles = Array.from(eventBlock.querySelectorAll('.tab-title'));

            tabTitles.forEach((tabTitle) => {
                tabTitle.addEventListener('click', (event) => {
                    const currentTab = event.target as HTMLElement;
                    if (currentTab.dataset && currentTab.dataset.id) {
                        const currentTabId = +currentTab.dataset.id;
                        const isLoaded = currentTab.dataset.loaded === 'true';

                        if (currentTabId === 1 && !isLoaded) {
                            this.getPastEvents(eventBlock);
                            currentTab.dataset.loaded = 'true';
                        } else {
                            if (!isLoaded) {
                                this.getUpcomingEvents(eventBlock);
                                currentTab.dataset.loaded = 'true';
                            }
                        }
                    }
                });
            });

            this.getUpcomingEvents(eventBlock);
            this.getPastEvents(eventBlock);
            this.registerHandlebarsFormatDate();
        });
    },
    getUpcomingEvents: (eventBlock: HTMLElement) => {
        const upComingEventManager = new BaseListingManager();
        upComingEventManager.feedUrl = UPCOMING_EVENT_API;
        upComingEventManager.sectionPlaceHolder = eventBlock;
        upComingEventManager.itemsPlaceholderSelector = '.upcoming-events-data';
        upComingEventManager.compiledTemplate = handlebarsTemplate;
        upComingEventManager.canShowInfoText = true;

        //get upcoming events
        upComingEventManager.getPostData = function (element: HTMLElement) {
            const blockId = element.dataset.contentId;

            if (blockId)
                return {
                    lang: document.documentElement.lang,
                    blockId: blockId
                };
            else
                return undefined;
        };

        upComingEventManager.triggerAjax();
    },
    getPastEvents: (eventBlock: HTMLElement) => {
        const pastEventManager = new BaseListingManager();
        pastEventManager.feedUrl = PAST_EVENT_API;
        pastEventManager.sectionPlaceHolder = eventBlock;
        pastEventManager.itemsPlaceholderSelector = '.past-events-data';
        pastEventManager.compiledTemplate = handlebarsTemplate;
        pastEventManager.canShowInfoText = true;

        //get past events
        pastEventManager.getPostData = function (element: HTMLElement) {
            const blockId = element.dataset.contentId;

            if (blockId)
                return {
                    lang: document.documentElement.lang,
                    blockId: blockId
                };
            else
                return undefined;
        };

        pastEventManager.triggerAjax();
    },
    registerHandlebarsFormatDate: () => {
        Handlebars.registerHelper("formatDate", function (dateTime) {
            if (dateTime) {
                const months = ['Jan', 'Feb', 'Mar', 'Apr', 'May', 'Jun', 'Jul', 'Aug', 'Sep', 'Oct', 'Nov', 'Dec'];
                const dt = new Date(dateTime);
                const day = dt.getDate();
                const month = months[dt.getMonth()];
                const year = dt.getFullYear();

                return `${month} ${day}, ${year}`;
            }

            return dateTime;
        });
    }
};

export default EventBlockManager