import type StoryBlock from "../story-block";

class BackgroundAnimator {
  positionTarget: number;
  currentPosition: number;
  speed: number;
  isAnimating: boolean;
  parent: StoryBlock;
  isFirstLoad: boolean;

  constructor(parent: StoryBlock) {
    this.parent = parent;
    this.positionTarget = 0;
    this.currentPosition = 0;
    this.speed = 0.05;
    this.isFirstLoad = false;

    this.isAnimating = false;
  }

  handleIntersect() {
    this.positionTarget = this.parent.currentProgress;

    if (!this.isFirstLoad) {
      this.isFirstLoad = true;
      this.setPosition(this.positionTarget);
      return;
    }

    if (!this.isAnimating) {
      this.isAnimating = true;
      requestAnimationFrame(this.animate.bind(this));
    }
  }

  animate() {
    const newPosition = this.currentPosition +=
      (this.positionTarget - this.currentPosition) * this.speed;

      // only update if the translate have a space enough to animate
    if (Math.abs(newPosition - this.positionTarget) > 0.001) {
      this.setPosition(this.currentPosition);

      this.currentPosition = newPosition;
    }

    if (Math.abs(this.currentPosition - this.positionTarget) > 0.001) {
      requestAnimationFrame(this.animate.bind(this));
    } else {
      this.currentPosition = this.positionTarget;
      this.isAnimating = false;
    }
  }

  setPosition(position: number) {
    this.parent.element.style.setProperty(
        "--object-position",
        `${(position * 100).toFixed(3)}% ${(
          position * 100
        ).toFixed(3)}%`
      );
  }
}

export default BackgroundAnimator;
