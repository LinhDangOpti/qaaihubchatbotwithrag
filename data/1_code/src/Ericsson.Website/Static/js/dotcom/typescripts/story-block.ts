import BackgroundAnimator from "./helpers/background-animator";
import { currentViewport, DEVICES } from "./helpers/breakpoint";
import { buildThreshold } from "./helpers/intersection-oversever-helpers";
import ItemMovingAnimator from "./helpers/item-moving-animator";
import PaginationScrollAnimator from "./helpers/pagination-scroll-animator";
import StoryBlockNavigation from "./helpers/story-block-navigation";
import StoryBlockScrollOutside from "./helpers/story-block-scroll-outside";
import StoryBlockSentinel from "./helpers/story-block-sentinel";
import { throttle } from "./helpers/timeout-helpers";

class StoryBlock {
  readonly #element: HTMLElement;
  readonly #contentElement: HTMLElement | null;
  readonly #containerElement: HTMLElement | null;
  #intersectionObserver?: IntersectionObserver;
  #currentProgress: number;
  readonly #numberItems: number;
  readonly #slideItems: NodeListOf<HTMLElement>;
  readonly #backgroundAnimator: BackgroundAnimator;
  readonly #itemMovingAnimator: ItemMovingAnimator;
  readonly #paginationScrollAnimator: PaginationScrollAnimator;
  readonly #sentinel: StoryBlockSentinel;
  readonly #navItems: NodeListOf<HTMLElement>;
  #activeIndex: number;
  #maxOffsetTop: number;
  #currentViewport: DEVICES;
  readonly #navArrows: NodeListOf<HTMLButtonElement>;
  readonly #sectionMenu: HTMLElement | null;
  readonly #headerHeight: number;
  #contentRect: DOMRect | undefined;
  #resizeObserver?: ResizeObserver;
  readonly #navigator: StoryBlockNavigation;
  readonly #scrollOutside: StoryBlockScrollOutside;
  #containerRect?: DOMRect;

