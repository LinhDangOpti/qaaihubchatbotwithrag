/**
 * Class representing a select.
 * @class
 */
class Select {
  /**
   * Create a component.
   * @param {HTMLElement} element The DOM element to append the component.
   */
  constructor(element) {
    this.dom = {
      select: element,
      current: element.querySelector('.current-options'),
      input: element.querySelector('.current-options').children[0],
      selectOptions: element.querySelector('.options-list'),
      items: element.querySelectorAll('.item'),
      form: null,
    };

    this.events = {
      singleOption: new CustomEvent('singleOption', {
        detail: {
          selectedOptions: this.selectedOptions,
        },
      }),
    };

    this.listeners = {
      singleCurrentClick: () => this.toggleSelectOpt(),
      singleSelectOptionsClick: (evt) => this.onOptionClick(evt),
      singleSelectKeydown: (evt) => this.arrowKeyActions(evt),

      multiCurrentClick: () => this.toggleSelectOpt(),
      multiSelectOptionsChange: (evt) => this.onOptionClick(evt),
      multiSelectKeydown: (evt) => this.arrowKeyActions(evt),

      multiPillsCurrentClick: () => this.toggleSelectOpt(),
      multiPillsSelectOptionsChange: (evt) => this.onOptionClick(evt),
      multiPillsSelectQuerySelectorClick: (evt) => this.onPillClick(evt.target),
      multiPillsSelectKeydown: (evt) => this.arrowKeyActions(evt),

      inputSingleSelectOptionsClick: (evt) => this.onOptionClick(evt),
      inputSingleInputClick: () => {
        this.dom.select.classList.add('open');
        this.dom.select.classList.remove('closed');
      },
      inputSingleInputKeyup: () => this.filterOptions(),
      inputSingleSelectKeyup: (evt) => this.arrowKeyActions(evt),
      inputSingleIconClick: () => {
        this.dom.select.classList.toggle('open');
        this.dom.select.classList.toggle('closed');
      },

      inputMultiInputClick: () => {
        this.dom.select.classList.add('open');
        this.dom.select.classList.remove('closed');
      },
      inputMultiSelectOptionsChange: (evt) => this.onOptionClick(evt),
      inputMultiInputKeyup: (evt) => this.filterOptions(evt),
      // inputMultiSelectQuerySelectorClick: (evt) => this.removePill(evt),
      inputMultiSelectQuerySelectorClick: (evt) => this.onPillClick(evt.target),
      inputMultiSelectKeyup: (evt) => this.arrowKeyActions(evt),
      inputMultiIconClick: () => {
        this.dom.select.classList.toggle('open');
        this.dom.select.classList.toggle('closed');
      },
      scroll: () => {
        if (this.dom.select.classList.contains('open')) {
          this.optionsListPosition(this.dom.select);
        }
      },
      clickedOutside: ({ target }) => {
        if (!this.dom.select.contains(target)) {
          this.hideSelectOpt();

          if (this.dom.input && this.filteredOptions.length === 0) {
            this.dom.input.value = '';
            this.filterOptions();
            this.hideSelectOpt();
          } else if (this.selectedOptions.length === 0) {
            this.onResetForm();
          }
        }
      },
      resetForm: () => this.onResetForm(),
    };

    this.type = this.dom.select.getAttribute('data-type') || undefined;
    this.highlightIndex = -1;
    this.selectedOptions = [];
    this.filteredOptions = [];
  }

  /**
   * Initialize the component.
   * @public
   */
  init() {
    this.dom.form = this.dom.input ? this.dom.input.form : this.dom.current.form;
    this.render();
    this.disableState();
    this.addEventListeners();

    Array.from(this.dom.selectOptions.querySelectorAll('.item.active')).forEach((item) => {
      this.selectOption(item);
    });
  }

  /**
   * Destroy the component and associated events.
   * @public
   */
  destroy() {
    this.removeEventListeners();
  }

