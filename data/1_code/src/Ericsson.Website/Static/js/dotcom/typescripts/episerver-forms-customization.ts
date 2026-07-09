import MultiSelect from "../../eds-modules/select-multiple";

class EpiserverFormsCustomization {
  constructor() {
    if (typeof window.$$epiforms !== 'undefined') {
      window.$$epiforms(document).ready(() => {
        this.attachFormsSubmittedListener();
        this.attachSubmitButtonListeners();
        this.attachPressReleaseSubmitButtonListener();
        this.multipleSelectCustom();
      });
    }
  }

  private attachFormsSubmittedListener() {
    if(!window.$$epiforms) {
      return;
    }

    window.$$epiforms(".EPiServerForms").on("formsSubmitted", function (this: HTMLElement, event) {
      if(!window.$$epiforms) {
        return;
      }
      
      if (event.returnedResult && !event.returnedResult.isSuccess && event.returnedResult.message) {
        const messageEl = window.$$epiforms(this).find(".Form__Status__Message") as JQuery<HTMLElement>;
        const header = document.querySelector<HTMLElement>(".header");
        const top = messageEl.offset()?.top || 0;

        if(!top) {
          return;
        }

        if (header) {
          window.scroll(0, top - header.offsetHeight);
        } else {
          window.scroll(0, top);
        }
      }
    });
  }

  private attachSubmitButtonListeners() {
    const submitButtons = document.querySelectorAll('.EPiServerForms .submitbuttonelementblock button');

    submitButtons.forEach((button) => {
      button.addEventListener('click', () => {
        setTimeout(() => {
          const header = document.querySelector<HTMLElement>('.e-header');
          const sectionMenu = document.querySelector<HTMLElement>('.section-menu.is-fixed');
          const validationFail = document.querySelector<HTMLElement>('.Form__Element.ValidationFail');
          const validationFailTop = validationFail?.offsetTop || 0;
          const headerHeight = header?.offsetHeight || 0;
          const sectionMenuHeight = sectionMenu?.offsetHeight || 0;
          const SPACING_TOP = 10;

          if(!validationFailTop) {
            return;
          }

          if (header) {
            window.scroll(0, validationFailTop - headerHeight - sectionMenuHeight - SPACING_TOP);
          }
        }, 50);
      });
    });
  }

  private attachPressReleaseSubmitButtonListener() {
    const pressReleaseSubmitButtons = document.querySelectorAll('.pressreleasesubscriptionformblock #InputSubmit');

    pressReleaseSubmitButtons.forEach((pressReleaseSubmitButton) => {
      pressReleaseSubmitButton.addEventListener('click', () => {
        const timeDelay = document.querySelector<HTMLElement>('.pr-sub')?.classList.contains('active') ? 550 : 50;

        setTimeout(() => {
          const header = document.querySelector<HTMLElement>('.header');
          const formElem = document.querySelector<HTMLElement>('.pressreleasesubscriptionformblock');
          const headerHeight = header?.offsetHeight || 0;
          const formElemTop = formElem?.offsetTop || 0;

          if(!formElemTop) {
            return;
          }

          if (header) {
            window.scroll(0, formElemTop - headerHeight);
          }
        }, timeDelay);
      });
    });
  }

  private multipleSelectCustom() {
    const multiSelects = document.querySelectorAll<HTMLSelectElement>('.Form__Element.FormSelection select[multiple]');
    multiSelects.forEach(select => new MultiSelect(select)); 
  }
}

const episerverFormsCustomization = new EpiserverFormsCustomization();

export default episerverFormsCustomization;
export { EpiserverFormsCustomization };
