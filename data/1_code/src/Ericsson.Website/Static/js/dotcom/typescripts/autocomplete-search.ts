import { AUTOCOMPLETE_SEARCH_API } from "./helpers/apiEndpoints";
import DataLayerService from "./helpers/dataLayerService";

type ItemType = {
  url?: string;
  id?: string;
  heading?: string;
};

export interface AutocompleteSearchConfigModel {
  parentSelector: string,
  searchSelector: string,
  searchResultsSelector: string,
  searchSuggestionsSelector: string,
  searchResetSelector: string,
  loadingSelector: string,
  overlaySelector: string
}

/**
 * AutocompleteSearch class.
 * 
 * This class is responsible for handling autocomplete search functionality.
 */
class AutocompleteSearch {
  parent: HTMLElement | null;
  search?: HTMLInputElement | null;
  searchResults?: HTMLElement | null;
  searchSuggestions?: HTMLElement | null;
  searchReset?: HTMLButtonElement | null;
  loading?: HTMLElement | null;
  overlay?: HTMLElement | null;
  timeoutId?: ReturnType<typeof setTimeout> | null;
  controller?: AbortController | null;
  oldValue?: string;
  hasResults: boolean | undefined;
  loadedEventIsSentToGtm: boolean | undefined;

  constructor(
    {
      parentSelector,
      searchSelector,
      searchResultsSelector,
      searchSuggestionsSelector,
      searchResetSelector,
      loadingSelector,
      overlaySelector
    }
  ) {
    this.parent = document.querySelector(parentSelector);

    if (!this.parent) return;

    this.search = this.parent.querySelector<HTMLInputElement>(searchSelector);
    this.searchResults = this.parent.querySelector<HTMLElement>(
      searchResultsSelector
    );
    this.searchSuggestions = this.parent.querySelector<HTMLElement>(
      searchSuggestionsSelector
    );
    this.searchReset =
      this.parent.querySelector<HTMLButtonElement>(searchResetSelector);
    this.loading = this.parent.querySelector<HTMLElement>(loadingSelector);
    this.overlay = this.parent.querySelector<HTMLElement>(overlaySelector);

    this.timeoutId = null;
    this.controller = null;
    this.oldValue = "";
    this.init();
  }

  /**
   * Initializes the event listeners for the components.
   * This method is responsible for setting up the necessary event listeners for 
   * the search input, search results, reset button, parent element, and the document itself.
   * 
   * - The search input field has two event listeners:
   *    - An "input" event listener that calls the `this.handleTimeoutInput(event)` method,
   *      which is expected to handle the input event with a timeout.
   *    - A "keyup" event listener that triggers `this.handleKeyup(event)`, 
   *      which should provide the necessary actions for the keyup event.
   * - The parent element has a "click" event listener that triggers the `this.handleClickIn(event)` method,
   *   which handles clicks inside the parent element. This listener will be set up only 
   *   if the parent element exists (`this.parent` is not `null`).
   * - The reset button has a "click" event listener that calls the `this.handleReset(event)` method,
   *   which is expected to perform the necessary tasks to reset the relevant fields or components.
   * - The document has a "click" event listener that invokes `this.handleClickOut()`,
   *   which should handle all clicks outside of the parent element.
   * 
   * Do note that all handlers need to be defined separately.
   * These handlers are not created in this `init` method.
   */
  init() {
    if (this.search && this.searchResults && this.searchReset) {
      this.search.addEventListener("input", (event) =>
        this.handleTimeoutInput(event)
      );
      this.search.addEventListener("keyup", (event) => this.handleKeyup(event));
      this.parent?.addEventListener("click", (event) =>
        this.handleClickIn(event)
      );
      this.searchReset.addEventListener("click", (event) =>
        this.handleReset(event)
      );
      document.addEventListener("click", () => this.handleClickOut());
    }
  }

  /**
   * Handles the reset event triggered in the application. 
   * Stops the propagation of the event to avoid unwanted side effects.
   * If a search is in progress, it is cleared and the focus is set back to the search input.
   * Then it calls the empty function to clear the results or reset the application state.
   * @param {Event} event - The event that is triggering the reset.
   */
  handleReset(event: Event) {
    event.stopPropagation();
    if (this.search) {
      this.search.value = "";
      this.search.focus();
    }
    this.empty();
  }

  /**
   * Handles the click event which occurs within the parent element of the application. 
   * Stops the propagation of the click event to prevent any undesired side effects. 
   * It then selects the '.autocomplete-search__item' element within the parent.
   * If the item is found, it ensures that the searchSuggestions box is displayed by removing 'display' property.
   *
   * @param {Event} event - The event that is triggering the click within the parent element.
   */
  handleClickIn(event: Event) {
    event.stopPropagation();
    const item = this.parent?.querySelector(".autocomplete-search__item");
    if (item) {
      this.searchSuggestions?.style.setProperty("display", "block");
    }
  }