  /**
   * Generate custom select markup.
   *
   */
  render() {
    if (this.type === 'multi') {
      this.createCheckboxes();
    } else if (this.type === 'multi-pills' || this.type === 'input-multi') {
      this.dom.pillsContainer = document.createElement('div');

      this.dom.pillsContainer.classList.add('options_container');
      this.dom.select.appendChild(this.dom.pillsContainer);
      this.createCheckboxes();
    } else if (this.type === 'single' || this.type === 'input-single') {
      for (let i = 0; i < this.dom.items.length; i += 1) {
        if (this.isEllipsisActive(this.dom.items[i])) {
          this.dom.items[i].title = this.dom.items[i].textContent;
        }
      }
    } else {
      this.dom.select.innerHTML = `
        <div class="invalid_select">
          Invalid type
          <i class="icon icon-triangle-warning"></i>
        </div>`;
    }

    if (this.type === 'input-single' || this.type === 'input-multi') {
      const icon = document.createElement('i');
      icon.classList.add('icon', 'icon-chevron-down');
      this.dom.current.appendChild(icon);
    }

    // Requested in https://gitlab.internal.ericsson.com/ericsson-design-system/eds/issues/287
    if (this.dom.input) {
      this.dom.input.setAttribute('autocomplete', 'off');
    }

    this.dom.select.classList.add('closed');
  }

  /**
   * Apply disabled state to the custom select.
   *
   */
  disableState() {
    let disEl = null;

    if (this.dom.select.classList.contains('disabled')) {
      if (this.type === 'input-single' || this.type === 'input-multi') {
        disEl = this.dom.current.querySelector('input');
      } else {
        disEl = this.dom.select.querySelector('button.current-options');
      }

      disEl.tabIndex = -1;
    }
  }

  /**
   * Create checkboxes for multi select.
   *
   */
  createCheckboxes() {
    // generate unique ID for each option input/label pair
    const uniqueName = 'i' + Math.random().toString(36).substr(2, 5);

    for (let i = 0; i < this.dom.items.length; i += 1) {
      const item = this.dom.items[i];
      const checkbox = document.createElement('input');
      const label = document.createElement('label');
      const itemContent = item.textContent;

      checkbox.type = 'checkbox';
      checkbox.tabIndex = -1;
      checkbox.id = uniqueName + '_' + Number(i + 1);
      label.htmlFor = uniqueName + '_' + Number(i + 1);
      checkbox.value = item.dataset.value || item.textContent;

      label.appendChild(document.createTextNode(itemContent));

      // check if text overflows the element and add title attribute

      if (this.isEllipsisActive(item)) {
        label.title = itemContent;
      }

      item.removeAttribute('data-value');
      item.innerHTML = '';
      item.appendChild(checkbox);
      item.appendChild(label);
    }
  }

  /**
   * Check if option name is longer than element itself.
   *
   * @param {HTMLElement} element Select option.
   * @return {Boolean} Result of check.
   */
  isEllipsisActive(element) {
    return element.offsetWidth < element.scrollWidth;
  }

  /**
   * Toggle pill.
   *
   * @param {HTMLElement} item Item element.
   */
  togglePill(item) {
    const li = item.closest('.item');
    const input = li.querySelector('input');

    if (input.checked) {
      this.addPill(input);
    } else {
      this.removePill(input);
    }
  }

  /**
   * Create pill.
   *
   * @param {HTMLElement} input Item element to create pill from.
   */
  addPill(input) {
    const optionValue = input.nextSibling.textContent;

    const pill = document.createElement('span');

    pill.className += 'pill removable';
    pill.tabIndex = 0;
    pill.innerHTML = optionValue;
    pill.dataset.input = input.id;
    this.dom.pillsContainer.append(pill);

    if (this.isEllipsisActive(pill)) {
      pill.title = optionValue;
    }
  }

  /**
   * Remove pill.
   *
   * @param {HTMLElement} input Item element to remove related pill.
   */
  removePill(input) {
    const pill = this.dom.pillsContainer.querySelector(`.pill[data-input="${input.id}"]`);
    this.dom.pillsContainer.removeChild(pill);
  }

  /**
   * Get related input and toggle selection.
   *
   * @param {HTMLElement} pill Pill element.
   */
  onPillClick(pill) {
    const input = Array.from(this.dom.items).find((d) => {
      const e = d.querySelector('input[type="checkbox"]');
      if (e && e.id === pill.dataset.input) {
        return true;
      }
      return false;
    });
    if (!input) return;

    // remove from html
    pill.parentNode.removeChild(pill);

    // remove from select and refresh
    this.multiSelect(input);
    this.refreshMultiPlaceholder();

    const selectEvent = new CustomEvent('selectOption', {
      detail: { value: this.value },
    });
    this.dom.select.dispatchEvent(selectEvent);
  }

