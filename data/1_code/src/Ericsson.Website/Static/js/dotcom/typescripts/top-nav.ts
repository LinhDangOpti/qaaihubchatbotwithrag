import AccountMenu from "../../eds-modules/account-menu";
import Navigation from "../../eds-modules/navigation";
import A150 from '../../eds-modules/a150';
import Modal from "../../eds-modules/modal";

interface TopNavConfigModel {
  containerSelector: string;
  elementSelector: string;
  options: {
    delimiter: string;
    openClass: string;
    flatten: string;
  };
}

class TopNav {
  container: HTMLElement | null;
  element: NodeListOf<HTMLElement>;
  elementSelector: string;
  options: {
    delimiter: string;
    openClass: string;
    flatten: string;
  };
  delay?: NodeJS.Timeout;

  /**
   * Constructs a TopNav instance and initializes it with the provided configuration.
   *
   * @param {string} containerSelector - The CSS selector for the container element.
   * @param {string} elementSelector - The CSS selector for the elements to be initialized with keyboard navigation.
   * @param {object} options - Configuration options for the navigation.
   * @param {string} options.delimiter - The delimiter used in the navigation.
   * @param {string} options.openClass - The CSS class to apply when the navigation is open.
   * @param {string} options.flatten - The flatten option for the navigation.
   */
  constructor({
    containerSelector,
    elementSelector,
    options,
  }: TopNavConfigModel) {
    this.container = document.querySelector<HTMLElement>(containerSelector);
    this.elementSelector = elementSelector;
    this.element = document.querySelectorAll<HTMLElement>(elementSelector);
    this.options = options;

    this.init();
  }

  /**
   * Initializes the top navigation.
   *
   * This method initializes the Modal, AccountMenu, and Navigation components. Then, it initializes the KeyboardNav component
   * with the container element and the element selector. It also adds event listeners to the elements and updates the margin
   * of the tabular menu items.
   */
  init() {
    Modal.init();
    AccountMenu.init();
    Navigation.init();
    A150.init();

    this.moveCloseModalButtonToBottom();
    this.updateMarginTabularMenuItem();
    this.handleResize();
    this.handleSearchBox();
    this.addEvents();
  }

  moveCloseModalButtonToBottom() {
    const closeButton = document.querySelector<HTMLElement>(
      ".modal .modal__closeX"
    );

    closeButton?.parentElement?.appendChild(closeButton);
  }

  /**
   * Adds event listeners to specific elements for handling modal interactions.
   *
   * This method attaches click event listeners to elements with IDs '#openModalMarketData'
   * and '#switch-account-btn'. When these elements are clicked, the function checks if a
   * modal is open and focuses on the '#global-dropdown' or '#account-dropdown' respectively,
   * if they exist within the open modal.
   */
  addEvents() {
    document
      .querySelectorAll<HTMLElement>("#openModalMarketData")
      .forEach((el) => {
        el.addEventListener("click", () => {
          if (
            document
              .querySelector<HTMLElement>(".modal")
              ?.classList.contains("modal--open") &&
            document
              .querySelector<HTMLElement>(".modal")
              ?.querySelector("#global-dropdown")
          ) {
            document.querySelector<HTMLElement>("#global-dropdown")?.focus();
          }
        });
      });

    // focus into modal after open
    document
      .querySelectorAll<HTMLElement>("#switch-account-btn")
      .forEach((el) => {
        el.addEventListener("click", () => {
          if (
            document
              .querySelector<HTMLElement>(".modal")
              ?.classList.contains("modal--open") &&
            document
              .querySelector<HTMLElement>(".modal")
              ?.querySelector("#account-dropdown")
          ) {
            document.querySelector<HTMLElement>("#account-dropdown")?.focus();
          }
        });
      });
  }