  /**
   * Handles the click events outside of the parent element. 
   * Resets the 'loadedEventIsSentToGtm' flag to false indicating that no loaded event is sent.
   * Additionally, it ensures that the searchSuggestions box is not displayed a 'click out' occurs, by removing the 'display' property.
   */
  handleClickOut() {
    this.loadedEventIsSentToGtm = false;
    this.searchSuggestions?.style.removeProperty("display");
  }

  /**
   * Cancels any previous requests that might be in progress.
   * If a timeout has been set previously, it gets cleared to prevent it from executing.
   * Also, if a controller exists and its signal has not yet been aborted, it aborts the signal, thereby cancelling the fetch request.
   */
  cancelOldRequest() {
    if (this.timeoutId) {
      clearTimeout(this.timeoutId);
    }
    if (this.controller && !this.controller.signal.aborted) {
      this.controller.abort();
    }
  }

  /**
  * Responds to input events, but with a delay (debounce) to reduce the number of event handling.
  * It normalizes and checks the current value of the field. If nothing has really changed, the function ends execution.
  * Otherwise, it cancels the previous request (if any), clears the suggestion box if the query is too short, 
  * or after a delay (default to 750ms) starts handling the new input.
  *
  * @param {Event} event - The event object containing details about the event.
  */
  handleTimeoutInput(event: Event) {
    // Getting target element from the event as HTMLInputElement
    const target = event.target as HTMLInputElement;

    // Trimming the target input value
    const currentValue = target.value.trim();

    // If the previous and current value are the same, return nothing
    if (this.oldValue === currentValue) {
      return;
    }

    // Set the old value as the current value
    this.oldValue = currentValue;
    
    // Cancel previous request (if any)
    this.cancelOldRequest();

    // If no input or only a single character input, call empty function and return nothing
    if (!currentValue || currentValue.length < 2) {
      this.empty();
      return;
    }
    
    // Show loading spinner
    this.showLoading();

    // After a delay, handle the new input
    this.timeoutId = setTimeout(() => {
      this.handleInput(target);
    }, 750);
  }

  /**
   * Displays loading, overlay, and searchSuggestions elements if they exist.
   */
  showLoading() {
    this.loading && (this.loading.style.display = "block");
    this.overlay && (this.overlay.style.display = "block");
    this.searchSuggestions && (this.searchSuggestions.style.display = "block");
  }

  /**
   * Handles 'keyup' event. If the key pressed is 'Enter', 
   * it prevents the default action and calls the 'handleTimeoutInput' method.
   *
   * @param {KeyboardEvent} event - The KeyboardEvent instance associated with the 'keyup' event.
   */
  handleKeyup(event: KeyboardEvent) {
    if (event.code === "Enter") {
      event.preventDefault();
      this.handleTimeoutInput(event);
    }
  }

  /**
 * This method handles the input event for the search input field. It fetches search results from the API,
 * generates HTML for the results, and inserts them into the search results element.
 *
 * @param {HTMLInputElement} target - The input element that triggered the event.
 * @returns {Promise<void>} A Promise that resolves when the input handling is complete. It does not return any value.
 * @throws Will throw an error if the fetch request fails for any reason other than being manually aborted.
 */
  async handleInput(target: HTMLInputElement) {
    // Get the input value and related data attributes
    const value = target.value.trim();
    const blockId = target.dataset.blockid;
    const language = target.dataset.language;
    const notFoundText = target.dataset.notfoundtext;

    // If the input is empty, clear the search results and exit
    if (!value) {
      this.empty();
      return;
    }

    // Show the reset button
    this.searchReset?.style.setProperty("visibility", "visible");

    // Create a new AbortController for the upcoming fetch request
    this.controller = new AbortController();

    // Construct the URL for the search API
    const fetchUrl = `${AUTOCOMPLETE_SEARCH_API}?searchText=${value}&blockId=${blockId}&language=${language}`;
    try {
      // Make the fetch request
      const response = await fetch(fetchUrl, {
        method: "GET",
        signal: this.controller?.signal, // Pass the AbortSignal to the fetch request
      });

      // Parse the response as JSON
      const json = await response.json();

      // If the response is empty, clear the search results and exit
      if (!json) {
        this.empty();
        return;
      }

      // Extract the relevant data from the response
      let { isSuccess, errorMessage, data } = json;

      // If the request was not successful, throw an error
      if (!isSuccess) {
        throw new Error(errorMessage ?? "");
      }

      // Check if there are any search results
      this.hasResults = data && data.length;

      // If there are no results, show a "not found" message
      if (!this.hasResults) {
        data = [
          {
            heading: notFoundText,
          },
        ];
      }

      // Generate the HTML for the search results
      const html = this.createItems(data) ?? "";

      // If there is any HTML, insert it into the search results element
      if (html) {
        this.searchResults!.innerHTML = html;
      } else {
        // Otherwise, show the search suggestions
        this.searchSuggestions?.style.removeProperty("display");
      }

      // Trigger the GTM "loaded link" event
      this.triggerGtmLoadedLink();

      // Hide the loading spinner and overlay
      this.loading?.removeAttribute("style");
      this.overlay?.removeAttribute("style");

      // Initialize the GTM click event
      this.initEventForGtmClick();
    } catch (error) {
      // If the fetch request was manually aborted, do nothing
      if (error instanceof Error && error.name === "AbortError") {
        return;
      }

      // Otherwise, clear the search results and log the error
      this.empty();
      console.error(error);
    }
  }

