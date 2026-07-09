import EDSSelect from "@eds-modules/vendor/select";

// ensure a given child element is within the parent's visible scroll area
// if the child is not visible, scroll the parent
const maintainScrollVisibility = (activeElement: HTMLElement, scrollParent: HTMLElement) => {
  const { offsetHeight } = activeElement;
  const { offsetHeight: parentOffsetHeight } = scrollParent;
  const activeRect = activeElement.getBoundingClientRect();
  const parentRect = scrollParent.getBoundingClientRect();

  const isAbove = activeRect.top < parentRect.top;
  const isBelow = activeRect.top - parentOffsetHeight + offsetHeight > parentRect.top;

  if (isAbove) {
    scrollParent.scrollBy(0, activeRect.top - parentRect.top - 2);
  } else if (isBelow) {
    scrollParent.scrollBy(0, activeRect.top - parentOffsetHeight + offsetHeight - parentRect.top + 2);
  }
};

// check if an element is currently scrollable
const isScrollable = (element: HTMLElement) => {
  return element && element.clientHeight < element.scrollHeight;
};

class Select extends EDSSelect {
  open: boolean;
  comboEl: HTMLElement;
  idBase: string;
  activeIndex: number;
  isKeyboardEvent?: boolean;
  searchTimeout?: null | number;
  searchString: string;
  pillsWrapper?: HTMLElement | null;

  constructor(element: HTMLElement, pillsWrapper?: HTMLElement | null) {
    super(element);
    this.open = false;
    this.comboEl = (this.dom.input || this.dom.current) as HTMLElement;
    this.idBase = this.dom.select.id;
    this.activeIndex = -1;
    this.searchString = '';
    this.pillsWrapper = pillsWrapper;
  }

  render() {
    super.render();
    this.setPillContainer();
  }

