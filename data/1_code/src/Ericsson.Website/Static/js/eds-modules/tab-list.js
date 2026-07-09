const TabList = {
  tabGroups: [],
  focus: null,
  scripts: [],

  toggleTabs(tabTitle) {
    const tabId = tabTitle.dataset.tab;

    // get tab body
    let tabBody;
    const container = tabTitle.closest('.tabs');

    if(container) {
      const parentELem = container.parentElement ;

      parentELem && ( tabBody = parentELem.querySelector(`.${tabId}`) );
    }

    if(!tabBody) {
      tabBody = document.getElementById(tabId);
    }

    this.clearSiblings(tabBody);
    this.clearSiblings(tabTitle);
    tabBody.classList.add('selected');
    tabTitle.classList.add('selected');
  },

  addKeyboardNavigation() {
    this.addEventListeners(document, 'keyup', (event) => {
      event.stopPropagation();
      if (event.keyCode === 13 && this.focus) {
        this.toggleTabs(this.focus);
      }
    });
  },

  addEventListeners(element, action, callback) {
    element.addEventListener(action, callback, false);
    this.scripts.push({ action, element, callback });
  },

  clearSiblings(elem) {
    let sibling = elem.parentNode.firstChild;
    while (sibling) {
      if (sibling.nodeType === 1 && sibling !== elem) {
        sibling.classList.remove('selected');
      }
      sibling = sibling.nextSibling;
    }
  },

  init() {
    const tabTitles = Array.from(document.getElementsByClassName('tab-title'));
    tabTitles.forEach((tabTitle) => {
      this.addEventListeners(tabTitle, 'click', (event) => {
        event.stopPropagation();
        this.toggleTabs(tabTitle);
      });
      this.addEventListeners(tabTitle, 'focus', () => {
        this.focus = tabTitle;
      });
    });
    this.addKeyboardNavigation();
  },

  destroy() {
    this.scripts.forEach(({ action, element, callback }) => {
      element.removeEventListener(action, callback);
    });
  },
};

export default TabList;