  /**
   * This method is used to reset the search functionality. It removes the styles applied to various elements during the search process,
   * clears the search results, and resets the `hasResults` flag.
   * 
   * @method empty
   * @returns {void}
   */
  empty(): void {
    // Remove the style attribute from the reset button, if it exists
    this.searchReset?.removeAttribute("style");

    // Remove the style attribute from the loading spinner, if it exists
    this.loading?.removeAttribute("style");

    // Remove the style attribute from the overlay, if it exists
    this.overlay?.removeAttribute("style");

    // Remove the style attribute from the search suggestions, if they exist
    this.searchSuggestions?.removeAttribute("style");

    // Clear the inner HTML of the search results element
    this.searchResults!.innerHTML = "";

    // Reset the flag indicating whether there are any search results
    this.hasResults = false;
  }

  /**
   * This method is used to create HTML items for the search results. It iterates over the data array,
   * destructure each item to get the url and heading, and then constructs an HTML string based on whether a url is present.
   * If a url is present, it creates an anchor tag with the url and heading. If not, it creates a div tag with the heading.
   * 
   * @method createItems
   * @param {ItemType[]} data - An array of items to be converted into HTML.
   * @returns {string} The constructed HTML string.
   */
  createItems(data: ItemType[]): string {
    let html = "";
    data = Object.values(data);

    for (const item of data) {
      const { url = "", heading } = item;

      if (url) {
        html += `<a href="${url}" class="autocomplete-search__item" tabindex="-1">${heading}</a>`;
      } else {
        html += `<div class="autocomplete-search__item" tabindex="-1">${heading}</div>`;
      }
    }

    return html;
  }

  /**
   * This method is used to trigger the "linkLoaded" event to Google Tag Manager (GTM).
   * It first checks if there are any search results and if the event has already been sent to GTM.
   * If either condition is not met, it returns without doing anything.
   * Otherwise, it attempts to push the event to GTM and updates the `loadedEventIsSentToGtm` flag based on whether the push was successful.
   * 
   * @method triggerGtmLoadedLink
   * @returns {void}
   */
  triggerGtmLoadedLink(): void {
    if (!this.hasResults || this.loadedEventIsSentToGtm) {
      return;
    }

    const pushOk = DataLayerService.sendLinkLoaded();

    this.loadedEventIsSentToGtm = pushOk;
  }

  /**
   * This method is used to initialize the "resultClicked" event for Google Tag Manager (GTM).
   * It first checks if there are any search results. If not, it returns without doing anything.
   * Otherwise, it selects all the search result items and adds a click event listener to each item.
   * The event listener prevents the default click action and triggers the "resultClicked" event to GTM.
   * 
   * @method initEventForGtmClick
   * @returns {void}
   */
  initEventForGtmClick(): void {
    if (!this.hasResults) {
      return;
    }

    const items = Array.from(
      this.searchResults!.querySelectorAll(".autocomplete-search__item")
    );

    items.forEach((item) => {
      item.addEventListener("click", (e: Event) => {
        e.preventDefault();
        this.triggerGtmResultClicked(e as MouseEvent);
      });
    });
  }

  /**
   * This method is used to handle the click event on a search result item.
   * It first attempts to push the "clickedResult" event to Google Tag Manager (GTM) with the search value and clicked item's text.
   * If the push is successful, it retrieves the "href" attribute from the clicked item.
   * If a "href" attribute is present, it navigates to the URL specified in the attribute.
   * 
   * @method triggerGtmResultClicked
   * @param {MouseEvent} e - The click event.
   * @returns {void}
   */
  triggerGtmResultClicked(e: MouseEvent): void {
    const itemElement = e.target as HTMLElement;

    DataLayerService.sendClickedResult({
      event: "clickedResult",
      resultQuery: this.search!.value,
      resultClick: itemElement.innerText,
    });
    
    const url = itemElement.getAttribute("href");
    if (url) {
      window.location.href = url;
    }
  }
}

const autocompleteSearch = new AutocompleteSearch(
  
  {
    parentSelector: ".autocomplete-search",
    searchSelector: "#autocomplete-search__input",
    searchResultsSelector: ".autocomplete-search__results",
    searchSuggestionsSelector: ".autocomplete-search__suggestions",
    searchResetSelector: ".autocomplete-search__reset",
    loadingSelector: ".loading",
    overlaySelector: ".autocomplete-search__overlay",
  }
);

export default autocompleteSearch;
export {AutocompleteSearch};
