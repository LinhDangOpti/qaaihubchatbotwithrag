interface TabsManagerHelpersConfigModel {
    tabsContainerSelector: string;
}

class TabsManagerHelpers {
    tabsContainers: NodeListOf<HTMLElement>;

    constructor({
        tabsContainerSelector
    }: TabsManagerHelpersConfigModel) {
        this.tabsContainers = document.querySelectorAll<HTMLElement>(tabsContainerSelector);
    }

    /**
     * Initializes the TabsManager instance.
     * 
     * This function initializes the TabsManager instance by calling the initTabs method.
     * @returns {void}
     */
    init() {
        this.initTabs();
    }

    /**
     * Initializes tabs within each tabs container element.
     *
     * This method iterates over all tabs container elements and sets up the tabs
     * and their corresponding content. It assigns a data-id to each tab and
     * content element, adds the 'selected' class to the first tab and its content
     * if none are already selected, and attaches click event listeners to each tab.
     * When a tab is clicked, it updates the 'selected' state of the tabs and their
     * content accordingly.
     *
     * @returns {void}
     */
    initTabs() {
        this.tabsContainers.forEach(tabsContainer => {
            const tabsEls = tabsContainer.querySelectorAll<HTMLElement>('.tabs .tab');
            const tabsCntEls = tabsContainer.querySelectorAll<HTMLElement>('.tabscontent > div');
            
            if (tabsEls.length) {
                for (let i = 0, maxL = tabsEls.length; i < maxL; i++) {
                    tabsEls[i].setAttribute('data-id', `${i}`);

                    if (i === 0 && !tabsContainer.querySelectorAll<HTMLElement>('.tabs .tab.selected').length) {
                        tabsEls[i].classList.add('selected');
                    }

                    tabsEls[i].addEventListener('click', (e) => {
                        const tabContainer = tabsEls[i].parentNode?.parentNode;
                        const selectedContents = tabContainer?.querySelector<HTMLElement>('.tabscontent > div.selected');
                        const selectedTab = tabContainer?.querySelector<HTMLElement>('.tabs .tab.selected');

                        if (selectedContents !== null) {
                            selectedContents?.classList.remove('selected');
                        }

                        if (selectedTab !== null) {
                            selectedTab?.classList.remove('selected');
                        }

                        tabsEls[i].classList.add('selected');

                        tabContainer?.querySelectorAll('.tabscontent > div')[parseInt(tabsEls[i].getAttribute('data-id') || '0')].classList.add('selected');
                    });
                }
            }

            if (tabsCntEls.length) {
                const selectedContents = tabsContainer.querySelector('.tabscontent > div.selected');

                if (selectedContents === null ) {
                    tabsCntEls[0].classList.add('selected');
                }

                for (let j = 0, maxCntL = tabsCntEls.length; j < maxCntL; j++) {
                    tabsCntEls[j].setAttribute('data-id', `${j}`);
                }
            }
        });
    }
}

export default TabsManagerHelpers;