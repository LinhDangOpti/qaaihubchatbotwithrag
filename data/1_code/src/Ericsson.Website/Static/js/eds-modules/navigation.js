/* eslint-disable semi */
/* eslint-disable comma-dangle */
/* eslint-disable indent */
import A150 from './a150';

const Navigation = {
  header: null,
  body: null,
  eNavToggle: null,
  mainMenuNext: null,
  mainMenuPrev: null,
  subMenuNext: null,
  subMenuPrev: null,
  toggleMenuMobile: null,
  backdrop: null,

  offsetItem: null,
  offsetToggle: null,
  menuClose: null,
  tabToggle: null,
  tabContent: null,
  mainMenuItem: null,

  scripts: [],
  mobileScripts: [],
  desktopScripts: [],

  breakpoint: 1152,

  // ----------------------------------------------------

  addEventListeners(element, action, callback) {
    element.addEventListener(action, callback, false);
    this.scripts.push({ action, element, callback });
  },

  destroy() {
    this.scripts.forEach(({ action, element, callback }) => {
      element.removeEventListener(action, callback);
    });
    this.scripts = [];
  },

  // ----------------------------------------------------

  mobileAddEventListeners(element, action, callback) {
    element.addEventListener(action, callback, false);
    this.mobileScripts.push({ action, element, callback });
  },
  mobileRemoveEventListeners() {
    this.mobileScripts.forEach(({ action, element, callback }) => {
      element.removeEventListener(action, callback);
    });
    this.mobileScripts = [];
  },
  desktopAddEventListeners(element, action, callback) {
    element.addEventListener(action, callback, false);
    this.desktopScripts.push({ action, element, callback });
  },
  desktopRemoveEventListeners() {
    this.desktopScripts.forEach(({ action, element, callback }) => {
      element.removeEventListener(action, callback);
    });
    this.desktopScripts = [];
  },

  // ----------------------------------------------------
  // Offset menu and Push-pull styled menu
  // (Mobile only)

  mobileMenuNavigate(){
    this.mainMenuNext.forEach((item) => {
      this.mobileAddEventListeners(item, 'click', (e) => {
        e.preventDefault();
        item.closest('.e-main-menu__item').classList.toggle('open--sub-menu');
      });
    });
    this.mainMenuPrev.forEach((item) => {
      this.mobileAddEventListeners(item, 'click', (e) => {
        e.preventDefault();
        item.closest('.e-main-menu__item').classList.toggle('open--sub-menu');
      });
    });
    this.subMenuNext.forEach((item) => {
      this.mobileAddEventListeners(item, 'click', (e) => {
        e.preventDefault();
        item.closest('.e-sub-menu__item').classList.toggle('open--nested-menu');
      });
    });
    this.subMenuPrev.forEach((item) => {
      this.mobileAddEventListeners(item, 'click', (e) => {
        e.preventDefault();
        item.closest('.e-sub-menu__item').classList.toggle('open--nested-menu');
      });
    });

    this.mobileAddEventListeners(this.toggleMenuMobile, 'click', (e) => {
      e.preventDefault();
      this.offsetItem.forEach((item) => {
        item.classList.remove('open--offset-menu');
      });
      document.querySelectorAll('.open--sub-menu').forEach((item) => {
        item.classList.remove('open--sub-menu');
      });
      document.querySelectorAll('.open--nested-menu').forEach((item) => {
        item.classList.remove('open--nested-menu');
      });

      this.body.classList.toggle('menu--open');
      if(this.body.classList.contains('menu--open') && !this.backdrop.classList.contains('show')){
        this.backdrop.classList.add('show');
      }else if(!this.body.classList.contains('menu--open')){
        this.backdrop.classList.remove('show');
      }
    });
  },

  // ----------------------------------------------------
  // Open menu by click on level 1 items
  // (Desktop only)

  desktopMenuDropdown(){
    this.mainMenuItemTitle.forEach((itemTitle) => {
      this.desktopAddEventListeners(itemTitle, 'click', (e) => {
        const itemWrapper = itemTitle.closest('.e-main-menu__item');
        if(itemWrapper.classList.contains('has--sub-menu')){
          e.preventDefault();
          if(itemWrapper.classList.contains('open--sub-menu')){
            this.closeAllMenu();
          }else{
            this.closeAllMenu();
            itemWrapper.classList.add('open--sub-menu');
            this.backdrop.classList.add('show');
            itemWrapper.ariaExpanded = 'true';
          }
        }
      });
    });
  },

  // ----------------------------------------------------
  // Click to open search
  // (Desktop only)

  openSearch(event) {
    const inputWidth = document.querySelector('.e-header__center').offsetWidth;
    if (event.target.classList.contains('close')) {
      this.header.classList.remove('open-search');
      const [searchToggleBtn] = this.searchToggle.getElementsByClassName('search__toggle-btn');
			const [searchField] = this.searchToggle.getElementsByClassName('input-field');
      const [searchResult] = this.searchToggle.getElementsByClassName('sac-results');
			searchField.value = '';
      searchToggleBtn.focus();
      searchResult.classList.remove('active');
      return;
    }

    if (!this.searchToggle.classList.contains('open')) {
      this.header.classList.add('open-search');
      this.header.style.setProperty('--search-input-width', inputWidth + 'px');
      const [searchField] = this.searchToggle.getElementsByClassName('input-field');
      searchField.focus();
    }
  },

  // ----------------------------------------------------
  // Handler for Tabular content
  // (Desktop only)

  tabularHandler(){
    if(this.header.querySelectorAll('.e-tab-menu').length < 1) 
      return;
    
    this.header.querySelectorAll('.e-tab-menu .open--nested-menu').forEach((item) => {
      this.setTabContentHeight(item);
      this.setTabFeaturesVisibility(item);
    });
    this.tabToggle.forEach((btn) => {
      this.desktopAddEventListeners(btn, 'click', (e) => {
        const wrapper = btn.closest('.e-tab-menu').querySelectorAll(' .has--nested-menu');

        e.preventDefault();
        e.stopPropagation();
        
        wrapper.forEach((li) => {
          li.classList.remove('open--nested-menu');
          li.ariaExpanded = 'false';
        });
        btn.closest('.has--nested-menu').classList.add('open--nested-menu');
        btn.closest('.has--nested-menu').ariaExpanded = 'true';
        this.setTabContentHeight(btn);
        this.setTabFeaturesVisibility(btn);
      });
    });
  },

  // ----------------------------------------------------
  // Set height for ".e-tab-content"
  // (Desktop only)

  setTabContentHeight(openedItem){
    const tabContentArea = openedItem.closest('.e-main-menu__item').querySelector('.e-tab-content'),
      nestedMenu = openedItem.closest('.e-sub-menu__item').querySelectorAll('.e-nested-menu, .e-nested-features');
    let nestedListHeight = 0;

    if(tabContentArea === null) 
      return;

    nestedMenu.forEach(menu => nestedListHeight = menu.clientHeight > nestedListHeight ? menu.clientHeight : nestedListHeight );

    tabContentArea.style.height = window.innerWidth >= this.breakpoint ? nestedListHeight + 'px' : 'auto';
  },

  // ----------------------------------------------------
  // Set display for ".e-features" to prevent features and list overlapping
  // (Desktop only)

  setTabFeaturesVisibility(openedItem){
    const featureItems = openedItem.closest('.e-main-menu__sub').querySelector(':scope > .e-features'),
      nestedMenu = openedItem.closest('.e-sub-menu__item').querySelectorAll('.e-nested-menu, .e-nested-features'),
      nestedFeatures = openedItem.closest('.e-sub-menu__item').querySelectorAll('.e-nested-features');

    if(featureItems === null) 
      return;

    if(nestedFeatures.length > 0 || nestedMenu.length > 2) featureItems.classList.add('d-none');
    else featureItems.classList.remove('d-none');
  },

  // ----------------------------------------------------
  // Re-active first tab item when 'open--nested-menu' class is removed
  // (Desktop only)

  makeFirstTabActive(){
    if(this.header.querySelectorAll('.e-tab-menu').length < 1) 
      return;
    
    document.querySelectorAll('.e-tab-menu .open--nested-menu').forEach((item) => {
      item.classList.remove('open--nested-menu');
      item.ariaExpanded = 'false';
    });
    if (window.innerWidth >= this.breakpoint) {
      document.querySelectorAll('.e-tab-menu .e-sub-menu__item:first-child').forEach((item) => {
        item.classList.add('open--nested-menu');
        item.ariaExpanded = 'true';
        this.setTabContentHeight(item);
        this.setTabFeaturesVisibility(item);
      });
    }
  },

  // ----------------------------------------------------
  // Offset right-menu
  // (All devices)

  offsetMenuHanlder(){
    this.offsetToggle.forEach((item) => {
      this.addEventListeners(item, 'click', (e) => {
        const offsetItem = item.closest('.offset-item');
        e.preventDefault();
        this.body.classList.remove('menu--open');
        this.mainMenuItem.forEach((item) => {
          item.classList.remove('open--sub-menu');
          item.ariaExpanded = 'false';
        });
        
        if(offsetItem.classList.contains('open--offset-menu')){
          this.offsetItem.forEach((item) => {
            item.classList.remove('open--offset-menu');
            item.ariaExpanded = 'false';
          });
        }else{
          this.offsetItem.forEach((item) => {
            item.classList.remove('open--offset-menu');
            item.ariaExpanded = 'false';
          });
          offsetItem.classList.add('open--offset-menu');
          offsetItem.ariaExpanded = 'true';
        }
        
        if(offsetItem.classList.contains('open--offset-menu') && !this.backdrop.classList.contains('show')){
          this.backdrop.classList.add('show');
        }else if(!offsetItem.classList.contains('open--offset-menu')){
          this.backdrop.classList.remove('show');
        }
      });
    });
    this.offsetClose.forEach((item) => {
      this.addEventListeners(item, 'click', (e) => {
        e.preventDefault();
        this.closeAllMenu();
      });
    });
  },

  // ----------------------------------------------------
  // Keyboard navigation
  // (Desktop only)

  keyboardControl(){
    const level1Items = Array.from(this.header.querySelectorAll('.e-main-menu__item .e-main-menu__link:not(.link--sub), .e-header__item-top, .search__toggle-btn, .e-header__logo'));
    const level2Items = Array.from(this.header.querySelectorAll('.e-main-menu__inner a:not(.link--sub), .menu-close, .e-tab-menu .menu-navigate-icon--next, .offset-menu__wrap a, .offset-menu__wrap button, .offset-menu__wrap input, .offset-menu__wrap select'));
    const subMenuToggle = Array.from(this.header.querySelectorAll('.e-main-menu__item.has--sub-menu .e-main-menu__link:not(.link--sub)'));
    const offSetMenuToggle = Array.from(this.header.querySelectorAll('.offset-toggle'));
    const allItems = Array.from(this.header.querySelectorAll('a, button, .dropdown select, .search__input'));

    const AL = 'ArrowLeft',
      AR = 'ArrowRight',
      AU = 'ArrowUp',
      AD = 'ArrowDown',
      SP = 'Space',
      ET = 'Enter';

    let position = {
      level: 0,
      level1Position: 0,
      level2Column: 0,
      level2PositionInColumn: 0
    }

    const openSubmenu = (element) => {
      element.closest('.e-main-menu__item').classList.add('open--sub-menu');

      // focus
      const focusElement = element.closest(".e-main-menu__item").querySelectorAll("a.e-sub-menu__link, button.e-sub-menu__next, a.menu-item-link");

      for(let i = 0; i < focusElement.length; i++) {
        const style = window.getComputedStyle(focusElement[i]);

        if(style.display !== 'none' && style.visibility !== 'hidden') {
          focusElement[i].focus();
          break;
        }
      }

      this.backdrop.classList.add('show');
    }

    const openOffsetmenu = (element) => {
      element.closest('.offset-item').querySelector('.offset-menu__wrap').querySelectorAll('a, button, input')[0].focus();
    }

    const isHidden = (element) => {
      return (element.offsetParent === null)
    }

    const getNextIndex = (array, order, direction) => {
      const currentParentTitle = array[order].closest('.e-sub-menu__title');

      if(direction === AD && array[order].closest('.e-tab-menu') && currentParentTitle) {
        for(let index = order + 1; index < array.length; index++) {
          if(array[index].closest('.e-sub-menu__title') && currentParentTitle !== array[index].closest('.e-sub-menu__title')) {
            return index;
          }
        }

        return order;
      }

      return order + 1;
    };

    const getPrevIndex = (array, order, direction) => {
      const currentParentTitle = array[order].closest('.e-sub-menu__title');

      if(direction === AU && array[order].closest('.e-tab-menu') && currentParentTitle) {
        for(let index = order - 1; index >= 0; index--) {
          if(array[index].closest('.e-sub-menu__title') && currentParentTitle !== array[index].closest('.e-sub-menu__title')) {
            const focusItem = array[index].closest('.e-sub-menu__title').querySelector('.menu-item-link');
            const focusItemIndex = array.indexOf(focusItem);
            
            return focusItemIndex >= 0 ? focusItemIndex : index;
          }
        }

        return order;
      }

      return order - 1;
    };

    // move submenu title tab menu focus 
    const movePreviousSubmenuTitleTabMenuFocus = (item) => {
      const previousElement = item.previousElementSibling;

      if(previousElement && previousElement.classList.contains('menu-item-link')) {
        previousElement.focus();
      }
    };

    // move submenu title normal menu focus
    const movePreviousSubmenuTitleNormalMenuFocus = (item) => {
      const submenuWrapper = item.closest('.e-sub-menu');

      if(!submenuWrapper) {
        return;
      }

      const previousWrapper = submenuWrapper.previousElementSibling;

      if(!previousWrapper) {
        return;
      }

      const focusItem = previousWrapper.querySelector('.menu-item-link');

      if(!focusItem) {
        return;
      }

      focusItem.focus();
    };

    // move submenu title focus
    const movePreviousSubmenuTitleFocus = (item) => {
      const tabMenu = item.closest('.e-tab-menu');

      if(tabMenu) {
        movePreviousSubmenuTitleTabMenuFocus(item);
      } else {
        movePreviousSubmenuTitleNormalMenuFocus(item);
      }
    };

    // move nested menu normal menu focus
    const movePreviousNestedMenuNormalMenuFocus = (item) => {
      const submenu = item.closest('.e-sub-menu');

      if(!submenu) {
        return;
      }

      const previousElement = submenu.previousElementSibling;

      if(!previousElement) {
        return;
      }

      const focusItem = previousElement.querySelector('.menu-item-link');

      if(!focusItem) {
        return;
      }

      focusItem.focus();
    };

    // move submenu title tab menu focus
    const moveSubMenuTitleTabMenuFocus = (item) => {
      const submenuItem = item.closest('.e-sub-menu__item');

      if(!submenuItem) {
        return;
      }

      const submenuTitle = submenuItem.querySelector('.e-sub-menu__title');

      if(!submenuTitle) {
        return;
      }

      const focusItems = submenuTitle.querySelectorAll('.menu-item-link, button.e-sub-menu__next');

      if(!focusItems.length) {
        return;
      }

      focusItems[focusItems.length - 1].focus();
    };

    // move nested menu tab menu focus
    const moveNestedMenuTabMenuFocus = (nestedMenu) => {
      const focusItems = nestedMenu.querySelectorAll('.menu-item-link');

      if(!focusItems.length) {
        return;
      }

      focusItems[0].focus();
    };

    // move nested menu tab menu focus
    const movePreviousNestedMenuTabMenuFocus = (item) => {
      const nestedMenu = item.closest('.e-nested-menu');

      if(!nestedMenu) {
        return;
      }

      const previousNestedMenu = nestedMenu.previousElementSibling;

      if(!previousNestedMenu) {
        moveSubMenuTitleTabMenuFocus(item);

        return;
      }

      moveNestedMenuTabMenuFocus(previousNestedMenu);
    };

    // move nested menu focus
    const movePreviousNestedMenuFocus = (item) => {
      const tabMenu = item.closest('.e-tab-menu');

      if(tabMenu) {
        movePreviousNestedMenuTabMenuFocus(item);
      } else {
        movePreviousNestedMenuNormalMenuFocus(item);
      }
    };

    // move featured item focus
    const movePreviousFeaturedItemFocus = (item) => {
      const eFeatures = item.closest('.e-features');

      if(!eFeatures) {
        return;
      }

      const parentMenu = eFeatures.closest('.e-main-menu__item');

      if(!parentMenu) {
        return;
      }

      const allEFeatures = parentMenu.querySelectorAll('.e-features');
      const allNestedMenu = parentMenu.querySelectorAll('.e-sub-menu__item.open--nested-menu .e-nested-menu');
      let focusItem;

      // find e features index
      let eFeaturesIndex = 0;

      allEFeatures.forEach((element, index) => {
        if(element === eFeatures) {
          eFeaturesIndex = index;
        }
      });

      if(eFeaturesIndex) {
        focusItem = allEFeatures[allEFeatures - 1].querySelector('.menu-item-link');
      } else {
        focusItem = allNestedMenu[allNestedMenu.length - 1].querySelector('.menu-item-link');
      }

      focusItem && focusItem.focus();
    };

    // move previous wrapper focus
    const movePreviousFocus = (item) => {
      const submenuTitle = item.closest('.e-sub-menu__title');
      const nestedMenu = item.closest('.e-nested-menu');
      const featuredItem = item.closest('.e-feature-item');

      if(submenuTitle) {
        movePreviousSubmenuTitleFocus(item);
      } else if(nestedMenu) {
        movePreviousNestedMenuFocus(item);
      } else if(featuredItem) {
        movePreviousFeaturedItemFocus(item);
      }
    };

    // move next submenu title normal menu focus
    const moveNextSubmenuTitleNormalMenuFocus = (item) => {
      const submenuWrapper = item.closest('.e-sub-menu');

      if(!submenuWrapper) {
        return;
      }

      const nextWrapper = submenuWrapper.nextElementSibling ;

      if(!nextWrapper) {
        return;
      }

      const focusItem = nextWrapper.querySelector('.menu-item-link');

      if(!focusItem) {
        return;
      }

      focusItem.focus();
    }

    // move next submenu title tab menu focus
    const moveNextSubmenuTitleTabMenuFocus = (item) => {
      const nextElement = item.nextElementSibling;

      if(nextElement) {
        nextElement.focus();

        return;
      }

      const subMenuItem = item.closest('.e-sub-menu__item');
      const focusItem = subMenuItem.querySelector('.e-nested-menu .menu-item-link');

      focusItem && focusItem.focus();
    };

    // move next submenu title focus
    const moveNextSubmenuTitleFocus = (item) => {
      const tabMenu = item.closest('.e-tab-menu');

      if(tabMenu) {
        moveNextSubmenuTitleTabMenuFocus(item);
      } else {
        moveNextSubmenuTitleNormalMenuFocus(item);
      }
    }

    // move next e features focus
    const moveEFeaturesFocus = (item) => {
      const parentMenu = item.closest('.e-main-menu__item');

      if(!parentMenu) {
        return;
      }

      const allEFeatures = parentMenu.querySelectorAll('.e-features');

      if(!allEFeatures.length) {
        return;
      }

      const focusItem = allEFeatures[0].querySelector('.menu-item-link');

      focusItem && focusItem.focus();
    }

    // move next nested menu tab menu focus
    const moveNextNestedMenuTabMenuFocus = (item) => {
      const nestedMenu = item.closest('.e-nested-menu');

      if(!nestedMenu) {
        return;
      }

      const nextNestedMenu = nestedMenu.nextElementSibling;

      if(!nextNestedMenu) {
        moveEFeaturesFocus(item);

        return;
      }

      moveNestedMenuTabMenuFocus(nextNestedMenu);
    };

    // move next nested menu normal menu focus
    const moveNextNestedMenuNormalMenuFocus = (item) => {
      const submenu = item.closest('.e-sub-menu');

      if(!submenu) {
        return;
      }

      const nextElement = submenu.nextElementSibling;

      if(!nextElement) {
        return;
      }

      const focusItem = nextElement.querySelector('.menu-item-link');

      if(!focusItem) {
        return;
      }

      focusItem.focus();
    };

    // move next nested menu focus
    const moveNextNestedMenuFocus = (item) => {
      const tabMenu = item.closest('.e-tab-menu');

      if(tabMenu) {
        moveNextNestedMenuTabMenuFocus(item);
      } else {
        moveNextNestedMenuNormalMenuFocus(item);
      }
    };

    // move next wrapper focus
    const moveNextFocus = (item) => {
      const submenuTitle = item.closest('.e-sub-menu__title');
      const nestedMenu = item.closest('.e-nested-menu');

      if(submenuTitle) {
        moveNextSubmenuTitleFocus(item);
      } else if(nestedMenu) {
        moveNextNestedMenuFocus(item);
      }
    };

    const moveFocus = (direction, array, order) => {
      let isVisible = false;
      let i = order;
      while(isVisible === false){
        if(direction === AD || direction === AR){
          i = getNextIndex(array, i, direction);
        }else if(direction == AU || direction === AL){
          i = getPrevIndex(array, i, direction);
        }
        isVisible = !isHidden(array[i]);
        if(isVisible){
          array[i].focus();
        }
      }
    }
    
    level1Items.forEach((item) => {
      this.desktopAddEventListeners(item, 'focusin', (e) => {
        this.closeAllMenu();
      });
      this.desktopAddEventListeners(item, 'keydown', (e) => {
        const order = level1Items.indexOf(document.activeElement),
          hasSubMenu = subMenuToggle.indexOf(item) > -1 ? true : false,
          hasOffsetMenu = offSetMenuToggle.indexOf(item) > -1 ? true : false,
          isLink = item.tagName === 'A' ? true : false;

        if(e.code === AL && order > 0){
          level1Items[order - 1].focus();
        }
        else if(e.code === AR){
          level1Items[order + 1].focus();
        } 
        else if((e.code === AD || e.code === SP) && hasSubMenu){
          e.preventDefault();
          openSubmenu(item);
        }else if(e.code === ET && !isLink && hasSubMenu){
          e.preventDefault();
          openSubmenu(item);
        }else if(e.code === AD && hasOffsetMenu){
          e.preventDefault();
          openOffsetmenu(item);
        }else if(e.code === 'Home'){
          e.preventDefault();
          level1Items[0].focus();
        }else if(e.code === 'End'){
          e.preventDefault();
          level1Items.at(-1).focus();
        }
          
      });
    });

    // level 2 items moves vertically and horizontally
    level2Items.forEach((item) => {
      this.desktopAddEventListeners(item, 'keydown', (e) => {
        const order = level2Items.indexOf(document.activeElement);
        const wrapper = item.closest('.e-main-menu__item');

        let itemsInWrapper = [];

        level2Items.forEach((item) => {
          if(item.closest('.e-main-menu__item') === wrapper) itemsInWrapper.push(item);
        });

        if(e.code === AU) {
          e.preventDefault();
          moveFocus(e.code, level2Items, order);
        } else if(e.code === AL) {
          e.preventDefault();

          movePreviousFocus(item);
        } else if(e.code === AD) {
          e.preventDefault();   
          moveFocus(e.code, level2Items, order);
        } else if(e.code === AR) {
          e.preventDefault();

          moveNextFocus(item);
        } else if(e.code === 'Home'){
          e.preventDefault();
          itemsInWrapper[0].focus();
        }else if(e.code === 'End'){
          e.preventDefault();
          itemsInWrapper.at(-1).focus();
        }
      });
    });

    // press Escape
    allItems.forEach((item) => {
      this.desktopAddEventListeners(item, 'keydown', (e) => {
        if(e.code === 'Escape') {
          e.preventDefault();
          this.refocusParent();
          this.closeAllMenu();
        }
      });
    });

    this.desktopAddEventListeners(document,'keydown', (e) => {
      if(e.code === 'Escape') {
        this.refocusParent();
        this.closeAllMenu();
      }
    });
  },

  refocusParent() {
    const currentMenuOpen = document.querySelector('.e-main-menu__item.open--sub-menu');

    if(!currentMenuOpen) {
      return;
    }

    const focusLink = currentMenuOpen.querySelector('.e-main-menu__link');

    if(!focusLink) {
      return;
    }

    focusLink.focus();
  },

  // ----------------------------------------------------
  // Backdrop click
  // (All devices)

  backdropClick(){
    this.backdrop.addEventListener('click', (e) => {
      e.preventDefault();
      this.closeAllMenu();
    });
  },

  // ----------------------------------------------------
  // Close menu click
  // (All devices)

  closeMenuClick(){
    this.menuClose.forEach((item) => {
      this.addEventListeners(item, 'click', (e) => {
        e.preventDefault();
        e.stopPropagation();
        this.closeAllMenu();
      });
    });
  },

  // ----------------------------------------------------
  // Close all menu

  closeAllMenu(){
    this.body.classList.remove('menu--open');
    this.header.classList.remove('open-search');
    this.mainMenuItem.forEach((item) => {
      item.classList.remove('open--sub-menu');
      item.ariaExpanded = 'false';
    });
    this.offsetItem.forEach((item) => {
      item.classList.remove('open--offset-menu');
      item.ariaExpanded = 'false';
    });
    this.backdrop.classList.remove('show');
  },

  // ----------------------------------------------------
  
  eHeaderOnResize(){
    this.closeAllMenu();
    this.makeFirstTabActive();
    this.mobileRemoveEventListeners();
    this.desktopRemoveEventListeners();
  },
  eHeaderOnInit(){
    if (window.innerWidth >= this.breakpoint) {
      this.desktopMenuDropdown();
      this.tabularHandler();
      this.keyboardControl();
    }else{
      this.mobileMenuNavigate();
    }
  },

  // ----------------------------------------------------
  // Init

  init() {
    this.body =             document.body;
    this.header =           document.querySelector('.e-header');
    this.page =             document.getElementById('page');
    
    if(!this.header) return;

    this.searchToggle =     document.getElementById('search-holder');
    this.toggleMenuMobile = document.getElementById('eHeader-MenuToggle');

    this.mainMenuNext =     this.header.querySelectorAll('.e-main-menu__next');
    this.mainMenuPrev =     this.header.querySelectorAll('.e-main-menu__prev');
    this.subMenuPrev =      this.header.querySelectorAll('.e-sub-menu__next');
    this.subMenuNext =      this.header.querySelectorAll('.e-sub-menu__prev');

    this.mainMenuItem =       this.header.querySelectorAll('.e-main-menu > .e-main-menu__item');
    this.mainMenuItemTitle =  this.header.querySelectorAll('.e-main-menu > .e-main-menu__item > .e-main-menu__title');

    this.backdrop =     this.header.querySelector('.e-header__backdrop');
    this.menuClose =    this.header.querySelectorAll('.menu-close');

    this.offsetItem =   this.header.querySelectorAll('.offset-item');
    this.offsetToggle = this.header.querySelectorAll('.offset-toggle');
    this.offsetClose =  this.header.querySelectorAll('.offset-close');

    this.tabToggle =    this.header.querySelectorAll('.e-tab-menu .e-sub-menu__next');
    this.tabContent =   this.header.querySelectorAll('.e-tab-menu .has--nested-menu');

    let windowWidth = window.innerWidth;

    // on init (All devices)
    this.offsetMenuHanlder();
    this.backdropClick();
    this.closeMenuClick();
    if(this.searchToggle){
      this.addEventListeners(this.searchToggle, 'click', event => this.openSearch(event));
    }
    
    // on init (Selected devices)
    this.eHeaderOnInit();

    // on resize
    window.addEventListener("resize", () => {
      let width = window.innerWidth;
      if (width !== windowWidth) {
        windowWidth = width;
        this.eHeaderOnResize();
        this.eHeaderOnInit();
      }
    });

    // a150
    this.a150();
  },

  // ----------------------------------------------------
  // A150
  a150() {
    const banner = document.querySelector('.a150-banner');
    const promoLinks = document.querySelectorAll('.a150-item');
    const bannerHeight = 136;

    let isPlaying = false;
    let lastState = false;

    if(!banner) Navigation.body.style.setProperty('--inset-top', '0px');

    // if(promoLinks.length > 0) this.header.classList.add('has-a150-link');

    const fixHeaderToTop = (isFixed = true) => {
      const insetTop = window.scrollY > bannerHeight ? 0 : bannerHeight - window.scrollY;
      Navigation.body.style.setProperty('--inset-top', insetTop + 'px');
      
      if (isFixed)
        Navigation.header.classList.add('fixed-top');
      else
        Navigation.header.classList.remove('fixed-top');
    };

    const bannerVisibility = (isVisible = true) => {
      if (!banner) return;

      if (isVisible)
        banner.classList.add('active');
      else
        banner.classList.remove('active');

      controlAnimation(banner.querySelector('.a150-logotype'), isVisible);
    };

    const promoLinkDisplay = (isActive = true) => {
      if (!promoLinks || promoLinks.length === 0) return;

      const logo = Navigation.header.querySelector('.e-header__logo');

      if(isActive)
        logo.classList.add('minimal');
      else
        logo.classList.remove('minimal');

      promoLinks.forEach(link => {
        if (isActive)
          link.classList.add('active');
        else
          link.classList.remove('active');

        const logotype = link.querySelector('.a150-logotype');
        controlAnimation(logotype, isActive);
      });
    };

    const toggleHeaderPosition = () => {
      if (window.scrollY > bannerHeight) {
        fixHeaderToTop(true);
        bannerVisibility(false);
        promoLinkDisplay(true);
      } else {
        fixHeaderToTop(false);
        bannerVisibility(true);
        promoLinkDisplay(false);
      }
    };

    const controlAnimation = (logotype, isActive = true) => {
      if (!logotype) return;
      // const canvas = logotype.querySelector('canvas');
      const img = logotype.querySelector('img');

      // if (canvas && canvas.classList.contains('show')) {
      //   if (isActive) {
      //     A150.startAnimation(canvas);
      //   } else {
      //     A150.stopAnimation(canvas);
      //   }
      //   return;
      // }

      if (img && img.dataset.gif && img.classList.contains('show')) {
        if (isPlaying !== lastState) {
          setTimeout(() => {
            isActive ? A150.startGif(img) : A150.stopGif(img);
          }, 200);
          lastState = isActive;
        }
        
      }
    };

    if (banner){
      toggleHeaderPosition();
      window.addEventListener('scroll', () => {
        toggleHeaderPosition();
        isPlaying = window.scrollY > bannerHeight;
      });
    }else{
      this.header.classList.remove('below-a150-banner');
      promoLinkDisplay(true);
    }
  }
};

export default Navigation;
