import type StoryBlock from "../story-block";

class StoryBlockNavigation {
  parent: StoryBlock;

  constructor(parent: StoryBlock) {
    this.parent = parent;
  }

  init() {
    this.checkSectionMenu();
    this.setCssVariables();
    this.attachEventListeners();
  }

  checkSectionMenu() {
    if (this.parent.sectionMenu) {
      this.parent.element.classList.add("has-section-menu");
    }
  }

  setCssVariables() {
    const vw = window.innerWidth;
    const vh = window.innerHeight;
    const paginationHeight = 64;

    const height =
      (vw / (vh - this.parent.headerHeight - paginationHeight)) *
      (this.parent.numberItems - 1) *
      vh;

    if (!this.parent.contentRect) {
      return;
    }

    this.parent.element.style.setProperty("--height", `${height.toFixed(2)}px`);
    this.parent.element.style.setProperty(
      "--content-width",
      `${this.parent.contentRect.width}px`
    );
    this.parent.element.style.setProperty(
      "--content-left",
      `${this.parent.contentRect.left}px`
    );
    this.parent.element.style.setProperty(
      "--number-items",
      this.parent.numberItems.toString()
    );
  }

  attachEventListeners() {
    this.parent.navItems.forEach((item, index) => {
      if (item.dataset.isAttachedEvent === "true") {
        return;
      }

      item.dataset.isAttachedEvent = "true";

      item.addEventListener("click", () => {
        this.callAnimation(index);
      });
    });

    this.parent.navArrows.forEach((arrow) => {
      if (arrow.dataset.isAttachedEvent === "true") {
        return;
      }

      arrow.dataset.isAttachedEvent = "true";

      arrow.addEventListener("click", () => {
        const isPrevious = arrow.classList.contains(
          "story-block__nav-previous"
        );
        const newIndex = isPrevious
          ? this.parent.activeIndex - 1
          : this.parent.activeIndex + 1;

        if (newIndex >= 0 && newIndex < this.parent.slideItems.length) {
          this.callAnimation(newIndex);
        }
      });
    });
  }

  callAnimation(index: number) {
    this.parent.paginationScrollAnimator.runAnimation(index);
  }

  removeVariables() {
    this.parent.element.removeAttribute("style");
    this.parent.element.classList.remove(
      "is-background-top",
      "is-background-bottom",
      "is-background-fixed",
      "is-layout-content-top",
      "is-layout-content-bottom",
      "is-layout-content-fixed"
    );
  }
}

export default StoryBlockNavigation;
