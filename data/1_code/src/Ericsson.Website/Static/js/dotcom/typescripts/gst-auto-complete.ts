import { globalizationUtil } from "./globalization-util";
import { GST_AUTO_COMPLETE_API } from "./helpers/apiEndpoints";

interface GstAutoCompleteConfigModel {
  feedUrl: string;
  outerSelector: string;
  itemsPlaceholderSelector: string;
  searchTextSelector: string;
}

declare global {
  interface HTMLElement {
    itemIndex: number;
    originalText: string;
  }
}

interface ResponseModel {
  AutocompleteResult: {
    QueryString: string;
    Suggestions: Array<{ label: string }>;
  };
}

class GstAutoComplete {
  feedUrl: string;
  outerSelector: string;
  itemsPlaceholderSelector: string;
  searchTextSelector: string;

  constructor({
    feedUrl,
    outerSelector,
    itemsPlaceholderSelector,
    searchTextSelector,
  }: GstAutoCompleteConfigModel) {
    this.feedUrl = feedUrl;
    this.outerSelector = outerSelector;
    this.itemsPlaceholderSelector = itemsPlaceholderSelector;
    this.searchTextSelector = searchTextSelector;

    this.init();
  }

  /**
   * Initializes the GstAutoComplete instance by registering event listeners.
   */
  init() {
    this.registerListeners();
  }

  /**
   * Fetches data from the feed URL.
   * @param {HTMLElement} outerElement - The outer HTML element.
   * @param {HTMLInputElement} searchField - The search input field.
   * @returns {Promise<any>} The fetched data.
   */
  async fetchData(outerElement: HTMLElement, searchField: HTMLInputElement) {
    const data = searchField.value;

    const response = await fetch(
      `${this.feedUrl
      }?query=${data}&userMarketId=${globalizationUtil.getUserMarket()}`
    );

    return await response.json();
  }

  /**
   * Renders the fetched data into the HTML.
   * @param {ResponseModel} data - The fetched data.
   * @param {HTMLElement} outerElement - The outer HTML element.
   * @param {HTMLInputElement} searchField - The search input field.
   */
  renderData(
    data: ResponseModel,
    outerElement: HTMLElement,
    searchField: HTMLInputElement
  ) {
    const itemsPlaceholder = searchField.parentElement?.querySelectorAll<HTMLElement>(
      this.itemsPlaceholderSelector
    );

    // Clear all data in the placeholder
    outerElement.itemIndex = -1;
    itemsPlaceholder?.forEach(el => el.innerHTML = '');
    itemsPlaceholder?.forEach(el => el.classList.remove('active'));

    // Only process if the autocomplete response is still valid (when user hasn't changed the text in search textbox)
    const searchText = searchField.value;

    if (
      searchText != null &&
      searchText.length >= 2 &&
      data.AutocompleteResult.QueryString !== null &&
      data.AutocompleteResult.QueryString.includes(searchText)
    ) {
      if (
        data.AutocompleteResult.Suggestions &&
        data.AutocompleteResult.Suggestions.length > 0
      ) {
        itemsPlaceholder?.forEach(el => el.classList.add('active'));
        data.AutocompleteResult.Suggestions.forEach((item) => {
          itemsPlaceholder?.forEach(el => el.insertAdjacentHTML(
            "beforeend",
            "<li class='sac-results__item' role='option' aria-selected='false'><a href='#' tabindex='-1'>" +
            this.htmlEncode(item.label) +
            "</a></li>"
          ));
        });

        // attach enter event to autocomplete item
        itemsPlaceholder?.forEach(el => {
          el.querySelectorAll<HTMLElement>(".sac-results__item").forEach(item => {
            item.addEventListener('click', () => {
              const suggestion = item.querySelectorAll<HTMLAnchorElement>("a");

              this.selectSuggestion(outerElement, suggestion[0].textContent);

              // Trigger search if on search page
              const searchTextField = outerElement.querySelectorAll<HTMLElement>(
                "#search-textfield,.search__input"
              );

              if (searchTextField.length) {
                const customEvent = new KeyboardEvent("keyup", {
                  key: 'Enter',
                  code: 'Enter',
                });

                searchTextField.forEach(el => el.dispatchEvent(customEvent));

                // Close the autocomplete dialog
                outerElement.itemIndex = -1;
                itemsPlaceholder.forEach(el => el.innerHTML = '');
                itemsPlaceholder.forEach(el => el.classList.remove('active'));
              }
            })
          });
        });
      }
    }
  }

  /**
   * Selects a suggestion from the autocomplete results.
   * @param {HTMLElement} outerElement - The outer HTML element.
   * @param {string | null} query - The selected query.
   */
  selectSuggestion(outerElement: HTMLElement, query: string | null) {
    outerElement.querySelectorAll<HTMLInputElement>(this.searchTextSelector).forEach(el => el.value = (query || ""));
  }

  /**
   * Fetches and renders data from the feed URL.
   * @param {HTMLElement} outerElement - The outer HTML element.
   * @param {HTMLInputElement} searchField - The search input field.
   */
  async fetchAndRenderData(
    outerElement: HTMLElement,
    searchField: HTMLInputElement
  ) {
    try {
      const data = await this.fetchData(outerElement, searchField);

      this.renderData(data, outerElement, searchField);
    } catch (error) {
      console.log(error);
    }
  }