  /**
   * Add event listeners.
   *
   */
  addEventListeners() {
    switch (this.type) {
      case 'single':
        this.dom.current.addEventListener('click', this.listeners.singleCurrentClick);
        this.dom.selectOptions.addEventListener('click', this.listeners.singleSelectOptionsClick);
        this.dom.select.addEventListener('keydown', this.listeners.singleSelectKeydown);
        break;

      case 'multi':
        this.dom.current.addEventListener('click', this.listeners.multiCurrentClick);
        this.dom.selectOptions.addEventListener('change', this.listeners.multiSelectOptionsChange);
        this.dom.select.addEventListener('keydown', this.listeners.multiSelectKeydown);
        break;

      case 'multi-pills':
        this.dom.current.addEventListener('click', this.listeners.multiPillsCurrentClick);
        this.dom.selectOptions.addEventListener('change', this.listeners.multiPillsSelectOptionsChange);

        this.dom.pillsContainer.addEventListener('click', this.listeners.multiPillsSelectQuerySelectorClick);
        this.dom.select.addEventListener('keydown', this.listeners.multiPillsSelectKeydown);
        break;

      case 'input-single':
        this.dom.selectOptions.addEventListener('click', this.listeners.inputSingleSelectOptionsClick);
        this.dom.current.querySelector('.icon').addEventListener('click', this.listeners.inputSingleIconClick);
        this.dom.input.addEventListener('click', this.listeners.inputSingleInputClick);
        this.dom.input.addEventListener('keyup', this.listeners.inputSingleInputKeyup);
        this.dom.select.addEventListener('keyup', this.listeners.inputSingleSelectKeyup);
        break;

      case 'input-multi':
        this.dom.input.addEventListener('click', this.listeners.inputMultiInputClick);
        this.dom.selectOptions.addEventListener('change', this.listeners.inputMultiSelectOptionsChange);
        this.dom.current.querySelector('.icon').addEventListener('click', this.listeners.inputMultiIconClick);
        this.dom.input.addEventListener('keyup', this.listeners.inputMultiInputKeyup);
        this.dom.pillsContainer.addEventListener('click', this.listeners.inputMultiSelectQuerySelectorClick);
        this.dom.select.addEventListener('keyup', this.listeners.inputMultiSelectKeyup);
        break;
    }

    if (document.querySelector('.appcontent')) {
      document.querySelector('.appcontent').addEventListener('scroll', this.listeners.scroll);
    }

    document.addEventListener('click', this.listeners.clickedOutside);
    document.addEventListener('keyup', this.listeners.clickedOutside);

    if (this.dom.form) {
      this.dom.form.addEventListener('reset', this.listeners.resetForm);
    }
  }

  /**
   * Remove event listeners.
   *
   */
  removeEventListeners() {
    switch (this.type) {
      case 'single':
        this.dom.current.removeEventListener('click', this.listeners.singleCurrentClick);
        this.dom.selectOptions.removeEventListener('click', this.listeners.singleSelectOptionsClick);
        this.dom.select.removeEventListener('keydown', this.listeners.singleSelectKeydown);
        break;

      case 'multi':
        this.dom.current.removeEventListener('click', this.listeners.multiCurrentClick);
        this.dom.selectOptions.removeEventListener('change', this.listeners.multiSelectOptionsChange);
        this.dom.select.removeEventListener('keydown', this.listeners.multiSelectKeydown);
        break;

      case 'multi-pills':
        this.dom.current.removeEventListener('click', this.listeners.multiPillsCurrentClick);
        this.dom.selectOptions.removeEventListener('change', this.listeners.multiPillsSelectOptionsChange);

        this.dom.pillsContainer.removeEventListener('click', this.listeners.multiPillsSelectQuerySelectorClick);
        this.dom.select.removeEventListener('keydown', this.listeners.multiPillsSelectKeydown);
        break;

      case 'input-single':
        this.dom.selectOptions.removeEventListener('click', this.listeners.inputSingleSelectOptionsClick);
        this.dom.current.querySelector('.icon').removeEventListener('click', this.listeners.inputSingleIconClick);
        this.dom.input.removeEventListener('click', this.listeners.inputSingleInputClick);
        this.dom.input.removeEventListener('keyup', this.listeners.inputSingleInputKeyup);
        this.dom.select.removeEventListener('keyup', this.listeners.inputSingleSelectKeyup);
        break;

      case 'input-multi':
        this.dom.input.removeEventListener('click', this.listeners.inputMultiInputClick);
        this.dom.selectOptions.removeEventListener('change', this.listeners.inputMultiSelectOptionsChange);
        this.dom.current.querySelector('.icon').removeEventListener('click', this.listeners.inputMultiIconClick);
        this.dom.input.removeEventListener('keyup', this.listeners.inputMultiInputKeyup);
        this.dom.pillsContainer.removeEventListener('click', this.listeners.inputMultiSelectQuerySelectorClick);
        this.dom.select.removeEventListener('keyup', this.listeners.inputMultiSelectKeyup);
        break;
    }

    if (document.querySelector('.appcontent')) {
      document.querySelector('.appcontent').removeEventListener('scroll', this.listeners.scroll);
    }

    document.removeEventListener('click', this.listeners.clickedOutside);

    if (this.dom.form) {
      this.dom.form.removeEventListener('reset', this.listeners.resetForm);
    }
  }

