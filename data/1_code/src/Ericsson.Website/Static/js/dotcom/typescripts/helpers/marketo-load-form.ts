import DataLayerService from "./dataLayerService";
import Modal from '@eds-modules/modal';

/* ---- NO NEED TO TOUCH ANYTHING BELOW THIS LINE! ---- */
const mktoFormChain = (config: {
    podId: string,
    formIds: string[],
}) => {
	/* const */
	const MKTOFORM_ID_ATTRNAME = "data-formId";
	
	/* fix inter-form label bug! */
	window.MktoForms2.whenRendered((form) => {
		const formEl = form.getFormElem()[0];
		const random = "_" + new Date().getTime() + Math.random();

		Array.from<HTMLLabelElement>(formEl.querySelectorAll("label[for]"))
        .map((labelEl) => {
            return {
                label : labelEl,
                for: formEl.querySelector('[id="' + labelEl.htmlFor + '"]')
            }
        })
        .forEach((labelDesc) => {
                if(labelDesc.for){
                    if(!labelDesc.for.hasAttribute("data-uniquified")){
                        labelDesc.for.id = labelDesc.for.id + random;
                        labelDesc.for.setAttribute("data-uniquified","true");
                    }

                    labelDesc.label.htmlFor = labelDesc.for.id;
                }
            });
	});

    // fix captcha duplicate
    window.MktoForms2.whenReady(() => {
        const allForms = window.MktoForms2.allForms();

        allForms.forEach(form => {
            const formEl = form.getFormElem()[0];
            const gCaptcha = formEl.querySelectorAll('.g-recaptcha');

            gCaptcha.forEach((el, index) => {
                if(index > 0) {
                    el.remove();
                }
            });
        });
    })

	/* chain, ensuring only one #mktoForm_nnn exists at a time */
	Array.from(config.formIds).forEach((formId) => {
		const formEls = Array.from<HTMLFormElement>(document.querySelectorAll("[" + MKTOFORM_ID_ATTRNAME + '="' + formId + '"]'));

		const loadFormCb = (formEls: HTMLFormElement[]) => {
			const formEl = formEls.shift();

            if(!formEl) {
                return;
            }

			formEl.id = "mktoForm_" + formId;
            const munchkinId = formEl.getAttribute('data-code');
            const loadForm = window.MktoForms2.loadForm.bind(window.MktoForms2,config.podId,munchkinId,formId);

			loadForm((form) => {
				formEl.id = "";
				if (formEls.length) {
					loadFormCb(formEls);
				}

                const submitButton = formEl.querySelector('[type="submit"]');
                const textSubmit = submitButton?.textContent;

                // redirect form success
                form.onSuccess((values, followUpUrl) => {
                    DataLayerService.sendMktoLeadEvent({
                        'mktoFormId': form.getId()
                    });

                    const redirectUrl = formEl.getAttribute('data-redirecturl');
                    const model = formEl.getAttribute('data-model')?.trim().toLowerCase();
                    const thankYouEl = formEl.parentElement?.querySelector('.thankyou-message') || document.querySelector('.thankyou-message');

                    // show inline message
                    if(thankYouEl && model === 'message') {
                        thankYouEl?.removeAttribute('style');

                        formEl.remove();

                        // scroll window to thank you message element
                        if(thankYouEl) {
                            const targetPosition = thankYouEl.getBoundingClientRect().top + window.scrollY;
                            const header = document.querySelector<HTMLElement>('#eTopNavigation');

                            window.scrollTo({
                                top: targetPosition - (header?.offsetHeight || 0) - 20,
                                behavior: 'smooth'
                            });
                        }

                        resetForm(formEl, textSubmit);

                        return false;
                    }
    
                    // redirect to new page
                    if (redirectUrl && model === 'url') {
                        location.href = redirectUrl;
    
                        return false;
                    }

                    // show popup message
                    if (thankYouEl && model === 'popup') {
                        const cloneThankYouEl = thankYouEl.cloneNode(true) as HTMLElement;
                        const id = `modal-marketo-form-${form.getId()}`;
                        
                        const modelContent = document.createElement('div');
                        modelContent.className = 'modal__content';
                        modelContent.id = id;
                        modelContent.setAttribute("data-keyboard", "false");
                        modelContent.setAttribute("data-backdrop", "static");
                        modelContent.appendChild(cloneThankYouEl);
                        cloneThankYouEl?.removeAttribute('style');

                        Modal.init();

                        // element has been create after init
                        const modalWrapper = Modal.modalWrapper as unknown as HTMLElement;

                        // if model contain automated highlight block then add a custom class to it
                        if(cloneThankYouEl.querySelector<HTMLElement>('.automated-highlight-block')) {
                            cloneThankYouEl.classList.add('thankyou-message--margin-top');
                            modalWrapper?.classList.add('modal--medium');
                        }

                        Modal.open(modelContent as unknown as null);

                        (Modal.modalWindow as unknown as HTMLElement)?.addEventListener('modalClose', () => {
                            if(modalWrapper.querySelector('.thankyou-message')) {
                                Modal.destroy();
                                Modal.modalWrapper = null;
                                Modal.modalWindow = null;
                                Modal.modalContents = [];
                            }
                        });

                        resetForm(formEl, textSubmit);
    
                        return false;
                    }
                    
                    if (followUpUrl !== undefined) {
                        location.href = followUpUrl;
    
                        return false;
                    }
                });
			});
		};

        loadFormCb(formEls);
	});

    const resetForm = (formEl: HTMLFormElement, textSubmit?: string | null) => {
        const submitButton = formEl.querySelector('[type="submit"]');

        formEl.reset();
        submitButton && textSubmit && (submitButton.textContent = textSubmit);
        submitButton?.removeAttribute('disabled');
    }
}

/**
 * Function to load a Marketo form and handle its success callback.
 *
 * @param {type} marketoCode - The Marketo code.
 * @param {type} formId - The form ID.
 * @param {type} redirectUrl - The URL to redirect to.
 * @return {type} The success status of loading the form.
 */
const marketoLoadForm = ({
    formIds
}: {
    formIds: string[];
}) => {
    mktoFormChain({
        podId: "//foryou.ericsson.com",
        formIds,
    });
}

export { marketoLoadForm }