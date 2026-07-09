import DataLayerService from "./helpers/dataLayerService";
import { buildThreshold } from "./helpers/intersection-oversever-helpers";

interface UserMenuModel {
  init: () => void;
  onMenuitemKeydown: (event: KeyboardEvent) => void;
  onButtonKeydown: (event: KeyboardEvent) => void;
  isOpen: () => boolean;
  openPopup: () => void;
  closePopup: () => void;
  setFocusToMenuitem: (item: HTMLElement) => void;
  handleClick: (event: Event) => void;
  setFocusToFirstMenuitem: () => void;
  setFocusToLastMenuitem: () => void;
  setFocusToPreviousMenuitem: (currentMenuitem: HTMLElement) => void;
  setFocusToNextMenuitem: (currentMenuitem: HTMLElement) => void;
  setFocusToContentArea: (currentMenuitem: HTMLElement) => void;
  wrap?: HTMLElement | null;
  button?: HTMLElement | null;
  menu?: HTMLElement | null;
  menuItems?: NodeListOf<HTMLAnchorElement> | null;
  firstMenuitem?: HTMLElement;
  lastMenuitem?: HTMLElement;
  menuitemNodes?: HTMLElement[];
}

(function () {
  const sectionMenu = document.querySelector<HTMLElement>(".section-menu");
  const sectionMenuTitle = document.querySelectorAll<HTMLElement>(
    ".section-menu__toggle .sm-toggle-current"
  );
  const sectionMenuDropdownMenu = sectionMenu?.querySelector<HTMLElement>(
    ".section-menu__dropdown"
  );
  const storytelling = document
    .querySelector<HTMLElement>("#page")
    ?.classList.contains("storytelling-container");
  const sectionMenuTargets = document.querySelectorAll<HTMLElement>(
    ".section-menu-target"
  );
  const DATA_TARGET = "data-target";
  const events = {
    SECTIONMENU_LOADED: "SECTIONMENU_LOADED",
  };
  let currentActiveMenuItem: HTMLElement | null;

  const dispatchLoadedEvent = () => {
    document.dispatchEvent(new Event(events.SECTIONMENU_LOADED));
  };

  const clearActiveMenuItems = () => {
    sectionMenuDropdownMenu
      ?.querySelectorAll<HTMLElement>("li")
      .forEach((item) => {
        item.classList.remove("active");
      });
  };

  const extractUniqueClassName = (element) => {
    if (!element) return null;

    const reg = new RegExp(/ id_[\d\w-]*/);
    const matches = reg.exec(element.className);
    return matches ? matches[0].trim() : null;
  };

  const getShowingText = (targetEl) => {
    if (!targetEl) return sectionMenuTitle[0].dataset.title?.toString() || "";

    return targetEl.innerText
      ? targetEl.innerText
      : targetEl.dataset["content"];
  };

  const smoothScrollTo = (position, duration = 500) => {
    window.scrollTo({
      top: position,
      behavior: "smooth",
    });
  };

  const sectionMenuDropdownMenuItemClickHandler = (e) => {
    e.preventDefault();
    const targetSelector = (e.target as HTMLElement).getAttribute(DATA_TARGET);

    if (typeof targetSelector === "string") {
      const target = document.querySelector<HTMLElement>(targetSelector);

      if (target) {
        const rect = target.getBoundingClientRect();
        const offset = {
          top: rect.top + window.scrollY,
          left: rect.left + window.scrollX,
        };

        if (offset !== null && offset !== undefined) {
          const targetPos = offset.top;
          const currentPos = window.scrollY || 0;
          let destination = 0;
          sectionMenu?.classList.remove("enable-dropdown");
          sectionMenu
            ?.querySelectorAll<HTMLElement>(".section-menu__toggle")
            .forEach((item) => {
              item.setAttribute("aria-expanded", "false");
            });

          if (!storytelling) {
            destination = targetPos - 148;
          } else {
            const block = target.closest(".block");
            if (block) {
              const vw = window.innerWidth;
              const vh = window.innerHeight;
              const or = block.getAttribute("data-orientation");

              const spString = block.getAttribute("data-speed");
              const sp =
                spString !== undefined && !isNaN(parseInt(spString || ""))
                  ? parseInt(spString || "")
                  : 0;

              const blockRect = block.getBoundingClientRect();
              const ds = targetPos - (blockRect.top + window.scrollY || 0);
              const ty = block.getAttribute("data-translatey") || "0";
              const py = parseInt(ty);

              if (
                or == "up" &&
                vw > 1023 &&
                !document
                  .querySelector<HTMLElement>("#page")
                  ?.classList.contains("no-parallax")
              ) {
                destination =
                  targetPos -
                  py -
                  ((vh + ds) * sp) / 100 / (1 + sp / 100) -
                  146 / (1 + sp / 100);
              } else if (
                or == "down" &&
                vw > 1023 &&
                !document
                  .querySelector<HTMLElement>("#page")
                  ?.classList.contains("no-parallax")
              ) {
                destination =
                  targetPos -
                  py +
                  ((vh + ds) * sp) / 100 / (1 - sp / 100) -
                  148 / (1 - sp / 100);
              } else {
                destination = targetPos - 148;
              }
            }
          }

          smoothScrollTo(destination, targetPos >= currentPos ? 500 : 800);

          DataLayerService.sendSectionMenuEvent({
            sectionMenuItem: (e.target as HTMLElement).textContent,
          });
        }
      }
    }
  };

  const buildSectionMenuItems = () => {
    const menuItems: HTMLAnchorElement[] = [];
    if (!sectionMenu || !sectionMenuTargets.length) {
      return [];
    } else {
      sectionMenuTargets.forEach((targetEl: HTMLElement) => {
        const li = document.createElement("li");

        li.role = "presentation";

        const a = document.createElement("a");
        a.innerHTML = getShowingText(targetEl) || "";
        a.href = "javascript: void(0)";
        a.onclick = sectionMenuDropdownMenuItemClickHandler;
        a.setAttribute(DATA_TARGET, "." + extractUniqueClassName(targetEl));
        a.role = "menuitem";
        // a.tabIndex = -1;

        li.appendChild(a);
        sectionMenuDropdownMenu?.append(li);
        menuItems.push(a);
      });
      return menuItems;
    }
  };

  const displaySectionMenu = () => {
    sectionMenu?.classList.remove("vtc-view");
    sectionMenu?.classList.remove("hoz-view");

    const containerWidth =
      document.querySelector<HTMLElement>(".section-menu__wrap")?.clientWidth ||
      0;
    const menuHozWidth =
      document.querySelector<HTMLElement>(".section-menu__dropdown")
        ?.clientWidth || 0;

    if (menuHozWidth > containerWidth) {
      sectionMenu?.classList.add("vtc-view");
    } else {
      sectionMenu?.classList.add("hoz-view");
    }
  };

  const toggleDropdownSectionMenu = () => {
    const sectionMenu = document.querySelector<HTMLElement>(".section-menu");
    const sectionMenuToggle = document.querySelectorAll<HTMLElement>(
      ".section-menu__toggle"
    );

    function updateAria(expanded: string) {
      sectionMenu
        ?.querySelectorAll<HTMLElement>(".section-menu__toggle")
        .forEach((item) => {
          item.setAttribute("aria-expanded", expanded);
        });
    }

    function enableDropdown() {
      if (!sectionMenu?.classList.contains("enable-dropdown")) {
        sectionMenu?.classList.add("enable-dropdown");
        updateAria("true");
      }
    }

    function disableDropdown() {
      sectionMenu?.classList.remove("enable-dropdown");
      updateAria("false");
    }

    function toggleDropdown(e: Event) {
      e.preventDefault();
      if (!sectionMenu?.classList.contains("enable-dropdown")) enableDropdown();
      else disableDropdown();
    }

    // remove all event listeners
    function removeEventListeners() {
      sectionMenuToggle.forEach((item) => {
        item.removeEventListener("click", toggleDropdown);
        item.removeEventListener("mouseenter", enableDropdown);
      });
      sectionMenu?.removeEventListener("mouseleave", disableDropdown);
    }

    // add event listeners based on screen size
    function manageEventListeners() {
      const windowWidth = window.innerWidth;

      removeEventListeners();

      if (windowWidth <= 1024) {
        sectionMenuToggle.forEach((item) => {
          item.addEventListener("click", toggleDropdown);
        });
      } else {
        sectionMenuToggle.forEach((item) => {
          item.addEventListener("click", (e) => e.preventDefault());
          item.addEventListener("mouseenter", enableDropdown);
        });
        sectionMenu?.addEventListener("mouseleave", disableDropdown);
      }
    }

    // init
    manageEventListeners();

    // update on window resize
    window.addEventListener("resize", manageEventListeners);
  };

  const fixSectionMenuToTop = (id: string, offset: number) => {
    const rect = sectionMenu?.getBoundingClientRect();
    const initSectionMenuOffset = (rect?.top || 0) + window.scrollY || 0;
    const currentPositionOffset = window.scrollY;

    if (currentPositionOffset > initSectionMenuOffset - offset) {
      if (!sectionMenu?.classList.contains("is-fixed")) {
        sectionMenu?.classList.add("is-fixed");
      }
    } else {
      sectionMenu?.classList.remove("is-fixed");
    }
  };

  // callback observer
  const callbackObserver = () => {
    let newActiveMenuItem: HTMLElement | undefined | null;
    let activeMenuItem =
      sectionMenuDropdownMenu?.querySelector<HTMLElement>("li.active");
    let offsetClosest = 0;

    sectionMenuTargets.forEach((target) => {
      const boundingClientRect = target.getBoundingClientRect();

      if (!offsetClosest) {
        offsetClosest = boundingClientRect.top;
      }

      if (
        boundingClientRect.top <= 160 &&
        boundingClientRect.top >= offsetClosest
      ) {
        const newUniqueClassName = "." + extractUniqueClassName(target);
        newActiveMenuItem = sectionMenuDropdownMenu?.querySelector<HTMLElement>(
          `[${DATA_TARGET}="${newUniqueClassName}"]`
        );
        offsetClosest = boundingClientRect.top;
      }
    });

    // clear current active menu item
    activeMenuItem?.classList.remove("active");

    const currentText = getShowingText(newActiveMenuItem);

    // set dropdown menu title
    sectionMenuTitle.forEach((item) => {
      item.innerHTML = currentText;
    });

    newActiveMenuItem?.closest("li")?.classList.add("active");

    fixSectionMenuToTop(
      "." + extractUniqueClassName(sectionMenuTargets[0]),
      56
    );
  };

  // create observer
  const createObserver = () => {
    let timeout: ReturnType<typeof setTimeout>;

    const observer = new IntersectionObserver(
      (entries) => {
        timeout && clearTimeout(timeout);

        callbackObserver();

        timeout = setTimeout(() => {
          callbackObserver();
        }, 50);
      },
      {
        root: null,
        rootMargin: "-160px 0px 0px 0px",
        threshold: buildThreshold(100),
      }
    );

    // observe all elements that are in the primarycontent
    document
      .querySelectorAll(
        "#primarycontent> div, .etr-content-center > *, .etrs-area, .etr-references, .etr-authors"
      )
      .forEach((target) => {
        observer.observe(target);
      });
  };

  if (!sectionMenu || sectionMenuTargets.length === 0) {
    return false;
  } else {
    const sectionMenuDropdownMenuItems = buildSectionMenuItems();
    if (sectionMenuDropdownMenuItems.length > 0) {
      let sectionMenuFirstItemTargetOffset = 0;
      const firstTarget = sectionMenuTargets[0];

      if (firstTarget) {
        const firstTargetRect = firstTarget.getBoundingClientRect();
        sectionMenuFirstItemTargetOffset =
          firstTargetRect.top + window.scrollY || 0;
      }
      let offsetTop = 56;

      if (document.querySelector("div.mcj-page")) {
        const windowWidth = window.innerWidth || 0;
        if (windowWidth < 1024) {
          offsetTop = 48;
        } else {
          offsetTop = 0;
        }
      }

      displaySectionMenu();
      toggleDropdownSectionMenu();
      window.addEventListener("resize", () => {
        displaySectionMenu();
        // toggleDropdownSectionMenu();
      });

      // create observer
      createObserver();

      // init (check current position)
      dispatchLoadedEvent();
    }
  }

  const accessibility: UserMenuModel = {
    wrap: document.querySelector<HTMLElement>(".section-menu"),
    init() {
      this.button = this.wrap?.querySelector<HTMLElement>(
        ".section-menu__toggle"
      );
      this.menu = this.wrap?.querySelector<HTMLElement>(
        ".section-menu__dropdown"
      );

      if (!this.button || !this.menu) {
        return;
      }

      this.menuItems = this.menu.querySelectorAll<HTMLAnchorElement>("li a");
      this.menuitemNodes = [];

      [].forEach.call(this.menuItems, (item: HTMLAnchorElement) => {
        item.addEventListener("keydown", this.onMenuitemKeydown.bind(this));
        this.menuitemNodes?.push(item);

        if (!this.firstMenuitem) {
          this.firstMenuitem = item;
        }

        this.lastMenuitem = item;
      });

      this.button.addEventListener("keydown", this.onButtonKeydown.bind(this));
    },
    onMenuitemKeydown(event: KeyboardEvent) {
      const menuItem = event.currentTarget as HTMLAnchorElement;
      let flag = false;

      switch (event.key) {
        case " ":
          window.location.href = menuItem.href;
          break;
        case "Enter":
          this.setFocusToContentArea(menuItem);
        case "Tab":
          this.closePopup();
          break;

        case "Esc":
        case "Escape":
          this.closePopup();
          this.button?.focus();
          flag = true;
          break;

        case "Up":
        case "ArrowUp":
          this.setFocusToPreviousMenuitem(menuItem);
          flag = true;
          break;

        case "ArrowDown":
        case "Down":
          this.setFocusToNextMenuitem(menuItem);
          flag = true;
          break;

        case "Home":
        case "PageUp":
          this.setFocusToFirstMenuitem();
          break;

        case "End":
        case "PageDown":
          this.setFocusToLastMenuitem();
          flag = true;
          break;

        default:
          break;
      }

      if (flag) {
        event.stopPropagation();
        event.preventDefault();
      }
    },
    isOpen() {
      return this.button?.getAttribute("aria-expanded") === "true";
    },
    openPopup() {
      this.wrap?.classList.add("enable-dropdown");
      this.button?.setAttribute("aria-expanded", "true");
    },
    closePopup() {
      this.wrap?.classList.remove("enable-dropdown");
      this.button?.setAttribute("aria-expanded", "false");
    },
    setFocusToMenuitem(newMenuitem: HTMLElement) {
      [].forEach.call(this.menuItems, (item: HTMLElement) => {
        if (item === newMenuitem) {
          item.tabIndex = 0;
          newMenuitem.focus();
        } else {
          // item.tabIndex = -1;
        }
      });
    },
    setFocusToFirstMenuitem() {
      this.firstMenuitem && this.setFocusToMenuitem(this.firstMenuitem);
    },
    handleClick(event: Event) {
      event.preventDefault();

      if (this.isOpen()) {
        this.closePopup();
      } else {
        this.openPopup();
      }
    },
    setFocusToPreviousMenuitem(currentMenuitem: HTMLElement) {
      let newMenuitem: HTMLElement | undefined, index;

      if (currentMenuitem === this.firstMenuitem) {
        this.lastMenuitem && (newMenuitem = this.lastMenuitem);
      } else {
        index = this.menuitemNodes?.indexOf(currentMenuitem);
        index !== -1 &&
          index !== undefined &&
          this.menuitemNodes &&
          (newMenuitem = this.menuitemNodes[index - 1]);
      }

      newMenuitem && this.setFocusToMenuitem(newMenuitem);

      return newMenuitem;
    },
    setFocusToNextMenuitem(currentMenuitem: HTMLElement) {
      var newMenuitem: HTMLElement | undefined, index: number | undefined;

      if (currentMenuitem === this.lastMenuitem) {
        newMenuitem = this.firstMenuitem;
      } else {
        index = this.menuitemNodes?.indexOf(currentMenuitem);
        index !== -1 &&
          index !== undefined &&
          this.menuitemNodes &&
          (newMenuitem = this.menuitemNodes[index + 1]);
      }

      newMenuitem && this.setFocusToMenuitem(newMenuitem);

      return newMenuitem;
    },
    setFocusToLastMenuitem() {
      this.lastMenuitem && this.setFocusToMenuitem(this.lastMenuitem);
    },
    setFocusToContentArea(currentMenuitem: HTMLElement) {
      const id = currentMenuitem.getAttribute(DATA_TARGET)?.substring(1);
      if (id) {
        const element = document.getElementsByClassName(id)[0] as HTMLElement;
        element.tabIndex = 0;
        setTimeout(() => {
          element?.focus();
        }, 850);
      }
    },
    onButtonKeydown(event: KeyboardEvent) {
      let flag = false;

      switch (event.key) {
        case " ":
        case "Enter":

        case "ArrowDown":
        case "Down":
          this.openPopup();
          this.setFocusToFirstMenuitem();
          flag = true;
          break;

        case "Esc":
        case "Escape":
          this.closePopup();
          this.button?.focus();
          flag = true;
          break;

        case "Up":
        case "ArrowUp":
          this.openPopup();
          this.setFocusToLastMenuitem();
          flag = true;
          break;

        default:
          break;
      }

      if (flag) {
        event.stopPropagation();
        event.preventDefault();
      }
    },
  };

  accessibility.init();
})();