  /**
   * Depending on event type (keyup or click) get the correct target and select the option.
   *
   * @param {Event} evt Field event.
   */
  onOptionClick(evt) {
    let eventTarget;

    if (evt.type === 'keyup' || evt.type === 'keydown') {
      eventTarget = this.dom.selectOptions.querySelector('.highlight');
    } else {
      // Early exit in case dragged instead of click on single item
      if (!(evt.target.classList.contains('item') || evt.target.parentElement.classList.contains('item'))) {
        return;
      }
      eventTarget = evt.target;
    }

    this.selectOption(eventTarget);
  }

  /**
   * Select option.
   *
   * @param {HTMLElement} item Option element.
   */
  selectOption(item) {
    switch (this.type) {
      case 'single': {
        // If option doesn't have data-value use inner text
        const value = item.dataset.value || item.textContent;

        this.selectedOptions = [];

        this.dom.current.innerHTML = item.textContent;
        this.selectedOptions.push(value);

        // Deprecated. Use custom event `selectOption` triggered on select element
        this.events.singleOption.detail.selectedOptions = this.selectedOptions;
        document.dispatchEvent(this.events.singleOption);

        this.highlightSingleActiveOption(item);
        this.hideSelectOpt();
        break;
      }

      case 'multi':
        this.multiSelect(item);
        this.refreshMultiPlaceholder();
        break;

      case 'multi-pills':
        this.multiSelect(item);

        // clear container with selected options

        this.togglePill(item);
        this.refreshMultiPlaceholder();
        break;

      case 'input-single':
        if (item !== null && !item.classList.contains('no_results')) {
          this.selectedOptions = [];

          this.setInputValue(item);
          this.highlightSingleActiveOption(item);
          this.filterOptions();
          this.hideSelectOpt();

          // If option doesn't have data-value use inner text
          const value = item.dataset.value || item.textContent.trim();
          this.selectedOptions.push(value);
        }
        break;

      case 'input-multi':
        if (item !== null && !item.classList.contains('no_results')) {
          this.multiSelect(item);
          this.refreshMultiPlaceholder();
          this.filterOptions();
          this.togglePill(item);
        }
        break;
    }

    const selectEvent = new CustomEvent('selectOption', {
      detail: { value: this.value },
    });
    this.dom.select.dispatchEvent(selectEvent);
  }

  /**
   * Highlight selected option.
   *
   * @param {HTMLElement} target Option element.
   */
  highlightSingleActiveOption(target) {
    if (!target.classList.contains('active')) {
      const options = this.dom.selectOptions.querySelectorAll('.item');

      [].forEach.call(options, (option) => option.classList.remove('active'));

      target.classList.add('active');
    }
  }

  /**
   * Set select value.
   *
   * @param {HTMLInputElement} target Input field.
   */
  setInputValue(target) {
    if (!target.classList.contains('no_results')) {
      this.dom.input.value = target.textContent;
    }
  }

