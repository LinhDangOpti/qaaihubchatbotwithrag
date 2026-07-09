const NumberField = {
  buttons: null,
  input: null,
  scripts: [],
  value: 0,
  increment: 1,
  max: null,
  min: null,

  addEventListeners(element, action, callback) {
    element.addEventListener(action, callback, false);
    this.scripts.push({ action, element, callback });
  },

  handleChange() {
    this.value = Number(this.input.value) || 0;
  },

  handleBlur() {
    this.input.value = this.value;
  },

  handleClick(event) {
    const { target } = event;
    let tempValue = this.value;
    const residue = Math.abs(this.value % this.increment);
    if (target.classList.contains('icon-chevron-up')) {
      tempValue += this.increment - residue;
    } else {
      tempValue -= this.increment - residue;
    }
    tempValue = tempValue <= this.max ? tempValue : this.max;
    tempValue = tempValue >= this.min ? tempValue : this.min;
    this.value = tempValue;
    this.input.value = this.value;
  },

  init(spinner) {
    this.buttons = Array.from(spinner.getElementsByClassName('icon'));
    [this.input] = spinner.getElementsByTagName('input');
    this.value = Number(this.input.value);
    this.increment = Number(this.input.step);
    this.max = Number(this.input.max);
    this.min = Number(this.input.min);
    this.addEventListeners(this.input, 'change', this.handleChange.bind(this));
    this.addEventListeners(this.input, 'blur', this.handleBlur.bind(this));
    this.buttons.forEach((button) => {
      this.addEventListeners(button, 'click', this.handleClick.bind(this));
    });
  },

  destroy() {
    this.scripts.forEach(({ action, element, callback }) => {
      element.removeEventListener(action, callback);
    });
    this.scripts = [];
  },
};

const NumberFields = {
  spinners: null,

  init() {
    this.spinners = Array.from(document.getElementsByClassName('spinner'));
    this.spinners.forEach((spinner) => {
      NumberField.init(spinner);
    });
  },

  destroy() {
    this.spinners.forEach((spinner) => {
      spinner.destroy();
    });
  },
};

export default NumberFields;