  /**
   * Handles search box enter event.
   *
   * This method gets the elements with class 'input-field' inside the element with id 'search-holder' and adds event listeners to them.
   * When the enter key is pressed, if the element has a value, it redirects to the search page with the value as a query string.
   * The search page url is retrieved from the element with id 'search-input' and the data attribute 'searchUrl'.
   */
  handleSearchBox() {
    const searchToggle = document.querySelector<HTMLElement>("#search-holder");

    if (searchToggle != undefined) {
      searchToggle
        .querySelectorAll<HTMLInputElement>(".input-field")
        .forEach((el) => {
          {
            el.addEventListener("keyup", (e: KeyboardEvent) => {
              const keycode = e.keyCode ? e.keyCode : e.which || e.code;

              if (keycode === 13 || e.key === "Enter") {
                const searchPageUrl =
                  document.querySelector<HTMLElement>("#search-input")?.dataset
                    .searchUrl;

                if (
                  searchPageUrl !== null &&
                  searchPageUrl !== "" &&
                  el.value.trim()
                ) {
                  window.location.href =
                    searchPageUrl + "?q=" + encodeURIComponent(el.value.trim());
                }
              }
            });
          }
        });
    }
  }

  /**
   * Handles the window resize event with a debounce mechanism.
   * Clears any existing timeout to prevent multiple executions during rapid resize events.
   * Sets a delay to execute the resizeDw function, ensuring it only fires once resizing is complete.
   */
  handleResize() {
    this.delay = undefined;

    window.onresize = () => {
      clearTimeout(this.delay);

      // this.delay = setTimeout(() => {
      //     this.resizeDw();
      // }, 1000);
    };
  }

  /**
   * Adjusts the margin of tabular menu items and updates the keyboard navigation map component.
   */
  resizeDw() {
    this.updateMarginTabularMenuItem();
  }

  /**
   * Updates the margin of tabular menu items based on the screen width.
   * If the screen width is less than or equal to 1024px, the margin bottom of the elements with class 'header__menu-category.sub-menu__item-title.column-heading' is removed.
   * @return {void} This function does not return anything.
   */
  updateMarginTabularMenuItem() {
    const screenWidth = Math.max(
      document.documentElement.clientWidth,
      window.innerWidth || 0
    );

    if (screenWidth <= 1024) {
      document
        .querySelectorAll<HTMLElement>(
          ".header__menu-category.sub-menu__item-title.column-heading"
        )
        .forEach((el) => {
          el.classList.remove("mb-0");
        });
    }
  }

  /**
   * Attaches mouse enter event listeners to elements with the class 'header__top-item--hover'.
   *
   * Iterates through all elements with the specified class and binds the 'mouseenter' event
   * to the handleMouseEnter function. The event listener is added only if there are elements
   * present in the DOM with the specified class.
   */
  menuItemHoverHandle() {
    const topItems = document.querySelectorAll<HTMLElement>(
      ".header__top-item--hover"
    );

    // return if DOM don't have the top item
    if (!topItems.length) {
      return;
    }

    // add event listener for top item
    topItems.forEach((topItem) => {
      topItem.addEventListener("mouseenter", this.handleMouseEnter.bind(this));
    });
  }

  /**
   * This function handle when mouse enter the element
   */
  handleMouseEnter = (event: MouseEvent) => {
    const isDesktop =
      Math.max(document.documentElement.clientWidth, window.innerWidth || 0) >=
      1152
        ? true
        : false;

    if (!isDesktop) {
      return;
    }

    const currentTarget = event.currentTarget as HTMLElement;
    const currentOpenMenu = document.querySelector<HTMLElement>(
      ".header__top-item--open"
    );

    if (currentTarget.classList.contains("header__top-item--open")) {
      return;
    }

    if (currentOpenMenu) {
      currentOpenMenu.classList.remove("header__top-item--open");
    }
  };
}

const topNav = new TopNav({
  containerSelector: ".kb-col",
  elementSelector:
    "a, button, .close, .search__input, .btn, #global-dropdown, #chkToLocationPage",
  options: {
    delimiter: ".kb-col, .header__top-item",
    openClass: "header__top-item--open",
    flatten: ".search",
  },
});

export { topNav };
export default TopNav;
