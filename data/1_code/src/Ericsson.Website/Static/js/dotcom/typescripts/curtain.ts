const Curtain = {
  selector: ".curtain-row",
  
  isMobile(): boolean {
    return window.innerWidth < 768;
  },

  init() {
    document.querySelectorAll<HTMLElement>(this.selector).forEach((row) => {
      this.setupRow(row);

      // add one resize observer 
      if (!row.dataset.observed) {
        const resizeObserver = new ResizeObserver(() => this.setupRow(row) );
        resizeObserver.observe(row);
        row.dataset.observed = "true";
      }
    });
  },

  setupRow(row: HTMLElement) {
    const isMobile = this.isMobile();
    const rowWidth = row.clientWidth;

    const extendedWidth = (2 / 3) * rowWidth - (isMobile ? 24 : 32);
    const collapsedWidth = (1 / 6) * rowWidth - (isMobile ? 16 : 32);
    const extendedHeight = isMobile ? (2 / 3) * extendedWidth : (1 / 2) * extendedWidth;
    const defaultRatio = isMobile ? 1.5 : 2;

    const items = row.querySelectorAll<HTMLElement>(".curtain-item");

    items.forEach((item) => {
      const mda = item.querySelector<HTMLElement>(".curtain-item__mda");
      const img = mda?.querySelector<HTMLImageElement>("img");
      const prv = item.querySelector<HTMLElement>(".curtain-item__prv");
      const fnl = item.querySelector<HTMLElement>(".curtain-item__fnl");

      // set size for image container
      if (mda) mda.style.height = `${extendedHeight}px`;

      // prevent image doesn't cover the whole area
      if (img) {
        if (img.complete) {
          this.setSize(item, img, extendedWidth, extendedHeight, defaultRatio);
        } else {
          img.onload = () => {
            this.setSize(item, img, extendedWidth, extendedHeight, defaultRatio);
          };
        }
      }

      if (prv) prv.style.width = `${collapsedWidth}px`;
      if (fnl) fnl.style.width = `${extendedWidth}px`;

      // set tabindex for a inside collapsed item
      const link = item.querySelector("a");
      if (link) link.setAttribute("tabindex", item.classList.contains("active") ? "0" : "-1");

      // prevent multiple events added
      if (!item.dataset.bound) {
        item.addEventListener("click", () => this.activateItem(row, item));
        item.addEventListener("keydown", (e) => {
          if (e.key === "Enter") this.activateItem(row, item);
        });
        item.dataset.bound = "true";
      }
    });
  },
  
  setSize(
    item: HTMLElement,
    img: HTMLImageElement,
    extendedWidth: number,
    extendedHeight: number,
    defaultRatio: number
  ){
    const ratio = img.naturalWidth / img.naturalHeight;

    if (ratio < defaultRatio) {
      const calcHeight = extendedWidth / ratio;
      item.style.setProperty("--image-width", `${extendedWidth}px`);
      item.style.setProperty("--image-height", `${calcHeight}px`);
    } else {
      const calcWidth = extendedHeight * ratio;
      item.style.setProperty("--image-width", `${calcWidth}px`);
      item.style.setProperty("--image-height", `${extendedHeight}px`);
    }
  },

  activateItem(row: HTMLElement, currentItem: HTMLElement){
    const items = row.querySelectorAll<HTMLElement>(".curtain-item");
    items.forEach((item) => {
      item.classList.remove("active");
      item.setAttribute("aria-expanded", "false");

      const link = item.querySelector("a");
      if (link) link.setAttribute("tabindex", "-1");
    });

    currentItem.classList.add("active");
    currentItem.setAttribute("aria-expanded", "true");

    const link = currentItem.querySelector("a");
    if (link) link.setAttribute("tabindex", "0");
  }
};

(function () {
  Curtain.init();
})();