  constructor(element: HTMLElement) {
    this.#element = element;
    this.#contentElement = this.#element.querySelector<HTMLElement>(
      ".story-block__content"
    );
    this.#containerElement = this.#element.querySelector<HTMLElement>(
      ".story-block__container"
    );
    this.#slideItems = this.#element.querySelectorAll<HTMLElement>(
      ".story-block__slide"
    );
    this.#navItems = this.#element.querySelectorAll<HTMLElement>(
      ".story-block__nav-page"
    );
    this.#navArrows = this.#element.querySelectorAll<HTMLButtonElement>(
      ".story-block__nav-arrow"
    );
    this.#sectionMenu = document.querySelector<HTMLElement>(".section-menu");
    this.#currentViewport = currentViewport();
    this.#maxOffsetTop = 1;
    this.#numberItems = this.#slideItems.length;
    this.#currentProgress = 0;
    this.#activeIndex = 0;
    this.#headerHeight = this.#sectionMenu ? 56 + 52 : 56;
    this.#backgroundAnimator = new BackgroundAnimator(this);
    this.#itemMovingAnimator = new ItemMovingAnimator(this);
    this.#paginationScrollAnimator = new PaginationScrollAnimator(this);
    this.#navigator = new StoryBlockNavigation(this);
    this.#scrollOutside = new StoryBlockScrollOutside(this);
    this.#sentinel = new StoryBlockSentinel(this);
    this.#contentRect = this.#contentElement?.getBoundingClientRect();
  }

  init() {
    this.#navigator.init();
    this.#sentinel.createElements();
    this.#scrollOutside.init();
    this.createIntersectionObserver();
    this.#sentinel.observeElements();
    this.resizeObserver();
  }

  reInit() {
    this.#navigator.removeVariables();
    this.#currentViewport = currentViewport();
    this.#contentRect = this.#contentElement?.getBoundingClientRect();
    this.#navigator.setCssVariables();
    this.#sentinel.reCreateElements();
    this.#sentinel.stopObserveElements(); // remove watching on old element
    this.#sentinel.observeElements();
  }

  private createIntersectionObserver() {
    if (!this.#intersectionObserver) {
      this.#intersectionObserver = new IntersectionObserver(
        throttle(this.processIntersection.bind(this), 10),
        {
          threshold: buildThreshold(300),
        }
      );
    }
  }

  private resizeObserver() {
    if (!this.#resizeObserver) {
      this.#resizeObserver = new ResizeObserver(() => {
        this.reInit();
      });

      this.#contentElement &&
        this.#resizeObserver.observe(this.#contentElement);
    }
  }

  private processIntersection() {
    this.#maxOffsetTop = this.#sentinel.getMaxOffsetTop();
    this.updateProgress();
    this.#sentinel.updateActiveIndex();
    this.#sentinel.setActiveSlide();
    !this.#scrollOutside.progressBeforeOutSide && this.#sentinel.updateLayoutContent(this.#currentProgress);

    window.requestAnimationFrame(() => {
      this.#backgroundAnimator.handleIntersect();
      this.#itemMovingAnimator.handleIntersect();
    });
  }

  getSectionRange(idx: number) {
    const step = 1 / this.#slideItems.length;

    return [idx * step, (idx + 1) * step];
  }

  private updateProgress() {
    if (!this.#contentElement || !this.#maxOffsetTop) {
      return;
    }

    this.#containerRect = this.#containerElement?.getBoundingClientRect();

    let newProgress = 0;

    if (
      this.#currentViewport === DEVICES.MOBILE ||
      this.#currentViewport === DEVICES.TABLET
    ) {
      newProgress = this.getProgressMobile();

      this.processBackgroundPosition(newProgress);
    } else {
      newProgress = this.getProgressDesktop();

      this.#scrollOutside.processScrollOutside(newProgress);

      this.#scrollOutside.shouldKeepProgress() && (newProgress = this.#currentProgress);
    }

    this.#currentProgress = newProgress;
  }

  private getProgressMobile() {
    if (!this.#maxOffsetTop) {
      return 0;
    }

    const item = this.#slideItems[this.slideItems.length - 1];
    const rect = item.getBoundingClientRect();

    if (rect.bottom > this.#maxOffsetTop) {
      return 0;
    }

    if (rect.bottom < window.innerHeight) {
      return 1;
    }

    return 1 - rect.bottom / this.#maxOffsetTop;
  }

  private getProgressDesktop() {
    if (!this.#containerElement || !this.#containerRect) {
      return 0;
    }

    const currentOffsetTop = Math.abs(this.#headerHeight - this.#containerRect.top);

    if (this.#containerRect.top >= this.#headerHeight) {
      return 0;
    }

    if (currentOffsetTop >= this.#maxOffsetTop) {
      return 1;
    }

    return currentOffsetTop / this.#maxOffsetTop;
  }

  private processBackgroundPosition(currentProgress: number) {
    let className = "";

    if (currentProgress === 0) {
      className = "is-background-top";
    } else if (currentProgress === 1) {
      className = "is-background-bottom";
    } else {
      className = "is-background-fixed";
    }

    this.#element.classList.remove(
      "is-background-top",
      "is-background-bottom",
      "is-background-fixed"
    );
    this.#element.classList.add(className);
  }

  setProgress(progress: number) {
    this.#currentProgress = progress;
  }

  setActiveIndex(index: number) {
    this.#activeIndex = index;
  }

  get element() {
    return this.#element;
  }

  get currentProgress() {
    return this.#currentProgress;
  }

  get slideItems() {
    return this.#slideItems;
  }

  get navItems() {
    return this.#navItems;
  }

  get navArrows() {
    return this.#navArrows;
  }

  get activeIndex() {
    return this.#activeIndex;
  }

  get maxOffsetTop() {
    return this.#maxOffsetTop;
  }

  get currentViewport() {
    return this.#currentViewport;
  }

  get containerElement() {
    return this.#containerElement;
  }

  get headerHeight() {
    return this.#headerHeight;
  }

  get intersectionObserver() {
    return this.#intersectionObserver;
  }

  get paginationScrollAnimator() {
    return this.#paginationScrollAnimator;
  }

  get sectionMenu() {
    return this.#sectionMenu;
  }

  get numberItems() {
    return this.#numberItems;
  }

  get contentRect() {
    return this.#contentRect;
  }

  get contentElement() {
    return this.#contentElement;
  }

  get containerRect() {
    return this.#containerRect;
  }

  get sentinel() {
    return this.#sentinel;
  }

  get scrollOutside() {
    return this.#scrollOutside;
  }

  get backgroundAnimator() {
    return this.#backgroundAnimator;
  }

  get itemMovingAnimator() {
    return this.#itemMovingAnimator;
  }
}

document.querySelectorAll<HTMLElement>(".story-block").forEach((element) => {
  const instance = new StoryBlock(element);

  instance.init();
});

export default StoryBlock;
