const Pagination = {
  pageList: null,
  pages: [],
  activePage: null,
  right: null,
  left: null,
  pageCount: 0,
  activeID: 0,
  listeners: [],
  desktopItemCount: 7,
  mobileItemCount: 5,
  shownItems: null,

  init(paginationID, pages, activeID = 1) {
    if (pages > 1) {
      this.shownItems = (window.innerWidth < 384) ? this.mobileItemCount : this.desktopItemCount;
      this.pageCount = pages;
      this.activeID = activeID;

      this.createPagination(paginationID);

      window.addEventListener('resize', () => {
        this.shownItems = (window.innerWidth < 384) ? this.mobileItemCount : this.desktopItemCount;
        this.updatePagination();
      }, false);
      this.listeners.push({ element: window, action: 'resize', event: () => {} });
      this.updatePagination();
    }
  },

  createPagination(paginationID) {
    const paginationHolder = document.getElementById(paginationID);
    const pageList = document.createElement('ul');
    pageList.classList.add('pagination');
    paginationHolder.appendChild(pageList);

    this.addArrow(pageList, 'left');
    this.concatPagination(pageList);
    this.addArrow(pageList, 'right');
  },

  addArrow(pageList, type) {
    this[type] = document.createElement('li');
    const icon = document.createElement('i');
    icon.classList.add('icon');
    this[type].dataset.value = type;
    icon.classList.add(`icon-arrow-${type}`);
    this[type].addEventListener('click', e => this.paginator(e));
    this.listeners.push({ element: this[type], action: 'click', event: e => this.paginator(e) });
    this[type].appendChild(icon);
    pageList.appendChild(this[type]);
  },

  shouldShow(pageID) {
    const offset = this.shownItems - 5; // first item, last item, 2 hidden items, current item
    if (
      pageID === 1 // This is the first item
      || Math.abs(pageID - this.activeID) <= (offset / 2) // This is an item within offset
      || ((this.activeID - (offset / 2) <= 3) // Current is close to the start...
      && (pageID <= offset + 3)) // ... and this is an item close to the start
      || ((this.activeID + (offset / 2) > this.pageCount - 3) // Current is close to the end...
      && (pageID > this.pageCount - (offset + 3))) // ... and this is an item close to the end
      || pageID === this.pageCount // This is the first item
      || this.pageCount <= this.shownItems // The amount of items is less than amount to show
    ) {
      return true;
    }
    return false;
  },

  updatePagination() {
    this.activePage.classList.remove('active');
    this.pages.forEach((page) => {
      const pageID = parseInt(page.dataset.value, 10);

      if (this.shouldShow(pageID)) {
        page.classList.remove('hidden');
      } else {
        page.classList.add('hidden');
      }
      if (pageID === this.activeID) {
        page.classList.add('active');
        this.activeID = pageID;
        this.activePage = page;
      }
    });

    this.left.classList.remove('disabled');
    this.right.classList.remove('disabled');
    if (this.activeID === 1) {
      this.left.classList.add('disabled');
    }
    if (this.activeID === this.pageCount) {
      this.right.classList.add('disabled');
    }
  },

  concatPagination(pageList) {
    for (let i = 1; i <= this.pageCount; i += 1) {
      const pageIndicator = document.createElement('li');

      if (!this.shouldShow(i)) {
        pageIndicator.classList.add('hidden');
      }
      pageIndicator.dataset.value = i;
      pageIndicator.addEventListener('click', e => this.paginator(e));
      this.listeners.push({
        element: pageIndicator,
        action: 'click',
        event: e => this.paginator(e),
      });
      if (i === this.activeID) {
        pageIndicator.classList.add('active');
        this.activePage = pageIndicator;
      }
      pageIndicator.innerText = `${i}`;
      this.pages.push(pageIndicator);
      pageList.appendChild(pageIndicator);
    }
  },

  paginator(event) {
    let activeID = parseInt(event.currentTarget.dataset.value, 10);
    if (event.currentTarget.dataset.value === 'right') {
      activeID = this.activeID + 1;
    } else if (event.currentTarget.dataset.value === 'left') {
      activeID = this.activeID - 1;
    }

    if (activeID > this.pageCount) {
      activeID = this.pageCount;
    } else if (activeID < 1) {
      activeID = 1;
    }

    this.activeID = activeID;

    this.updatePagination();
  },

  destroy() {
    this.listeners.forEach(({ element, action, event }) => {
      element.removeEventListener(action, event);
    });
  },
};

export default Pagination;
