export interface BaseListingManagerModel {
    feedUrl: string;
    sectionPlaceHolderSelector?: string;
    sectionPlaceHolder?: HTMLElement;
    itemsPlaceholderSelector: string;
    compiledTemplate: any;
    canShowInfoText: boolean;
    langMeta: string;
    preLoaderDivSelector: string;
    titleSelector: string;
    uiPath: string;
    fetchData: (template: any) => void;
    getPostData: (element: HTMLElement) => any;
    triggerAjax: () => void;
    getJSONed: (contentArea: HTMLElement, data: any, template: any) => void;
    getJSONFailed: (contentArea: HTMLElement) => void;
    renderDataCompleted?: () => void;
}

function BaseListingManager(this: BaseListingManagerModel) {
    this.langMeta = "html";
    this.preLoaderDivSelector = '.preloader';
    this.titleSelector = '.title, .content-title';
    this.uiPath = window["uibasepath"];
    this.canShowInfoText = false;

    /**
     * Fetches data from the server and updates the DOM with the received data.
     *
     * @param {any} template - The template to use for rendering the received data.
     * @return {void} This function does not return anything.
     */
    this.fetchData = function (template) {
        let elements: HTMLElement[] = [];

        if(this.sectionPlaceHolder) {
            elements.push(this.sectionPlaceHolder);
        } else if(this.sectionPlaceHolderSelector) {
            elements.push(...Array.from(document.querySelectorAll<HTMLElement>(this.sectionPlaceHolderSelector)));
        }

        elements.forEach((contentArea) => {
            const postData = this.getPostData(contentArea);

            if (postData) {
                const param = new URLSearchParams(postData);
                fetch(`${this.feedUrl}?${param.toString()}`, {
                    method: 'GET',
                    headers: {
                        'Content-Type': 'application/json',
                        'Accept': 'application/json'
                    }
                })
                    .then(res => res.json())
                    .then(data => {
                        this.getJSONed(contentArea, data, template);
                    })
                    .catch((e) => {
                        console.log('Error' + e);
                        this.getJSONFailed(contentArea);
                    });
            }
        });
    };

    /**
     * Triggers an AJAX request to fetch data and update the DOM with the received data.
     *
     * @return {void} This function does not return anything.
     */
    this.triggerAjax = function () {
        const compiledTemplate = this.compiledTemplate;

        this.fetchData(compiledTemplate);
    };

    /**
     * Updates the content area with the received data and template.
     *
     * @param {HTMLElement} contentArea - The content area to update.
     * @param {any} data - The data to update the content area with.
     * @param {Function} template - The template to use for rendering the data.
     * @return {void}
     */
    this.getJSONed = function (contentArea, data, template) {
        const itemsPlaceholder = contentArea.querySelectorAll<HTMLElement>(this.itemsPlaceholderSelector);

        // Clear all data in the placeholder
        itemsPlaceholder.forEach(item => {
            item.innerHTML = '';
        })

        // Append new data
        if (data.Result) {
            itemsPlaceholder.forEach(item => {
                item.innerHTML = template(data);
            });
            window.debounceInitAiWatermarkIcon?.apply(window)
            // Show title if there are records
            if (data.Data.length > 0) {
                const titles = contentArea.querySelectorAll(this.titleSelector);

                titles.forEach(title => {
                    title.classList.remove('hidden');
                });
            } else if (this.canShowInfoText) {
                showInfoText(itemsPlaceholder); // Show info text
            }
        }

        // Hide preloader div
        const preloaderDiv = contentArea.querySelectorAll(this.preLoaderDivSelector);

        preloaderDiv.forEach(preloader => {
            preloader.classList.add('hidden');
        });

        // raise event completed
        if (typeof this.renderDataCompleted === "function") {
            this.renderDataCompleted();
        }
    };

    /**
     * A function that shows info text in the itemsPlaceholder.
     *
     * @param {NodeListOf<HTMLElement>} itemsPlaceholder - The list of HTML elements where the info text will be displayed.
     * @return {void} This function does not return anything.
     */
    function showInfoText(itemsPlaceholder: NodeListOf<HTMLElement>) {
        itemsPlaceholder.forEach(item => {
            if (window.localization && window.localization.infoText) {
                const infoText = document.createElement("p");

                infoText.append(window.localization.infoText);
                item.append(infoText);
            }
        });
    }

    /**
     * Handles the scenario when JSON data fetching fails.
     *
     * @param {HTMLElement} contentArea - The content area that was being updated with JSON data.
     * @return {void} This function does not return anything.
     */
    this.getJSONFailed = function (contentArea) {
        const itemsPlaceholder = contentArea.querySelectorAll<HTMLElement>(this.itemsPlaceholderSelector);

        // Show info text
        if (this.canShowInfoText) {
            showInfoText(itemsPlaceholder);
        }

        // Hide preloader div
        const preloaderDiv = contentArea.querySelectorAll<HTMLElement>(this.preLoaderDivSelector);

        preloaderDiv.forEach(preloader => {
            preloader.classList.add('hidden');
        });
    };
}

export default BaseListingManager;