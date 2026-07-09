import BlockTrackingService from "./helpers/blockTrackingService";

interface TrackingClickEventModel {
  countRunTime: number;
  timerId?: number;
  init: () => void;
  addClickEvent: () => void;
  handleClick: (event: MouseEvent) => void;
  includeIgnoreClasses: (anchor: HTMLElement) => boolean;
}

const ignoreClasses = [
  'modal__open'
];

const trackingClickEvent: TrackingClickEventModel = {
  countRunTime: 1,
  init() {
    this.timerId = window.setInterval(this.addClickEvent.bind(this), 1000);
  },
  addClickEvent() {
    this.countRunTime++;
    const anchors = document.querySelectorAll<HTMLAnchorElement>('div.block a[href]:not([href=""]):not([data-click-tracking])');

    anchors.forEach((anchor: HTMLAnchorElement) => {
      anchor.dataset.clickTracking = 'true';
      anchor.addEventListener('click', this.handleClick.bind(this));
    });

    if(this.countRunTime > 20) {
      window.clearInterval(this.timerId);
    }
  },
  handleClick(event: MouseEvent) {
    event.preventDefault();

    const anchor = event.currentTarget as HTMLAnchorElement;

    if(!anchor) {
      return;
    }

    const block = anchor.closest<HTMLDivElement>('div.block');

    if(!block) {
      return;
    }

    // check url is valid
    if(!anchor.protocol.includes('http')) {
      return;
    }

    // if the anchor is in ignore classes, do not open the link
    if (this.includeIgnoreClasses(anchor)) {
      return;
    }

    BlockTrackingService.sendClickEvent(block, anchor.href);

    // create fake click
    const fakeAnchor = document.createElement('a');
    
    fakeAnchor.target = anchor.target;
    fakeAnchor.href = anchor.href;
    setTimeout(() => {
      fakeAnchor.dispatchEvent(new MouseEvent('click', event));
    }, 300);
  },
  includeIgnoreClasses(anchor: HTMLElement) {
    return ignoreClasses.some((ignoreClass) => anchor.classList.contains(ignoreClass));
  }
};

trackingClickEvent.init();

export default trackingClickEvent;