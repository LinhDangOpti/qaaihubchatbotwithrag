import DataLayerService from "./helpers/dataLayerService";

interface MenuGtmMConfigModel {
    navToggleSelector: string;
    navigationSelector: string;
}

class MenuGtm {
    navToggle: NodeListOf<HTMLElement>;
    navigation: NodeListOf<HTMLElement>;
    breakpoint: number;

    constructor({
        navToggleSelector,
        navigationSelector
    }: MenuGtmMConfigModel) {
        this.navToggle = document.querySelectorAll<HTMLElement>(navToggleSelector);
        this.navigation = document.querySelectorAll<HTMLElement>(navigationSelector);

        // Mini content journey page has menu break point at 1360 pixel
        this.breakpoint = document.getElementsByClassName("mcj-page").length ? 1360 : 1152;
        
        if(!this.navToggle.length || !this.navigation.length) {
            return;
        }

        this.init();
    }

    /**
     * Initializes the menu-gtm module.
     */
    init() {
        this.setMenuItems();
    }

    /**
     * Initializes the menu items and sets up the GTM click events for the footer and header menus.
     */
    async setMenuItems() {
        this.initMenuItemLinks();

        // Hook up GTM click event for footer menu.
        this.initFooterClickEvent();

        this.initHeaderClickEvent();
    }

    /**
     * Initializes the menu item links and adds event listeners for click events.
     */
    initMenuItemLinks() {
        const menuItemLinks: HTMLElement[] = [];

        this.navigation.forEach(function (x) {
            const subs = x.querySelectorAll<HTMLElement>('a.menu-item-link');

            subs.forEach((sub) => {
                menuItemLinks.push(sub);
            });
        });

        menuItemLinks.forEach(async (lnk) => {
            lnk.addEventListener('click', (event) => {
                if (window.innerWidth >= this.breakpoint || event.offsetX > 0) { // break-point
                    this.menuItemTracking(event);
                }
            });
        });
    }

    /**
     * Initializes the click event for the footer links.
     */
    initFooterClickEvent() {
        document.querySelectorAll<HTMLAnchorElement>('.footer-container a').forEach(async (anchor) => {
            anchor.addEventListener('click', (event: MouseEvent) => {
                const elm = (event.currentTarget as HTMLAnchorElement || event.target as HTMLAnchorElement).closest("a");

                if(!elm) {
                    return;
                }

                // Check if footer econ was clicked.
                const econ = elm.classList.contains("icon-econ") || elm.classList.contains("icon-homepage");
                let menuClick: string | null | undefined = econ ? "Econ" : elm.dataset.menuClick;

                if (menuClick == null || menuClick === "") {
                    menuClick = elm.textContent;
                }

                if (menuClick != null && menuClick !== "") {
                    if (elm.target === '_blank' || event.ctrlKey || event.shiftKey || event.button === 1) {
                        DataLayerService.sendFooterEvent({
                            'footerClick': menuClick,
                        });
                    } else {
                        event.preventDefault();

                        DataLayerService.sendFooterEvent({
                            'footerClick': menuClick,
                        });

                        const anchor = document.createElement('a');
                        anchor.href = elm.href;
                        setTimeout(() => {
                            anchor.dispatchEvent(new MouseEvent('click', event));
                        }, 300);
                    }
                }
            });
        });
    }

    /**
     * Initializes the click event for the header items.
     */
    initHeaderClickEvent() {
        const topItems = document.querySelectorAll<HTMLElement>('.e-header .e-header-top-item');

        topItems.forEach(item => {
            item.addEventListener('click', event => {
                this.menuItemTracking(event);
            });
        });
    }

    /**
     * Handles the tracking of menu item clicks.
     * @param {MouseEvent} event - The mouse event object.
     */
    menuItemTracking(event: MouseEvent) {
        const elm = (event.currentTarget as HTMLElement || event.target as HTMLElement).closest<HTMLAnchorElement>("a");

        if(!elm) {
            return;
        }

        // Check if header econ was clicked
        const econ = elm.classList.contains("e-header__logo");
        const mainItem = econ ? null : this.getRegardedMainItem(elm);
        const menuClick = econ ? "Econ" : elm.dataset.menuClick;
        const menuItem = econ ? "Econ" : mainItem?.dataset.menuClick;

        if (elm?.target === '_blank' || event.ctrlKey || event.shiftKey || event.button === 1) {
            DataLayerService.sendMegaMenuEvent({
                'menuItem': menuItem,
                'menuClick': menuClick,
            });
        } else {
            event.preventDefault();

            DataLayerService.sendMegaMenuEvent({
                'menuItem': menuItem,
                'menuClick': menuClick,
            });

            const anchor = document.createElement('a');
            anchor.href = elm.href;
            setTimeout(() => {
                anchor.dispatchEvent(new MouseEvent('click', event));
            }, 300);
        }
    }

    /**
     * Retrieves the regarded main item based on the given element.
     * @param {HTMLElement} elm - The element to find the regarded main item for.
     * @returns {HTMLElement | null | undefined} - The regarded main item element, or null if not found.
     */
    getRegardedMainItem(elm: HTMLElement): HTMLElement | null | undefined {
        let liElm: HTMLElement | null = elm.parentElement;

        // the given node's parent is li.header__top-item then it is itself
        if (liElm?.tagName === 'LI' && liElm.classList.contains('e-header-top-item')) {
            return elm;
        }

        // traverse to get the closest li.header__top-item
        liElm = elm.closest('li.e-header-top-item');

        if (!liElm?.classList.contains('disregarded')) {
            // return the direct child which is e-header-top-item (a BUTTON or A)
            return liElm?.querySelector('.gtm-category-menu');
        }

        // main item is disregarded then get the main's sub's 1st e-sub-menu__link
        // non-TabularDesign always found associate ancestor ul.sub-menu__area
        if (liElm.dataset.tabular !== 'true') {
            return elm.closest('ul.sub-menu__area')?.querySelector('.e-sub-menu__link');
        }

        // If element is the second level in tabular with children & header top has disregard class, return the current element.
        if (elm.classList.contains("e-main-menu__link")) {
            return elm;
        } else {
            // If element is the second level in tabular without children & header top has disregard class, return current element.
            if (elm.parentElement?.classList.contains("tab-list__title"))
                return elm;
        }

        const tabularTabMenu = elm.closest(".e-main-menu__sub");
        let selectedTabTitle = tabularTabMenu?.querySelector<HTMLElement>("li.has--nested-menu.open--nested-menu");

        if (selectedTabTitle) {
            return selectedTabTitle.querySelector<HTMLElement>('.e-sub-menu__link');
        }

        // it is 3rd level item in TabularDesign (on desktop)
        const tabBody = elm.closest('div.tabular-body');
        selectedTabTitle = liElm.querySelector<HTMLElement>('li.e-sub-menu__item[data-tab="' + tabBody?.id + '"]');

        return selectedTabTitle?.querySelector<HTMLElement>('.menu-item-link');
    }
}

const menuGtm = new MenuGtm({
    navToggleSelector: '#eHeader-MenuToggle',
    navigationSelector: '.e-header',
});

export default MenuGtm;
export { menuGtm }
