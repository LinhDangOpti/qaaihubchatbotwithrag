const TabList = {
    focus: null,
    scripts: [],

    toggleTabs(tabTitle) {
        const tabId = tabTitle.dataset.tab;
        let tabBody;
        const container = tabTitle.closest('.tabs');

        if(container) {
            const parentELem = container.parentElement ;

            parentELem && ( tabBody = parentELem.querySelector(`.${tabId}`) );
        }

        if(!tabBody) {
            tabBody = document.getElementById(tabId);
        }

        if (tabId) {
            this.clearSiblings(tabBody);
            this.clearSiblings(tabTitle);
            tabBody.classList.add("selected");
            tabTitle.classList.add("selected");
        }
    },

    addKeyboardNavigation(a) {
        a.tabIndex = 0;
        this.addEventListeners(a, "keydown", (event) => {
            if (event.keyCode === 32 && this.focus) {
                event.stopPropagation();
                event.preventDefault();

                // don't need expand to element don't has children
                const tabTitle = a.classList.contains('tab-title') ? a : a.closest('.tab-title');
                
                if(tabTitle && tabTitle.closest('.header__menu') && !tabTitle.classList.contains('has-children')) {
                    return;
                }

                this.toggleTabs(this.focus);
            }
        });
    },

    addEventListeners(element, action, callback) {
        element.addEventListener(action, callback, false);
        this.scripts.push({ action, element, callback });
    },

    clearSiblings(elem) {
        let sibling = elem.parentNode.firstChild;
        while (sibling) {
            if (sibling.nodeType === 1 && sibling !== elem) {
                sibling.classList.remove("selected");
            }
            sibling = sibling.nextSibling;
        }
    },

    init() {
        const tabTitles = Array.from(document.getElementsByClassName("tab-title"));
        tabTitles.forEach((tabTitle) => {
            const a = tabTitle.children[0];
            this.addEventListeners(tabTitle, "click", (event) => {
                const headerMenu = tabTitle.closest('.header__menu');

                // don't need expand to element don't has children
                if(headerMenu && !tabTitle.classList.contains('has-children')) {
                    return;
                }

                event.preventDefault();
                event.stopPropagation();
                const accountMenu = document.querySelector(".account-menu");
                if (accountMenu) {
                    Array.from(accountMenu.getElementsByClassName("header__top-item")).forEach((item) => {
                        if (item.classList.contains('header__top-item--open')) {
                            item.classList.remove('header__top-item--open');
                        }
                    });
                }
                this.toggleTabs(tabTitle);
            });
            this.addEventListeners(tabTitle, "keydown", (event) => {
                if (event.key === 'Enter') {
                    event.preventDefault();
                    tabTitle.click();
                }
            });
            a &&
                this.addEventListeners(a, "focus", () => {
                    this.focus = tabTitle;
                });
            a && this.addKeyboardNavigation(a);

            if (!a) {
                this.addEventListeners(tabTitle, "focus", () => {
                    this.focus = tabTitle;
                });
                this.addKeyboardNavigation(tabTitle);
            }
        });
    },

    destroy() {
        this.scripts.forEach(({ action, element, callback }) => {
            element.removeEventListener(action, callback);
        });
    },
};

export default TabList;