  /**
   * Registers event listeners for the search input field and outer HTML element.
   */
  registerListeners() {
    document
      .querySelectorAll<HTMLElement>(this.outerSelector)
      .forEach((outerElement) => {
        outerElement.itemIndex = -1;

        // Attach event to search text box
        outerElement
          .querySelectorAll<HTMLInputElement>(this.searchTextSelector)
          .forEach((searchTextField) => {
            searchTextField.addEventListener(
              "input",
              globalizationUtil.debounce(() => {
                this.searchInput(outerElement, searchTextField);
              }, 500)
            );
          });

        outerElement
          .querySelectorAll<HTMLInputElement>(this.searchTextSelector)
          .forEach((searchTextField) => {
            searchTextField.addEventListener("keydown", (evt) => {
              var allSearchSuggestions =
                outerElement.querySelectorAll<HTMLElement>(
                  ".sac-results__item"
                );

              if (allSearchSuggestions.length) {
                if (evt.keyCode === 38) {
                  if (outerElement.itemIndex !== -1) outerElement.itemIndex--;
                  else outerElement.itemIndex = allSearchSuggestions.length - 1;

                  if (outerElement.itemIndex !== -1) {
                    allSearchSuggestions[outerElement.itemIndex].classList.add(
                      "selected"
                    );
                  }

                  if (
                    outerElement.itemIndex !==
                    allSearchSuggestions.length - 1
                  ) {
                    allSearchSuggestions[
                      outerElement.itemIndex + 1
                    ].classList.remove("selected");
                  } else {
                    allSearchSuggestions[0].classList.remove("selected");
                  }

                  if (outerElement.itemIndex !== -1)
                    this.selectSuggestion(
                      outerElement,
                      allSearchSuggestions[outerElement.itemIndex]?.textContent
                    );
                  else searchTextField.value = outerElement.originalText;
                }

                if (evt.keyCode === 40) {
                  if (
                    outerElement.itemIndex ===
                    allSearchSuggestions.length - 1
                  ) {
                    outerElement.itemIndex = -1;
                  } else {
                    outerElement.itemIndex++;
                  }

                  if (outerElement.itemIndex !== -1) {
                    allSearchSuggestions[outerElement.itemIndex].classList.add(
                      "selected"
                    );
                  }

                  if (outerElement.itemIndex > 0) {
                    allSearchSuggestions[
                      outerElement.itemIndex - 1
                    ].classList.remove("selected");
                  } else {
                    allSearchSuggestions[
                      allSearchSuggestions.length - 1
                    ].classList.remove("selected");
                  }

                  if (outerElement.itemIndex !== -1)
                    this.selectSuggestion(
                      outerElement,
                      allSearchSuggestions[outerElement.itemIndex].textContent
                    );
                  else searchTextField.value = outerElement.originalText;
                }
              }
            });
          });

        outerElement.addEventListener("focusout", () => {
          // Hide auto complete if search field lose focus
          if (
            outerElement.querySelectorAll<HTMLElement>(
              ".sac-results__item:hover"
            ).length
          ) {
            return;
          }

          outerElement
            .querySelectorAll<HTMLElement>(this.itemsPlaceholderSelector)
            .forEach((itemsPlaceholder) => {
              itemsPlaceholder.classList.remove("active");
            });
        });

        outerElement.addEventListener("focusin", () => {
          const allSearchSuggestions =
            outerElement.querySelectorAll<HTMLElement>(".sac-results__item");

          if (allSearchSuggestions.length)
            outerElement
              .querySelectorAll<HTMLElement>(this.itemsPlaceholderSelector)
              .forEach((itemsPlaceholder) => {
                itemsPlaceholder.classList.add("active");
              });
        });
      });
  }

  /**
   * Handles the search input event.
   * @param {HTMLElement} outerElement - The outer HTML element.
   * @param {HTMLInputElement} searchField - The search input field.
   */
  searchInput(outerElement: HTMLElement, searchField: HTMLInputElement) {
    // Set original text value to outerElement
    const text = searchField.value;

    outerElement.originalText = text;
    if (text !== undefined && text !== null && text.length >= 2) {
      this.fetchAndRenderData(outerElement, searchField);
    } else {
      const itemsPlaceholder =
        searchField.parentElement?.querySelectorAll<HTMLElement>(
          this.itemsPlaceholderSelector
        );

      // Clear all data in the placeholder
      outerElement.itemIndex = -1;
      itemsPlaceholder?.forEach((itemsPlaceholder) => {
        itemsPlaceholder.innerHTML = "";
      });
      itemsPlaceholder?.forEach((itemsPlaceholder) => {
        itemsPlaceholder.classList.remove("active");
      });
    }
  }

  /**
   * Encodes a string into HTML entities.
   * @param {string} value - The string to encode.
   * @returns {string} The encoded string.
   */
  htmlEncode(value: string) {
    const div = document.createElement("div");
    div.textContent = value;

    return div.innerHTML;
  }
}

const gstAutoComplete = new GstAutoComplete({
  feedUrl: GST_AUTO_COMPLETE_API,
  outerSelector: ".search-input-wrap,.search__input-wrap:not([data-disable-gst='true'])",
  itemsPlaceholderSelector: '.sac-results',
  searchTextSelector: '.search__input,#search-textfield',
});

export { gstAutoComplete }
export default GstAutoComplete;
