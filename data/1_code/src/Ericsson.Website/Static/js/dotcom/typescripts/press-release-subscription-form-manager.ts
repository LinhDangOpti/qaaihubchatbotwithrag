interface PressReleaseSubscriptionFormManagerConfigModel {
    formSelector: string;
}

class PressReleaseSubscriptionFormManager {
    formSelector: string;

    constructor({
        formSelector
    }: PressReleaseSubscriptionFormManagerConfigModel) {
        this.formSelector = formSelector;

        this.init();
    }

    init() {
        const forms = document.querySelectorAll<HTMLElement>(this.formSelector);

        forms.forEach((form) => {
            this.initForm(form);
        });
    }

    initForm(form: HTMLElement) {
        const submit = form.querySelector<HTMLButtonElement>('.FormSubmitButton');

        // enable submit button first, as it is disabled in first place to avoid user submit form when attached event is not initial
        submit && (submit.disabled = false);

        form.addEventListener('submit', this.handleSubmit.bind(this));
    }

    handleSubmit(event: Event) {
        event.preventDefault();

        const form = event.currentTarget as HTMLFormElement;

        const isValid = this.validateForm(form);

        if(!isValid) {
            return;
        }

        const submit = form.querySelector<HTMLButtonElement>('.FormSubmitButton');

        // disable submit button before sending request to avoid double request from user
        submit && (submit.disabled = true);

        // start sending request
        this.sendData(form);
    }


    sendData(form: HTMLFormElement) {
        const url = form.getAttribute('action');
        const submit = form.querySelector<HTMLButtonElement>('.FormSubmitButton');
        const mainBody = form.querySelector<HTMLElement>('.Form__MainBody');
        const successMsg = form.querySelector<HTMLElement>('.Form__Success__Message');
        const failureMsg = form.querySelector<HTMLElement>('.Form__Failure__Message');

        // get data from form
        const data = new FormData(form);

        url && fetch(url, {
            method: 'POST',
            body: data
        }).then(res => res.json()).then(result => {
            submit && (submit.disabled = false);

            // hide main body
            mainBody && (mainBody.style.display = 'none');

            //show message
            if (result.success === 1) {
                successMsg && (successMsg.style.display = 'block');
            }
            else {
                failureMsg && (failureMsg.style.display = 'block');
            }
        }).catch(() => {
            // hide main body
            mainBody && (mainBody.style.display = 'none');

            // show failure message
            failureMsg && (failureMsg.style.display = 'block');
            
            // enable submit button again
            submit && (submit.disabled = false);
        });
        
    }

    validateForm(form: HTMLElement) {
        let result = true;
        let firstErr: HTMLElement | null = null;

        // validate all form elements
        form.querySelectorAll<HTMLElement>('.Form__Element').forEach((el) => {
            let elResult = true;

            // validate required element
            if (el.classList.contains('ValidationRequired') || el.classList.contains('ValidationRequiredConsent')) {
                if (!this.validateRequired(el)) {
                    elResult = false;
                }
            }

            // validate email element
            if (elResult && el.classList.contains('ValidationEmail')) {
                if (!this.validateEmail(el)) {
                    elResult = false;
                }
            }

            // if validation fails
            if (!elResult) {
                result = false;

                // save first error, later scroll window to focus on this error
                if (!firstErr) {
                    firstErr = el.querySelector<HTMLElement>('.error-block-div');
                }
            }
        });

        // scroll window to this error
        if (firstErr) {
            window.scrollTo({
                top: (firstErr as HTMLElement).offsetTop,
                behavior: 'smooth',
            });
        }

        return result;
    }

    validateRequired(el: HTMLElement) {
        const input = el.querySelectorAll<HTMLInputElement>('input, select');
        const val = input?.item(0)?.value;
        const errMsg = el.querySelector<HTMLElement>('.error-block-div');
        const validationMsg = el.getAttribute('data-validation-required');

        if (input[0]?.type !== 'checkbox') {
            if (!val || val.trim() === '') {
                errMsg && (errMsg.innerHTML = validationMsg || '');

                errMsg && (errMsg.style.display = 'inline-block');

                return false;
            }
        } else {
            if (!input[0]?.checked) {
                errMsg && (errMsg.innerHTML = validationMsg || '');

                errMsg && (errMsg.style.display = 'inline-block');

                return false;
            }
        }

        errMsg && (errMsg.style.display = 'none');

        return true;
    }

    validateEmail(el: HTMLElement) {
        const input = el.querySelectorAll<HTMLInputElement>('input, select');
        const val = input?.item(0)?.value;
        const errMsg = el.querySelector<HTMLElement>('.error-block-div');
        const validationMsg = el.getAttribute('data-validation-email');

        // only validate when val is not empty or null, the other case will be handled by validateRequired
        if (val) {
            const re = /(^$)|(^[a-zA-Z0-9_.+-]+@[a-zA-Z0-9-]+\.[a-zA-Z0-9-.]+$)/;

            if (!re.test(val)) {
                errMsg && (errMsg.innerHTML = validationMsg || '');

                errMsg && (errMsg.style.display = 'inline-block');

                return false;
            }
        }

        return true;
    }
}

const pressReleaseSubscriptionFormManager = new PressReleaseSubscriptionFormManager({
    formSelector: ".pressreleasesubscriptionformblock form"
});

export default PressReleaseSubscriptionFormManager;
export { pressReleaseSubscriptionFormManager }
