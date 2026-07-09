const LeftMenu = {
  listeners: [],
  body: null,
  wrapper: null,
  toggleBtn: null,
  links: null,
  openLbl: null,
  closeLbl: null,
  nav: null,
  breakpoint: 1152,

  addEventListeners(element, action, callback) {
    element.addEventListener(action, callback, false);
    this.listeners.push({ action, element, callback });
  },

  init() {
    this.body = document.body;
    this.wrapper = document.querySelector('.left-menu__content');

    this.toggleBtn = document.querySelector('.left-menu .btn.toggle');
    this.openLbl = document.querySelector('.left-menu .btn.toggle .label-open');
    this.closeLbl = document.querySelector('.left-menu .btn.toggle .label-close');
    
    this.links = this.wrapper.querySelectorAll('a, .icon');
    this.setTabIndex();
    
    window.addEventListener("resize", () => {
      this.closeMenu();
    });

    this.nav = document.querySelector('.left-menu nav');
    this.addEventListeners(this.toggleBtn, 'click', () => {
      this.toggleMenuVisibility();
      if(this.wrapper.classList.contains('opened')){
        this.toggleBtn.focus();
      }
    });

    document.addEventListener("focusin", (event) => {
      this.handleFocusOut(event);
    });
  },

  setTabIndex() {
    this.links.forEach(link => {
      if (window.innerWidth < this.breakpoint && !this.wrapper.classList.contains('opened')) {
        link.tabIndex = -1;
      } else {
        link.tabIndex = 0;
      }
    });
  },

  toggleMenuVisibility(){
    if (this.toggleBtn.hasAttribute('aria-expanded')) {
      this.toggleBtn.removeAttribute('aria-expanded');
    } else {
      this.toggleBtn.setAttribute('aria-expanded', true);
    }
    this.toggleBtn.blur();
    this.openLbl.classList.toggle('hidden');
    this.closeLbl.classList.toggle('hidden');
    this.body.classList.toggle('left-menu--open');
    this.wrapper.classList.toggle('opened');

    this.setTabIndex();
  },

  handleFocusOut(event) {
    if (!this.wrapper.contains(event.target) && !this.toggleBtn.contains(event.target)) {
      this.closeMenu();
    }
  },

  closeMenu() {
    this.body.classList.remove('left-menu--open');
    this.wrapper.classList.remove('opened');
    this.openLbl.classList.remove('hidden');
    this.closeLbl.classList.add('hidden');
    this.toggleBtn.removeAttribute('aria-expanded');
    
    this.setTabIndex();
  },

  destroy() {
    this.listeners.forEach(({ element, action, event }) => {
      element.removeEventListener(action, event);
    });
  },
};

export default LeftMenu;
