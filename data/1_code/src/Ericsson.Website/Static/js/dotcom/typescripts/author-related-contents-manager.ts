import { AUTHOR_RELATED_CONTENTS_PAGES_API } from "./helpers/apiEndpoints";
import handlebarsTemplate from "@handlebars/blogpost-inauthor.hbs";

// Define a type alias for handlebars template
type HandlebarsTemplateType = typeof handlebarsTemplate;

// Define an interface for Ajax response model
interface ResponseModel {
    Result?: boolean;
    Total: number;
}

/**
 * Represents a class for managing author-related content.
 */
class AuthorRelatedContentManager {
    preLoaderDivSelector: string;
    sectionPlaceHolderSelector: string;
    sectionPlaceHolderElement?: HTMLElement | null;
    itemsPlaceholderSelector: string;
    compiledTemplate: HandlebarsTemplateType;
    seeAllButtonSelector: string;
    apiUrl: string;

    /**
     * Creates an instance of AuthorRelatedContentManager.
     * @param {HandlebarsTemplateType} template - The handlebars template.
     * @param {string} apiUrl - The API URL.
     * @param {Object} selectors - The CSS selectors.
     * @param {string} selectors.preLoader - The preloader selector.
     * @param {string} selectors.section - The section placeholder selector.
     * @param {string} selectors.items - The items placeholder selector.
     * @param {string} selectors.seeAllButton - The see all button selector.
     */
    constructor(template: HandlebarsTemplateType, apiUrl: string, selectors: { preLoader: string, section: string, items: string, seeAllButton: string }) {
        this.preLoaderDivSelector = selectors.preLoader;
        this.sectionPlaceHolderSelector = selectors.section;
        this.itemsPlaceholderSelector = selectors.items;
        this.compiledTemplate = template;
        this.seeAllButtonSelector = selectors.seeAllButton;
        this.sectionPlaceHolderElement = document.querySelector(this.sectionPlaceHolderSelector);
        this.apiUrl = apiUrl;

        this.init();
    }

    /**
     * Initializes the AuthorRelatedContentManager.
     * @returns {void}
     */
    init(): void {
        this.sectionPlaceHolderElement = document.querySelector(this.sectionPlaceHolderSelector);
         if(this.sectionPlaceHolderElement) {
           this.triggerAjax();
         }
     }

     /**
     * Triggers the AJAX request.
     * @returns {void}
     */
    triggerAjax(): void {
        const authorId = this.sectionPlaceHolderElement?.dataset.authorid;

        if(!authorId) {
            return;
        }

        const lang = document.documentElement.lang;
        const url = new URL(this.apiUrl, window.location.origin);
        url.searchParams.append("lang", lang);
        url.searchParams.append("authorId", authorId);

        const ajaxOptions = {
            url: url.toString(),
            method: "GET",
            headers: {
                "Content-Type": "application/json"
            }
        };

        fetch(ajaxOptions.url, ajaxOptions)
            .then((response: Response) => response.json())
            .then((response: ResponseModel) => this.handleResponse(response))
            .catch((error: Error) => {
                console.log('Error' + error);
                this.handleError();
            });
    }

    /**
     * Handles the AJAX response.
     * @param {ResponseModel} response - The AJAX response.
     * @returns {void}
     */
    handleResponse(response: ResponseModel): void {
        if (response.Result) {
            const content = this.compiledTemplate(response);

            const placeholder = this.sectionPlaceHolderElement?.querySelector(this.itemsPlaceholderSelector);
            if (placeholder) {
                placeholder.innerHTML = content;
            }

            window.debounceInitAiWatermarkIcon?.apply(window)
            this.displaySeeAllButton(response);
            this.displayReadingTitle();
            this.hidePreloader();
        }
    }

    /**
     * Displays the "See All" button if the total is greater than 6.
     * @param {ResponseModel} response - The AJAX response.
     * @returns {void}
     */
    displaySeeAllButton(response: ResponseModel): void {
        if (response.Total > 6) {
            const seeAllButton = document.querySelector(this.seeAllButtonSelector);
            if (seeAllButton) {
                seeAllButton.classList.remove('hidden');
            }
        }
    }

     /**
   * Displays the reading title.
    * @returns {void}
    */
    displayReadingTitle(): void {
        const readingTitle = this.sectionPlaceHolderElement?.querySelector('.content-title');
        if (readingTitle) {
            readingTitle.classList.remove('hidden');
        }
    }

    /**
     * Hides the preloader.
     * @returns {void}
     */
    hidePreloader(): void {
        const preloaderDiv = this.sectionPlaceHolderElement?.querySelector(this.preLoaderDivSelector);
        if (preloaderDiv) {
            preloaderDiv.classList.add("hidden");
        }
    }

    /**
     * Handles the error.
     * @returns {void}
     */
    handleError(): void {
        // Hide preloader div
        this.hidePreloader();
    }
}

/**
 * The author-related content manager.
 * @type {AuthorRelatedContentManager}
 */
const _authorRelatedContentManager = new AuthorRelatedContentManager(
    handlebarsTemplate,
    AUTHOR_RELATED_CONTENTS_PAGES_API,
    {
        preLoader: '.preloader',
        section: '.author-related-blogs',
        items: '.content-list',
        seeAllButton: '#seeAllBtn'
    }
);
export default _authorRelatedContentManager;