  /**
   * Filter select options.
   *
   */
  filterOptions() {
    this.dom.select.classList.add('open');
    this.dom.select.classList.remove('closed');

    const items = Array.from(this.dom.items);
    const typedValue = this.dom.input.value.toLowerCase().trim();

    this.filteredOptions = items.filter((val) => val.textContent.toLowerCase().indexOf(typedValue) > -1);
    if (this.filteredOptions.length) {
      this.dom.selectOptions.innerHTML = '';

      for (let i = 0; i < this.filteredOptions.length; i += 1) {
        if (typedValue !== this.filteredOptions[i].textContent.trim().toLowerCase()) {
          this.filteredOptions[i].classList.remove('active');
        } else {
          this.filteredOptions[i].classList.add('active');
        }

        this.dom.selectOptions.appendChild(this.filteredOptions[i]);
      }
    } else {
      this.dom.selectOptions.innerHTML = '<div class="no_results">No results found</div>';
    }
  }

  /**
   * Select several options.
   *
   * @param {HTMLElement} target Select option.
   */
  multiSelect(target) {
    const optionsArr = this.selectedOptions;
    const li = target.closest('.item');
    const input = li.querySelector('input');
    const itemValue = input.value;

    if (target.tagName !== 'INPUT') {
      input.checked = !input.checked;
    }

    if (input.checked && this.type === 'input-multi') {
      this.dom.input.value = '';
    }

    li.classList.toggle('active', input.checked);

    if (optionsArr.indexOf(itemValue) === -1) {
      optionsArr.push(itemValue);
    } else {
      optionsArr.splice(optionsArr.indexOf(itemValue), 1);
    }
  }

  /**
   * Update placeholder for multi select.
   *
   */
  refreshMultiPlaceholder() {
    const optionNumber = this.selectedOptions.length;
    const optionText = optionNumber === 1 ? ' option' : ' options';
    const placeholder = optionNumber ? optionNumber + optionText + ' selected' : 'Select options';

    if (this.type === 'multi' || this.type === 'multi-pills') {
      this.dom.current.innerHTML = placeholder;
    }

    if (this.type === 'input-multi') {
      this.dom.current.querySelector('input').placeholder = placeholder;
    }
  }

  /**
   * Keyboard accessibility.
   *
   * @param {Event} evt Press key event.
   */
  arrowKeyActions(evt) {
    const options = this.dom.selectOptions.querySelectorAll('.item').length - 1;

    switch (evt.key) {
      case 'Escape':
        this.hideSelectOpt();
        break;

      case 'ArrowDown':
        // Prevent unwanted page scroll
        evt.preventDefault();
        if (this.highlightIndex >= options) {
          this.highlightIndex = 0;
        } else {
          this.highlightIndex += 1;
        }
        break;

      case 'ArrowUp':
        // Prevent unwanted page scroll
        evt.preventDefault();
        if (this.highlightIndex <= 0) {
          this.highlightIndex = options;
        } else {
          this.highlightIndex -= 1;
        }
        break;

      case 'Enter':
        evt.preventDefault();
        if (this.dom.select.classList.contains('open') && this.dom.selectOptions.querySelector('.highlight')) {
          this.onOptionClick(evt);
        } else if (!this.dom.select.classList.contains('disabled')) {
          this.toggleSelectOpt();
        }
        break;

      case ' ':
        // Ignore action on 'Space' for selects with input (fix issue #432)
        if (this.type === 'input-single' || this.type === 'input-multi') {
          break;
        }

        evt.preventDefault();
        if (this.dom.select.classList.contains('open') && this.dom.selectOptions.querySelector('.highlight')) {
          this.onOptionClick(evt);
        } else if (!this.dom.select.classList.contains('disabled')) {
          if (document.activeElement.classList.contains('pill')) {
            this.onPillClick(evt.target);
          } else {
            this.toggleSelectOpt();
          }
        }
        break;
    }

    this.highlightOptions();
  }

  /**
   * Highlight option when using keyboard.
   *
   */
  highlightOptions() {
    const options = this.dom.selectOptions.querySelectorAll('.item');

    for (let i = 0; i < options.length; i += 1) {
      options[i].classList.remove('highlight');

      if (i === this.highlightIndex) {
        options[i].classList.add('highlight');

        if (!this.isInViewport(options[i])) {
          this.dom.selectOptions.scrollTop = options[i].offsetTop;
        }
      }
    }
  }

