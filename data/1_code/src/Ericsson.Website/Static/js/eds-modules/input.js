const InputValidation = {
  inputs: [],

  init(hasPattern, isRequired) {
    const inputs = document.getElementsByClassName('input-field');
    Array.from(inputs)
      .map((input) => {
        if (['number', 'tel'].includes(input.type)) {
          this.numberInput(input.parentElement);
        }
        return input;
      })
      .filter(input => (
        input.hasAttribute('pattern') === hasPattern
        && input.hasAttribute('required') === isRequired
      ))
      .forEach((input) => {
        input.addEventListener('blur', () => {
          input.classList.add('validate');
        });
        this.inputs.push({ action: 'blur', input });
      });
  },

  numberInput(element) {
    element.addEventListener('click', (e) => {
      if (e.target.localName !== 'div') {
        return;
      }
      const field = e.target.firstChild;
      const input = field.getBoundingClientRect();
      const width = input.right - e.clientX;
      const height = (input.top + input.height) - e.clientY;

      if (width > 0 && width < 20) {
        const value = parseInt(field.value, 10) || 0;
        const min = parseInt(field.min, 10) || 0;
        const max = parseInt(field.max, 10) || 100;
        const step = parseInt(field.step, 10) || 1;

        if (height < 18 && height > 0 && value > min) {
          field.value = value - step;
        } else if (height > 18 && height < 36 && value < max) {
          field.value = value + step;
        }
      }
    });
    this.inputs.push({ action: 'click', input: element });
  },

  destroy() {
    this.inputs.forEach(({ action, input }) => {
      input.removeEventListener(action, () => {
      });
    });
  },
};

export default InputValidation;
