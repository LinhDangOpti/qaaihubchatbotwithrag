import type StoryBlock from "../story-block";
import { DEVICES } from "./breakpoint";

class StoryBlockSentinel {
  parent: StoryBlock;

  constructor(parent: StoryBlock) {
    this.parent = parent;
  }

  createElements() {
    if (!this.parent.containerElement) {
      return;
    }

    const baseHeight = window.innerHeight - this.parent.headerHeight;
    const totalSentinels = Math.ceil(
      this.parent.containerElement.clientHeight / baseHeight
    );

    for (let i = 0; i < totalSentinels; i++) {
      const sentinelElement = document.createElement("div");

      sentinelElement.classList.add("story-block__sentinel");
      sentinelElement.ariaHidden = "true";
      sentinelElement.style.setProperty("--index", i.toString());

      if (i === totalSentinels - 1) {
        sentinelElement.style.height = `${
          this.parent.containerElement.clientHeight - i * baseHeight
        }px`;
      }

      this.parent.element.appendChild(sentinelElement);
    }

    this.parent.element.dataset.isElementCreated = "true";
  }

  removeElements() {
    this.parent.element
      .querySelectorAll<HTMLElement>(".story-block__sentinel")
      .forEach((element) => {
        element.remove();
      });
  }

  reCreateElements() {
    this.removeElements();
    this.createElements();
  }

  observeElements() {
    const elementObserves = this.parent.element.querySelectorAll<HTMLElement>(
      ".story-block__sentinel"
    );

    elementObserves.forEach((element) => {
      if (element.dataset.isAttachedObserver === "true") {
        return;
      }

      element.dataset.isAttachedObserver = "true";

      this.parent.intersectionObserver?.observe(element);
    });
  }

  stopObserveElements() {
    this.parent.intersectionObserver?.disconnect();
  }

  getMaxOffsetTop() {
    if (!this.parent.contentElement) {
      return 0;
    }

    if (
      this.parent.currentViewport === DEVICES.MOBILE ||
      this.parent.currentViewport === DEVICES.TABLET
    ) {
      const item = this.parent.slideItems[this.parent.slideItems.length - 1];

      return item.offsetTop + item.clientHeight;
    }

    return this.parent.element.clientHeight - this.parent.contentElement.clientHeight;
  }

  updateActiveIndex() {
    for (let i = 0; i < this.parent.slideItems.length; i++) {
      const [start, end] = this.parent.getSectionRange(i);

      if (this.parent.currentProgress >= start && this.parent.currentProgress <= end) {
        this.parent.setActiveIndex(i);

        break;
      }
    }
  }

  setActiveSlide() {
    this.parent.slideItems.forEach((item, index) => {
      if (this.parent.activeIndex === index) {
        item.classList.add("is-active");
        this.parent.navItems[index]?.classList.add("is-active");
      } else {
        item.classList.remove("is-active");
        this.parent.navItems[index]?.classList.remove("is-active");
      }
    });

    if (this.parent.navArrows[0]) {
      this.parent.navArrows[0].disabled = this.parent.activeIndex === 0;
    }

    if (this.parent.navArrows[1]) {
      this.parent.navArrows[1].disabled =
        this.parent.activeIndex === this.parent.slideItems.length - 1;
    }
  }

  updateLayoutContent(progress: number) {
    if (
      this.parent.currentViewport === DEVICES.MOBILE ||
      this.parent.currentViewport === DEVICES.TABLET
    ) {
      return;
    }

    const isLayoutContentFixed =
      progress > 0 && progress < 1;

    if (isLayoutContentFixed) {
      this.parent.element.classList.add("is-layout-content-fixed");
    } else {
      this.parent.element.classList.remove("is-layout-content-fixed");
    }

    if (progress <= 0) {
      this.parent.element.classList.add("is-layout-content-top");
      this.parent.element.classList.remove("is-layout-content-bottom");
    } else if (progress >= 1) {
      this.parent.element.classList.remove("is-layout-content-top");
      this.parent.element.classList.add("is-layout-content-bottom");
    } else {
      this.parent.element.classList.remove("is-layout-content-top", "is-layout-content-bottom");
    }
  }
}

export default StoryBlockSentinel;
