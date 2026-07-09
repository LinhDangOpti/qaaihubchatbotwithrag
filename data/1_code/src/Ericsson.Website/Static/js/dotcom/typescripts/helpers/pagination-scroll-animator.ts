import type StoryBlock from "../story-block";

class PaginationScrollAnimator {
  positionTarget: number;
  currentPosition: number;
  speed: number;
  isAnimating: boolean;
  parent: StoryBlock;
  startTime: number;
  startPosition: number;
  distance: number;
  duration: number;
  startProgress: number;
  endProgress: number;

  constructor(parent: StoryBlock) {
    this.parent = parent;
    this.positionTarget = 0;
    this.currentPosition = 0;
    this.speed = 0.05;
    this.startTime = 0;
    this.startPosition = 0;
    this.distance = 0;
    this.duration = 1000;
    this.startProgress = 0;
    this.endProgress = 0;

    this.isAnimating = false;
  }

  runAnimation(index: number) {
    const [start, end] = this.parent.getSectionRange(index);
    this.startProgress = start;
    this.endProgress = end;
    this.positionTarget = (this.startProgress + this.endProgress) / 2;
    this.startTime = 0;
    this.startPosition = window.scrollY;
    this.distance =
      (this.positionTarget - this.parent.currentProgress) *
      this.parent.maxOffsetTop;

    requestAnimationFrame(this.animate.bind(this));
  }

  animate(timestamp: number) {
    if (!this.startTime) {
      this.startTime = timestamp;
    }

    const elapsed = timestamp - this.startTime;
    const progress = Math.min(elapsed / this.duration, 1);
    const easedProgress = this.easeInOutCubic(progress);

    const newPosition = this.startPosition + this.distance * easedProgress;

    // only update if the translate have a space enough to animate
    if (Math.abs(newPosition - this.currentPosition) >= 1) {
      this.runAnotherAnimation(newPosition, easedProgress);

      this.currentPosition = newPosition;
    }

    if (progress < 1) {
      requestAnimationFrame(this.animate.bind(this));
    }
  }

  runAnotherAnimation(newPosition: number, easedProgress: number) {
    if (
      !this.parent.scrollOutside.progressBeforeOutSide &&
      this.parent.currentProgress > 0 &&
      this.parent.currentProgress < 1
    ) {
      window.scrollTo(0, newPosition);

      return;
    }

    // manual call other animators
    const startProgress = this.parent.scrollOutside.progressBeforeOutSide || this.parent.currentProgress;
    const progress = startProgress + (this.positionTarget - startProgress) * easedProgress;
    this.parent.setProgress(progress);
    this.parent.sentinel.updateActiveIndex();
    this.parent.sentinel.setActiveSlide();
    this.parent.backgroundAnimator.handleIntersect();
    this.parent.itemMovingAnimator.handleIntersect();
    this.parent.scrollOutside.progressBeforeOutSide = progress;
  }

  easeInOutCubic(t: number) {
    return t < 0.5 ? 4 * t * t * t : 1 - Math.pow(-2 * t + 2, 3) / 2;
  }
}

export default PaginationScrollAnimator;