  arrowKeyActions(evt: KeyboardEvent) {
    const elements = Array.from(this.dom.selectOptions?.querySelectorAll('.item') || []);
    const elementsEnabled = Array.from(this.dom.selectOptions?.querySelectorAll('.item:not(.disabled)') || []);
    const firstIndex = elements.indexOf(elementsEnabled[0]);
    const lastIndex = elements.lastIndexOf(elementsEnabled[elementsEnabled.length - 1]);
    const enabledIndex = elementsEnabled.indexOf(elements[this.highlightIndex]);

    switch (evt.key) {
      case 'Escape':
        this.hideSelectOpt();
        break;

      case 'ArrowDown':
        // Prevent unwanted page scroll
        evt.preventDefault();

        if (enabledIndex >= elementsEnabled.length - 1) {
          this.highlightIndex = firstIndex;
        } else {
          this.highlightIndex = elements.indexOf(elementsEnabled[enabledIndex + 1]);
        }
        break;

      case 'ArrowUp':
        // Prevent unwanted page scroll
        evt.preventDefault();
        if (enabledIndex <= 0) {
          this.highlightIndex = lastIndex;
        } else {
          this.highlightIndex = elements.indexOf(elementsEnabled[enabledIndex - 1]);
        }
        break;

      case 'Enter':
        evt.preventDefault();
        if (this.dom.select.classList.contains('open') && this.dom.selectOptions?.querySelector('.highlight')) {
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
        if (this.dom.select.classList.contains('open') && this.dom.selectOptions?.querySelector('.highlight')) {
          this.onOptionClick(evt);
        } else if (!this.dom.select.classList.contains('disabled')) {
          if (document.activeElement?.classList.contains('pill')) {
            this.onPillClick(evt.target as HTMLElement);
          } else {
            this.toggleSelectOpt();
          }
        }
        break;
    }

    this.highlightOptions();
  }

  setPillContainer() {
    const pillAreaSelector = this.dom.select.getAttribute('data-pill-area-selector');
    const pillArea = pillAreaSelector ? document.querySelector(pillAreaSelector) : null;

    if(this.pillsWrapper) {
      this.dom.pillsContainer && this.dom.pillsContainer.remove();
      this.dom.pillsContainer = this.pillsWrapper;
    } else if(pillArea) {
      this.dom.pillsContainer && this.dom.pillsContainer.remove();
      this.dom.pillsContainer = pillArea;
    }
  }

  selectOptionByValue(values: string[]) {
    const indexes: number[] = [];
    const options = Array.from(this.dom.selectOptions?.querySelectorAll<HTMLElement>('.item') || []);

    values.forEach(value => {
      let element: HTMLElement | null | undefined;

      if(this.type?.includes('input')) {
        element = this.dom.selectOptions?.querySelector<HTMLElement>(`[value="${value}"]`)?.closest('.item');
      } else {
        element = this.dom.selectOptions?.querySelector<HTMLElement>(`[data-value="${value}"]`);
      }

      if(!element) {
        return;
      }

      const index = options.indexOf(element);

      if(index !== -1) {
        indexes.push(index);
      }
    });

    indexes.forEach(index => {
      this.selectOptionByIndex(index);
    });
  }

  selectOptionByIndex(index: number) {
    const options = this.dom.selectOptions?.querySelectorAll<HTMLElement>('.item');

    if(!options?.item(index)) {
      return;
    }

    this.selectOption(options[index]);
  }

  addPill(input: HTMLInputElement) {
    const labelValue = input.nextSibling?.textContent;
    const index = labelValue?.indexOf('(');
    const optionValue = index !== -1 ? labelValue?.substring(0, index)?.trim() : labelValue?.trim();
    const pill = document.createElement('span');

    pill.className += 'pill removable';
    pill.tabIndex = 0;
    pill.innerHTML = optionValue || '';
    pill.dataset.input = input.id;
    pill.setAttribute('role', 'button');
    this.dom.pillsContainer.append(pill);
    this.updateFilterRowState();

    if (this.isEllipsisActive(pill)) {
      pill.title = optionValue || '';
    }

    pill.addEventListener('keydown', (event: KeyboardEvent) => {
      const { key } = event;

      switch (key) {
        case "Enter":
        case " ":
          this.onPillClick(pill);
          break;
        default:
          break;
      }
    });
  }

  onResetForm() {
    super.onResetForm();

    this.removeOptionsHighlight();
    this.removeInputChecked();
    this.updateFilterRowState();
  }

  refreshMultiPlaceholder() {
    const optionNumber = this.selectedOptions.length;
    const placeholderElement = this.dom.select.querySelector('label');
    const optionText = placeholderElement?.textContent;
    const placeholder = `${optionText?.trim()}${optionNumber ? ` (${optionNumber})` : ''}`;

    if (this.dom.current && (this.type === 'multi' || this.type === 'multi-pills')) {
      this.dom.current.innerHTML = placeholder;
    }

    if (this.type === 'input-multi' && this.dom.current) {
      const input = this.dom.current.querySelector('input');
      input && (input.placeholder = placeholder);
    }
  }

  removeInputChecked() {
    this.dom.selectOptions?.querySelectorAll<HTMLInputElement>('.item input').forEach((input) => {
      input.checked = false;
      input.closest('.item')?.classList.remove('active');
    });
  }

  highlightOptions() {
    const options = this.dom.selectOptions?.querySelectorAll<HTMLElement>('.item');

    if(!options) {
      return;
    }

    for (let i = 0; i < options.length; i += 1) {
      options[i].classList.remove('highlight');

      if (i === this.highlightIndex) {
        options[i].classList.add('highlight');

        // ensure the new option is in view
        if (isScrollable(this.dom.selectOptions as HTMLElement)) {
          maintainScrollVisibility(options[i], this.dom.selectOptions as HTMLElement);
        }
      }
    }
  }

  setDisabled(state: boolean) {
    if(state) {
      this.dom.select.classList.add('disabled');
      this.dom.current?.classList.add('disabled');
      this.comboEl.tabIndex = -1;
    } else {
      this.dom.select.classList.remove('disabled');
      this.dom.current?.classList.remove('disabled');
      this.comboEl.tabIndex = 0;
    }
  }

  onPillClick(pill: HTMLElement) {
    const inputWrapper = Array.from(this.dom.items).find(d => {
      const e = d.querySelector('input[type="checkbox"]');
      return e && e.id === pill.dataset.input;
    });

    const input = inputWrapper?.querySelector('input[type="checkbox"]');
    if (!(input instanceof HTMLInputElement)) return;

    // all tabbable elements before removing the pill
    const allFocusables = Array.from(
        document.querySelectorAll(
            'a[href], button:not([disabled]), input:not([disabled]), select, textarea, [tabindex]:not([tabindex="-1"])'
        )
    ).filter(el =>
        el instanceof HTMLElement &&
        el.offsetParent !== null &&
        el.tabIndex >= 0 &&
        !el.matches('.filtered-products, .filtered-blogs, .filtered-news, .filtered-generic, .filtered-tags')
    );

    const pillIndex = allFocusables.indexOf(pill);
    const nextFocusableAfterPill = pillIndex !== -1 ? allFocusables[pillIndex + 1] : null;

    // get next/prev pill
    let focusOnNext = true;
    const nextPill = pill.nextElementSibling;
    const prevPill = pill.previousElementSibling;
    let nextWrapper: Element | null = null,
        prevWrapper: Element | null = null;

    if (nextPill instanceof HTMLElement && nextPill.classList.contains('pill')) {
      nextPill.focus();
    } else {
      const pillsWrapper = pill.closest('.pills');
      nextWrapper = pillsWrapper?.nextElementSibling || null;
      prevWrapper = pillsWrapper?.previousElementSibling || null;
    }

    // remove from html
    pill.remove();

    // remove from select and refresh
    input.checked = false;
    this.multiSelect(input);
    this.refreshMultiPlaceholder();

    // focus on next sibling on next wrapper if any
    while (nextWrapper) {
      const firstPill = nextWrapper.querySelector<HTMLElement>('.pill');
      if (!firstPill) {
        focusOnNext = false;
      } else if (firstPill instanceof HTMLElement) {
        firstPill.focus();
        return;
      }
      nextWrapper = nextWrapper.nextElementSibling;
    }

    // focus on prev sibling on prev wrapper if any
    if (!nextWrapper)
      focusOnNext = false;

    if (!focusOnNext) {
      if (prevPill instanceof HTMLElement && prevPill.classList.contains('pill')) {
        prevPill.focus();
      } else {
        while (prevWrapper) {
          const lastPill = prevWrapper.querySelector('.pill:last-child');
          if (lastPill instanceof HTMLElement) {
            lastPill.focus();
            return;
          }
          prevWrapper = prevWrapper.previousElementSibling;
        }
      }
    }

    // if no pills left, focus next tabbable element
    const remainingPills = document.querySelectorAll('.filter-pills.pills .pill');
    if (remainingPills.length === 0 && nextFocusableAfterPill instanceof HTMLElement) {
      nextFocusableAfterPill.focus();
    }

    this.updateFilterRowState();

    const selectEvent = new CustomEvent('selectOption', {
      detail: { value: this.value },
    });
    this.dom.select.dispatchEvent(selectEvent);
  }

  updateFilterRowState() {
    const filterRow = document.querySelector<HTMLElement>('.filter-row');
    if (!filterRow) return;

    const pillGroups = Array.from(
        filterRow.querySelectorAll<HTMLElement>('.filter-pills.pills')
    );

    let activeGroupCount = 0;

    pillGroups.forEach(group => {
      const pills = group.querySelectorAll('.pill');
      const groupName = group.dataset.group;

      if (pills.length > 0) {
        activeGroupCount++;

        // ensure pills__label exists
        if (groupName) {
          let label = group.querySelector('.pills__label');

          if (!(label instanceof HTMLElement)) {
            label = document.createElement('span');
            label.className = 'pills__label';
            label.textContent = `${groupName}:`;
            group.prepend(label);
          }
        }
      } else {
        // no pills, remove pills__label
        const label = group.querySelector('.pills__label');
        if (label instanceof HTMLElement) {
          label.remove();
        }
      }
    });

    // filter-row label
    const rowLabelText = filterRow.dataset.group || 'Filter applied';
    let filterLabel = filterRow.querySelector('.filter-label');

    if (activeGroupCount > 0) {
      if (!(filterLabel instanceof HTMLElement)) {
        filterLabel = document.createElement('span');
        filterLabel.className = 'filter-label';
        filterRow.prepend(filterLabel);
      }

      filterLabel.textContent = `${activeGroupCount} ${rowLabelText}:`;
      filterRow.classList.add('active');
    } else {
      filterLabel?.remove();
      filterRow.classList.remove('active');
    }
  }
}

export default Select;