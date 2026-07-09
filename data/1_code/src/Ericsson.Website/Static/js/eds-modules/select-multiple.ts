import Select from "./select";

class MultiSelect extends Select {
  originalSelect: HTMLSelectElement;

  constructor(selectElement: HTMLSelectElement) {
    const container = MultiSelect.transformToEdsSelect(selectElement);
    super(container);
    
    this.originalSelect = selectElement;
    this.originalSelect.style.display = 'none';
    
    this.init();
    
    // force close the list after init
    this.dom.select.classList.remove('open');
    this.dom.select.classList.add('closed');
  }

  static transformToEdsSelect(select: HTMLSelectElement): HTMLElement {
    // wrapper
    const wrapper = document.createElement('div');
    wrapper.className = 'eds-select-wrapper';
    wrapper.classList.add('hidden');

    // select container
    const container = document.createElement('div');
    container.className = 'select-input eds-select';
    container.setAttribute('data-type', 'input-multi');
    // container.id = `select-${select.id}`;

    const label = document.createElement('label');
    const labelText = select.querySelector('option[disabled]')?.textContent?.trim() || 'Select options';
    label.textContent = labelText;
    label.classList.add('sr-only');
    label.setAttribute('for', `multiselect-${select.id}`);

    // input container
    const inputContainer = document.createElement('div');
    inputContainer.className = 'clickable current-options';

    // input
    const input = document.createElement('input');
    input.setAttribute('aria-autocomplete', 'list');
    input.setAttribute('role', 'combobox');
    input.setAttribute('aria-haspopup', 'listbox');
    input.setAttribute('aria-expanded', 'false');
    input.setAttribute('readonly', 'true');
    input.setAttribute('aria-controls', `multiselect-${select.id}`);
    input.style.cursor = 'default';
    input.id = `multiselect-${select.id}`;
    input.type = 'text';
    
    // Update placeholder text to show number of selected options
    const selectedCount = Array.from(select.options).filter(opt => opt.selected).length;
    input.placeholder = selectedCount > 0 ? `${labelText} (${selectedCount})` : labelText;

    // options list
    const optionsList = document.createElement('div');
    optionsList.className = 'options-list';
    optionsList.setAttribute('tabindex', '-1');
    optionsList.setAttribute('role', 'listbox');
    optionsList.id = `options-list-${select.id}`;

    // options
    Array.from(select.options).forEach((option, index) => {
      const item = document.createElement('div');
      item.className = 'item';
      if (option.disabled) {
        item.classList.add('disabled');
      }
      if (option.selected) {
        item.classList.add('active');
      }
      item.setAttribute('role', 'option');
      item.setAttribute('aria-selected', option.selected ? 'true' : 'false');
      item.id = `${select.id}-${index}`;
      item.setAttribute('data-value', option.value);
      item.textContent = option.text;
      
      optionsList.appendChild(item);
    });

    // structure
    wrapper.appendChild(label);
    inputContainer.appendChild(input);
    container.appendChild(inputContainer);
    container.appendChild(optionsList);
    wrapper.appendChild(container);
    wrapper.classList.remove('hidden');

    wrapper.addEventListener('keydown', function (event) {
      if (event.key === 'Enter') {
        event.preventDefault();
      }
    });

    // insert wrapper before select
    select.parentNode?.insertBefore(wrapper, select);

    return container;
  }

  getLabelText(): string {
    return this.originalSelect.querySelector('option[disabled]')?.textContent?.trim() || 'Select options';
  }

  // add more action on onOptionClick
  onOptionClick(evt: Event): void {
    super.onOptionClick(evt);
    
    let item: HTMLElement | null = null;
    
    if (evt.type === 'keyup' || evt.type === 'keydown') {
      item = this.dom.selectOptions?.querySelector('.highlight') as HTMLElement;
    } else {
      const target = evt.target as HTMLElement;
      item = target.classList.contains('item') ? target : target.closest('.item');
    }
    
    if (!item) return;

    const value = item.querySelector('input')?.getAttribute('value');

    const option = Array.from(this.originalSelect.options).find(opt => opt.value === value);
    
    if (option) {
      option.selected = !option.selected;
      
      item.setAttribute('aria-selected', option.selected ? 'true' : 'false');

      this.originalSelect.dispatchEvent(new Event('change'));
    }
  }
}

export default MultiSelect; 