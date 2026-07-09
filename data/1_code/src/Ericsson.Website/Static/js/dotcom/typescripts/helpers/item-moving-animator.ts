import type StoryBlock from "../story-block";
import { DEVICES } from "./breakpoint";

const DISTANCE = 4;

class ItemMovingAnimator {
  isAnimating: boolean;
  parent: StoryBlock;
  currentPosition: number;
  positionTarget: number;
  speed: number;
  isFirstLoad: boolean;

  constructor(parent: StoryBlock) {
    this.parent = parent;
    this.isAnimating = false;
    this.positionTarget = 0;
    this.currentPosition = 0;
    this.speed = 0.08;
    this.isFirstLoad = false;
  }

  getSectionRange(idx: number) {
    const step = 1 / this.parent.slideItems.length;

    return [idx * step, (idx + 1) * step];
  }

  handleIntersect() {
    if(this.parent.currentViewport === DEVICES.MOBILE || this.parent.currentViewport === DEVICES.TABLET) {
      return;
    }
    
    this.positionTarget = this.parent.currentProgress;

    if (!this.isFirstLoad) {
      this.isFirstLoad = true;
      this.setItemPosition(this.positionTarget);
    }

    if (!this.isAnimating) {
      this.isAnimating = true;
      requestAnimationFrame(this.animate.bind(this));
    }
  }

  animate() {
    const newPosition = (this.currentPosition +
      (this.positionTarget - this.currentPosition) * this.speed);

    // only update if the translate have a space enough to animate
    if (Math.abs(newPosition - this.positionTarget) > 0.001) {
      this.setItemPosition(newPosition);

      this.currentPosition = newPosition;
    }

    // only call requestAnimationFrame if the translate is not reached the target
    if (Math.abs(this.currentPosition - this.positionTarget) > 0.001) {
      requestAnimationFrame(this.animate.bind(this));
    } else {
      this.currentPosition = this.positionTarget;
      this.isAnimating = false;
    }
  }

  setItemPosition(currentPosition: number) {
    this.parent.slideItems.forEach((item, index) => {
      const [start, end] = this.getSectionRange(index);
      const translateX = this.getItemTranslate(
        index,
        this.parent.activeIndex,
        start,
        end,
        currentPosition
      );
      const opacity = this.getItemOpacity(
        index,
        this.parent.activeIndex,
        start,
        end,
        currentPosition
      );

      item.style.setProperty("--translateX", `${translateX}%`);
      item.style.setProperty("--opacity", `${opacity}`);
    });
  }

  getItemOpacity(
    index: number,
    activeIndex: number,
    start: number,
    end: number,
    currentPosition: number
  ) {
    let opacity = 0;

    if (currentPosition >= start && currentPosition <= end) {
      const ratio = (currentPosition - start) / (end - start);

      // first item special case
      if (index === 0 && ratio <= 0.75) {
        opacity = 1;
      } else if (index == this.parent.slideItems.length - 1 && ratio >= 0.25) {
        // last item special case
        opacity = 1;
      } else if (ratio < 0.25) {
        opacity = ratio * 4;
      } else if (ratio > 0.75) {
        opacity = 1 - (ratio - 0.75) * 4;
      } else {
        opacity = 1;
      }
    }

    return opacity;
  }

  getItemTranslate(
    index: number,
    activeIndex: number,
    start: number,
    end: number,
    currentPosition: number
  ) {
    let translateX: number;

    if (currentPosition >= start && currentPosition <= end) {
      const center = (end + start) / 2;

      // first item special case
      if (index === 0 && currentPosition <= center) {
        translateX = 0;
      } else if (
        index == this.parent.slideItems.length - 1 &&
        currentPosition >= center
      ) {
        // last item special case
        translateX = 0;
      } else {
        translateX = (center - currentPosition) * DISTANCE * (DISTANCE * 2);
      }
    } else {
      translateX =
        !activeIndex && activeIndex !== 0
          ? DISTANCE * -1
          : DISTANCE;
    }

    return translateX;
  }
}

export default ItemMovingAnimator;
