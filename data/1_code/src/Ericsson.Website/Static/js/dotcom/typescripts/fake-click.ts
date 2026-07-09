import BlockTrackingService from "./helpers/blockTrackingService";

const fakeClick = {
  items: document.querySelectorAll<HTMLDivElement>('.fake-click'),
  init() {
    this.addEventListener();
  },
  addEventListener() {
    [].forEach.call(this.items, (item: HTMLDivElement) => {
      item.addEventListener('click', this.handleClick.bind(this));
    });
  },
  handleClick(event: MouseEvent) {
    const item = event.currentTarget as HTMLDivElement;
    const href = item.dataset.href;

    if(!href) return;

    const anchor = document.createElement('a');
    
    anchor.href = href;

    BlockTrackingService.sendClickEvent(item.closest<HTMLElement>('div.block'), href);

    setTimeout(() => {
      anchor.dispatchEvent(new MouseEvent('click', event));
    }, 300);
  },
};

fakeClick.init();