  /**
   * Remove option's highlight.
   *
   */
  removeOptionsHighlight() {
    const options = this.dom.items.length;

    for (let i = 0; i < options; i += 1) {
      this.dom.items[i].classList.remove('highlight');
    }

    // reset option list's scroll position
    this.dom.selectOptions.scrollTop = 0;
  }

  /**
   * Check if an option is in viewport of list.
   *
   * @param {HTMLElement} element Select option.
   * @return {Boolean} Result of check.
   */
  isInViewport(element) {
    const elementTop = element.offsetTop;
    const elementBottom = elementTop + element.clientHeight;
    const viewportTop = this.dom.selectOptions.scrollTop;
    const viewportBottom = viewportTop + this.dom.selectOptions.offsetHeight - 4;

    return elementBottom > viewportTop && elementTop < viewportBottom;
  }

  /**
   * Toggle options list.
   *
   */
  toggleSelectOpt() {
    this.removeOptionsHighlight();
    this.dom.select.classList.toggle('open');
    this.dom.select.classList.toggle('closed');
    this.highlightIndex = -1;
    this.optionsListPosition(this.dom.select);
  }

  /**
   * Keep options list in the viewport.
   *
   * @param {HTMLElement} select HTML select.
   */
  optionsListPosition(select) {
    let bottomOffset = window.innerHeight - select.getBoundingClientRect().height;

    bottomOffset = bottomOffset - select.getBoundingClientRect().top;

    const listHeight = select.querySelector('.options-list').offsetHeight + 4;

    if (bottomOffset < listHeight && select.classList.contains('open')) {
      select.classList.add('open-top');
    } else {
      select.classList.remove('open-top');
    }
  }

  /**
   * Hide options list.
   *
   */
  hideSelectOpt() {
    this.removeOptionsHighlight();
    this.dom.select.classList.remove('open');
    this.dom.select.classList.add('closed');
    this.highlightIndex = -1;
  }

  /**
   * Deselect all selected options in 'multi' type selects.
   *
   */
  deselectAllOptions() {
    for (const item of this.dom.items) {
      if (this.type === 'multi' || this.type === 'multi-pills' || this.type === 'input-multi') {
        if (item.classList.contains('active')) {
          this.selectOption(item);
        }
      }
    }
  }

  /**
   *
   * @fires CustomEvent:selectOption
   */
  onResetForm() {
    this.filteredOptions = [];
    this.selectedOptions = [];

    // Remove active items in list
    for (const item of this.dom.items) {
      if (item.classList.contains('active')) {
        item.classList.remove('active');
      }
    }

    // Remove displayed value
    switch (this.type) {
      case 'single':
        // this.dom.current.textContent = 'Select option';
        break;
      case 'input-single':
        this.dom.input.value = null;
        this.filterOptions();
        this.hideSelectOpt();
        break;
      case 'multi':
      case 'multi-pills':
      case 'input-multi':
        this.refreshMultiPlaceholder();
        this.hideSelectOpt();
        break;
    }

    // Remove pills
    if (this.dom.pillsContainer) {
      this.dom.pillsContainer.innerHTML = '';
    }

    const selectEvent = new CustomEvent('selectOption', {
      detail: { value: this.value },
    });
    this.dom.select.dispatchEvent(selectEvent);
  }

  /**
   * Get selected option(s).
   * @type {Array}
   * @example
   * const select = new Select(selectDOM);
   * select.init();
   * console.log(select.value) // => ['Option 1', 'Option 2']
   */
  get value() {
    return this.selectedOptions;
  }

  /**
   * Set selected option(s).
   * @type {string | Array}
   * @example
   * const select = new Select(selectDOM);
   * select.init();
   * select.value = ['Option 1', 'Option 2'];
   */
  set value(newValue) {
    let values = [];
    if (!Array.isArray(newValue)) {
      values.push(newValue);
    } else {
      values = newValue;
    }

    this.deselectAllOptions();

    values.forEach((value) => {
      // Find item element in options list and select
      for (const item of this.dom.items) {
        let itemValue;
        if (item.querySelector('input')) {
          // For 'multi', 'multi-pills', 'input-multi'
          itemValue = item.querySelector('input').value;
        } else {
          // For 'single', 'input-single'
          itemValue = item.dataset.value || item.textContent;
        }

        if (itemValue === value) {
          this.selectOption(item);
          break;
        }
      }
    });
  }
}

export default Select;
