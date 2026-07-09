import type StoryBlock from "../story-block";

const SCROLLBAR_MARGIN = 10;

class StoryBlockScrollOutside {
  parent: StoryBlock;
  isScrollUp?: boolean;
  isMouseOver?: boolean;
  coordMouse?: { x: number; y: number; };
  progressBeforeOutSide?: number;
  oldContainerRect?: DOMRect;
  scrollbarWidth?: number;
  isMouseOverScrollbar?: boolean;
  mouseDown?: boolean;

  constructor(parent: StoryBlock) {
    this.parent = parent;
  }

  init() {
    this.attachEventListeners();
  }

  attachEventListeners() {
    document.addEventListener(
      "mousemove",
      this.handleMouseMove.bind(this)
    );
    document.addEventListener(
      "mousedown",
      this.handleMouseDown.bind(this)
    );
    document.addEventListener(
      "mouseup",
      this.handleMouseUp.bind(this)
    );
  }

  handleMouseDown(event: MouseEvent) {
    this.mouseDown = true;

    this.checkMouseOverScrollBar(event.clientX);
  }

  handleMouseUp() {
    this.isMouseOverScrollbar = false;
    this.mouseDown = false;
  }

  checkMouseOverScrollBar(clientX: number) {
    this.scrollbarWidth = this.getScrollbarWidth();

    if (this.scrollbarWidth && clientX >= (window.innerWidth - this.scrollbarWidth)) {
      this.isMouseOverScrollbar = true;
    } else if(!this.mouseDown) {
      this.isMouseOverScrollbar = false;
    }
  }

  handleMouseMove(event: MouseEvent) {
    // save coordinate mouse
    this.coordMouse = {
      x: event.clientX,
      y: event.clientY
    }

    this.checkMouseOverScrollBar(event.clientX);
  }

  checkIsMouseOver() {
    const slideGrid = this.parent.slideItems[this.parent.activeIndex].querySelector<HTMLElement>('.story-block__slide-grid');
    const rect = slideGrid?.getBoundingClientRect();

    if(!rect) {
      return false;
    }

    if (!this.coordMouse) {
      return true;
    }

    return this.coordMouse.x >= rect.left && this.coordMouse.x <= rect.right && this.coordMouse.y >= rect.top && this.coordMouse.y <= rect.bottom;
  }

  processScrollOutside(newProgress: number) {
    this.checkScrollDirection();
    this.isMouseOver = this.checkIsMouseOver();

    if(this.isMouseOver) {
      this.processScrollWhenMouseOver(newProgress);
    } else {
      this.processScrollWhenGoingOutSide(newProgress);
    }
  }

  checkScrollDirection() {
    if(!this.parent.containerRect) {
      return;
    }

    this.oldContainerRect ??= this.parent.containerRect;
    this.isScrollUp = Math.abs(this.oldContainerRect.top) > Math.abs(this.parent.containerRect.top);
    this.oldContainerRect = this.parent.containerRect;
  }

  processScrollWhenGoingOutSide(newProgress: number) {
    if (
      newProgress <= 0 ||
      newProgress >= 1 ||
      newProgress === this.parent.currentProgress
    ) {
      return;
    }

    // when mouse is not over scrollbar, we need to jump scroll to make sure we can scroll to the element above or below
    if(this.isMouseOverScrollbar) {
      this.processScrollbarOver();
    } else {
      this.jumpScroll(newProgress);
    }
  }

  processScrollbarOver() {
    this.progressBeforeOutSide = undefined;
  }

  jumpScroll(newProgress: number) {
    if(!this.progressBeforeOutSide) {
      this.progressBeforeOutSide = newProgress;
    }

    const currentOffsetTop = this.parent.maxOffsetTop * newProgress;

    // when scroll up we need to jump scroll to top to make sure we can scroll to the element above
    if (this.isScrollUp) {
      window.scrollBy(0, -currentOffsetTop);
      this.parent.sentinel.updateLayoutContent(0);
    } else {
      // when scroll down we need to jump scroll to bottom to make sure we can scroll to the element below
      window.scrollBy(0, this.parent.maxOffsetTop - currentOffsetTop);
      this.parent.sentinel.updateLayoutContent(1);
    }
  }

  processScrollWhenMouseOver(newProgress: number) {
    if(!this.parent.containerRect || !this.progressBeforeOutSide || newProgress <= 0 ||
      newProgress >= 1) {
      return;
    }

    // set progress inside 
    this.parent.setProgress(this.progressBeforeOutSide);

    const position = this.parent.containerRect.top + window.scrollY + this.progressBeforeOutSide * this.parent.maxOffsetTop;

    window.scrollTo(0, position);

    // reset progress
    this.progressBeforeOutSide = undefined;
  }
  
  shouldKeepProgress() {
    return !!this.progressBeforeOutSide;
  }

  getScrollbarWidth() {
    return window.innerWidth - document.documentElement.clientWidth + SCROLLBAR_MARGIN;
  }
}

export default StoryBlockScrollOutside;
