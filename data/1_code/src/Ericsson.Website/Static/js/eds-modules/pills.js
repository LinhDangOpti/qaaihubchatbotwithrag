const Pills = {
  removablePills: [],
  scripts: [],

  addEventListeners(element, action, callback) {
    element.addEventListener(action, callback, false);
    this.scripts.push({ action, element, callback });
  },

  close(event, pill) {
    event.preventDefault();
    pill.parentNode.removeChild(pill);
  },

  init() {
    this.removablePills = Array.from(document.querySelectorAll('.pill.removable'));
    this.removablePills.forEach((pill) => {
      this.addEventListeners(pill, 'click', event => this.close(event, pill));
    });
  },

  destroy() {
    this.scripts.forEach(({ action, element, callback }) => {
      element.removeEventListener(action, callback);
    });
  },
};

export default Pills;
