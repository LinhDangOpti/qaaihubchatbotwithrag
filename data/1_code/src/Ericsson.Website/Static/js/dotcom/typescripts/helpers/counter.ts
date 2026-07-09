/**
 * This class helps create an animation counter number for nodeDom based on content itself
 */
class Counter {
  readonly element: HTMLElement;
  private startTime!: number;
  private duration: number;
  private timePassed: number = 0;
  private originNumber: number;
  private checkHeight: () => void;

  // keep this property ro remove listener
  private scrollListener!: () => void;

  // keep this property ro remove animation frame
  private updateNumberTimer!: number;

  /**
   * @constructor
   * @param element HTMLElement
   */
  constructor(element: HTMLElement, checkHeight, duration: number = 2500) {
    this.element = element;
    this.duration = Number(this.element.dataset.duration) || duration;
    this.checkHeight = checkHeight;

    //we should replace special character in arabic language for avoid convert negative number issue
    const text = this.element.textContent ?? "";
    let value: string;
    if (text === "" || text === "0") {
      value = this.element.dataset.value ?? "";
    } else {
      value = text;
    }

    let originValue = value!.replace(/\u061C/g, "");

    this.originNumber = window.parseFloat(originValue || '');

    // set default value, it should be '0' value
    this.element.textContent = '0';

    // try to run counter if it's satisfaction or wait 
    this.runOrWait();

    // allow outer script interactive this object to scroll pause and play
    window.addEventListener('pauseMovingElemEvent', () => {
      this.pause();
    });
  }

  /**
   * run counter if it's in viewport
   * otherwise wait until it's in viewport, we don't use ObserverIntersection because this site is support for IOS 12 :(
   */
  runOrWait() {
    if(this.isInViewPort()) {
      this.run()
    } else {
      this.addScrollEvent();
    }
  }

  /**
   * Check element is in viewport
   * @param fullyInView boolean
   * @returns boolean
   */
  isInViewPort(fullyInView: boolean = false): boolean {
    const pageTop = window.scrollY;
    const pageBottom = pageTop + window.innerHeight;
    const elementTop = this.element.getBoundingClientRect().top + window.scrollY;
    const elementBottom = elementTop + this.element.offsetHeight;

    if (fullyInView === true) {
      return ((pageTop < elementTop) && (pageBottom > elementBottom));
    } else {
      return ((elementTop <= pageBottom) && (elementBottom >= pageTop));
    }
  }

  /**
   * Run counter
   */
  run() {
    this.startTime = Date.now();
    this.updateNumber();

    // if counter has been run, we don't need scroll event anymore
    this.removeScrollEvent();
  }

  /**
   * Update number
   */

  updateNumber() {
    const elapsedTime = Date.now() - this.startTime + this.timePassed;
    const progress = Math.min(1, elapsedTime / this.duration);

    const easingFn = (t: number) => {
      if (t < 0.5) {
        return Math.pow(2 * t, 1.5) / 2;
      } else {
        return 1 - Math.pow(2 * (1 - t), 8) / 2;
      }
    }

    const easedProgress = easingFn(progress);

    const newNumber = progress < 1
      ? Math.min(Math.ceil(easedProgress * this.originNumber), this.originNumber)
      : this.originNumber;

    this.element.textContent = `${this.formatNumber(newNumber)}`;

    // call parent method
    this.checkHeight();

    if(progress < 1) {
      this.updateNumberTimer = window.requestAnimationFrame(this.updateNumber.bind(this));
    }
  }

  /**
   * Wait element in viewport to run
   */
  waitElementInViewport() {
    if(this.isInViewPort()) {
      this.run();
    }
  }
  
  /**
   * add scroll event
   */
  addScrollEvent() {
    this.scrollListener = this.waitElementInViewport.bind(this);

    window.addEventListener('scroll', this.scrollListener);
  }
  
  /**
   * Remove scroll event
   */
  removeScrollEvent() {
    this.scrollListener && window.removeEventListener('scroll', this.scrollListener);
  }

  /**
   * pause counter
   */
  pause() {
    if(this.startTime) {
      this.timePassed += Date.now() - this.startTime;
    }

    // remove  scroll Event because we don't need it anymore
    this.removeScrollEvent();

    // stop update number
    this.updateNumberTimer && window.cancelAnimationFrame(this.updateNumberTimer);

    // highlight the last value instead of paused value
    setTimeout(() => this.element.textContent = `${this.formatNumber(this.originNumber)}`, 10);
  }

  /**
   * Format number by en-US
   * @param number 
   * @returns 
   */
  formatNumber(number: number) {
    return number.toLocaleString('en-US');
  }
}

export default Counter;

