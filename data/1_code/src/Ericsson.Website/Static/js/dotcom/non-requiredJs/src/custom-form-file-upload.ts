/**
 * `CustomFormFileUpload` is a class that handles file upload functionality in a form.
 * It attaches event handlers to input fields and delete file buttons, handles change and reset events for the form,
 * and handles click events for the delete file buttons.
 */
class CustomFormFileUpload {
  inputFieldSelector: string | undefined;
  deleteFileSelector: string | undefined;

  /**
   * @param {Object} options - The options for the CustomFormFileUpload.
   * @param {string} options.inputFieldSelector - The CSS selector for the input fields.
   * @param {string} options.deleteFileSelector - The CSS selector for the delete file buttons.
   */
  constructor({
    inputFieldSelector,
    deleteFileSelector,
  }: {
    inputFieldSelector?: string;
    deleteFileSelector?: string;
  } = {
  }) {
    this.inputFieldSelector = inputFieldSelector;
    this.deleteFileSelector = deleteFileSelector;

    this.init();
  }

  /**
   * Initialize the CustomFormFileUpload by attaching event handlers to the input fields and delete file buttons.
   */
  init(): void {
    const inputFields = this.inputFieldSelector && document.querySelectorAll<HTMLElement>(this.inputFieldSelector);

    inputFields && inputFields.forEach((inputField) => {
      this.attachInputFieldChangeHandler(inputField);
      this.attachFormResetHandler(inputField);
      this.attachDeleteFileHandlers();
    });
  }

  /**
   * Attach a change event handler to the given input field.
   * @param {HTMLElement} inputField - The input field to attach the event handler to.
   */
  attachInputFieldChangeHandler(inputField: HTMLElement) {
    inputField.addEventListener('change', this.handleInputChange.bind(this));
  }

  /**
   * Handle the change event for an input field.
   * @param {Event} event - The change event.
   */
  handleInputChange(event: Event): void {
    const inputNode = event.currentTarget as HTMLInputElement;
    const label = inputNode.nextElementSibling as HTMLElement;
    const deleteBtn = label.querySelector('[data-role="remove-file"]') as HTMLElement;

    if(!label) {
      return;
    }

    if (inputNode.files && inputNode.files.length) {
      deleteBtn.tabIndex = 0;
      deleteBtn.style.opacity = '1';
      deleteBtn.style.pointerEvents = 'auto';
    } else {
      deleteBtn.tabIndex = -1;
      deleteBtn.style.opacity = '.25';
      deleteBtn.style.pointerEvents = 'none';
    }
  }

  /**
   * Attach a reset event handler to the form containing the given input field.
   * @param {HTMLElement} inputField - The input field whose form to attach the event handler to.
   */
  public attachFormResetHandler(inputField: HTMLElement): void {
    const form = inputField.closest('form');

    form && form.addEventListener('reset', this.handleFormReset.bind(this));
  }

  /**
   * Handle the reset event for a form.
   * @param {Event} event - The reset event.
   */
  public handleFormReset(event: Event): void {
    const formNode = event.currentTarget as HTMLFormElement;

    if(!this.deleteFileSelector) {
      return;
    }

    const deleteFileLabels = formNode.querySelectorAll<HTMLElement>(this.deleteFileSelector);

    deleteFileLabels.forEach((label) => {
      label.style.display = 'none';
    });
  }

  /**
   * Attach click event handlers to the delete file buttons.
   */
  attachDeleteFileHandlers(): void {
    if(!this.deleteFileSelector) {
      return;
    }

    const deleteFileButtons = document.querySelectorAll<HTMLElement>(this.deleteFileSelector);

    deleteFileButtons.forEach((button) => {
      // handle delete file with keyboard navigation
      const childEl = button.querySelector('[data-role="remove-file"]') as HTMLElement;
      if (childEl) {
        childEl.tabIndex = -1;
        childEl.style.pointerEvents = 'none';
        button.addEventListener('keydown', (e) => {
          if (e.key === 'Enter' && e.target === childEl) {
            this.deleteFile(e);
          }
        });
      }
      button.addEventListener('click', this.deleteFile.bind(this));
      
    });
  }

  /**
   * Handle the click event for a delete file button.
   * @param {Event} event - The click event.
   */
  deleteFile(event: Event): void {
    const deleteButtonNode = event.currentTarget as HTMLElement;

    const inputField = deleteButtonNode.previousElementSibling as HTMLInputElement;
    const deleteBtn = deleteButtonNode.querySelector('[data-role="remove-file"]') as HTMLElement;
    const currentForm = deleteButtonNode.closest('form');
    
    if(inputField) {
      inputField.value = '';

      if(currentForm){
        //Epi form stores uploaded file in session storage by default. So we need to delete data in session storage as well
        const sessionStorageData = sessionStorage.getItem(currentForm.id);

        if(sessionStorageData){
          try {
            const parsedData= JSON.parse(sessionStorageData);

            if(parsedData){
              
              const fieldName = inputField.name;
              const tempDataName = `${fieldName}__TempData`;
              
              if(parsedData.hasOwnProperty(fieldName))
                delete parsedData[inputField.name];

              if(parsedData.hasOwnProperty(tempDataName))
                delete parsedData[tempDataName];
              
              sessionStorage.setItem(currentForm.id, JSON.stringify(parsedData));
            }
          } catch (error) {
            console.error('Error parsing JSON from sessionStorage:', error);
          }
        }
      }
    }

    deleteBtn.tabIndex = -1;
    deleteBtn.style.opacity = '.25';
    deleteBtn.style.pointerEvents = 'none';
  }
}

/**
 * Create a new instance of CustomFormFileUpload.
 */
const customFormFileUpload = new CustomFormFileUpload({
  inputFieldSelector: '.FormFileUpload__Input',
  deleteFileSelector: '.js-delete-file',
});

export default customFormFileUpload;
export { CustomFormFileUpload };