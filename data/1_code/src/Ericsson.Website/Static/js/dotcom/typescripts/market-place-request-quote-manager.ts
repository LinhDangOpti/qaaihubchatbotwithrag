
import DataLayerService from './helpers/dataLayerService';
import RequestQuoteFormValidator from './helpers/requestQuoteFormValidator';

interface MarketplaceRequestQuoteManagerConstructorModel {
    currentProductId?: string;
    currentProductName?: string;
    currentProductUrl?: string;
    requestLocation?: string;
    closeModalInterval?: number;
    isFormSubmittedSuccessfully: boolean;
    requestQuoteButtonSelector: string;
    requestQuoteModalSelector: string;
    productNameSelector: string;
    productIdSelector: string;
    hiddenProductNameSelector: string;
    hiddenProductIdSelector: string;
    sendRequestButtonSelector: string;
    cancelRequestButtonSelector: string;
    closeModalButtonSelector: string;
    customerNameInputSelector: string;
    customerEmailInputSelector: string;
    customerConfirmEmailInputSelector: string;
    quotationInputSelector: string;
    agreementInputSelector: string;
    requestQuoteFormSelector: string;
    spinSelector: string;
    formMessageSelector: string;
    formMessageTextSelector: string;
    formContentSelector: string;
    emailContentSelector: string;
}

class MarketplaceRequestQuoteManager {
    currentProductId?: string;
    currentProductName?: string;
    currentProductUrl?: string;
    requestLocation?: string;
    closeModalInterval?: NodeJS.Timeout;
    isFormSubmittedSuccessfully: boolean;
    requestQuoteButtonSelector: string;
    requestQuoteModalSelector: string;
    productNameSelector: string;
    productIdSelector: string;
    hiddenProductNameSelector: string;
    hiddenProductIdSelector: string;
    sendRequestButtonSelector: string;
    cancelRequestButtonSelector: string;
    closeModalButtonSelector: string;
    customerNameInputSelector: string;
    customerEmailInputSelector: string;
    customerConfirmEmailInputSelector: string;
    quotationInputSelector: string;
    agreementInputSelector: string;
    requestQuoteFormSelector: string;
    spinSelector: string;
    formMessageSelector: string;
    formMessageTextSelector: string;
    formContentSelector: string;
    emailContentSelector: string;
    formValidator: RequestQuoteFormValidator;

    constructor({
        isFormSubmittedSuccessfully,
        requestQuoteButtonSelector,
        requestQuoteModalSelector,
        productNameSelector,
        productIdSelector,
        hiddenProductNameSelector,
        hiddenProductIdSelector,
        sendRequestButtonSelector,
        cancelRequestButtonSelector,
        closeModalButtonSelector,
        customerNameInputSelector,
        customerEmailInputSelector,
        customerConfirmEmailInputSelector,
        quotationInputSelector,
        agreementInputSelector,
        requestQuoteFormSelector,
        spinSelector,
        formMessageSelector,
        formMessageTextSelector,
        formContentSelector,
        emailContentSelector,
    }: MarketplaceRequestQuoteManagerConstructorModel) {
        this.isFormSubmittedSuccessfully = isFormSubmittedSuccessfully;
        this.requestQuoteButtonSelector = requestQuoteButtonSelector;
        this.requestQuoteModalSelector = requestQuoteModalSelector;
        this.productNameSelector = productNameSelector;
        this.productIdSelector = productIdSelector;
        this.hiddenProductNameSelector = hiddenProductNameSelector;
        this.hiddenProductIdSelector = hiddenProductIdSelector;
        this.sendRequestButtonSelector = sendRequestButtonSelector;
        this.cancelRequestButtonSelector = cancelRequestButtonSelector;
        this.closeModalButtonSelector = closeModalButtonSelector;
        this.customerNameInputSelector = customerNameInputSelector;
        this.customerEmailInputSelector = customerEmailInputSelector;
        this.customerConfirmEmailInputSelector = customerConfirmEmailInputSelector;
        this.quotationInputSelector = quotationInputSelector;
        this.agreementInputSelector = agreementInputSelector;
        this.requestQuoteFormSelector = requestQuoteFormSelector;
        this.spinSelector = spinSelector;
        this.formMessageSelector = formMessageSelector;
        this.formMessageTextSelector = formMessageTextSelector;
        this.formContentSelector = formContentSelector;
        this.emailContentSelector = emailContentSelector;
        this.formValidator = new RequestQuoteFormValidator(this.requestQuoteFormSelector);

        this.init();
    }

    /**
     * This method is responsible for initializing the `MarketPlaceRequestQuoteManager` class.
     * 
     * It performs the following operations:
     * 
     * 1. It calls the `registerEventHandler` method to set up event listeners for various elements on the page.
     * 
     * This method should be called when the page loads to ensure that all event handlers are set up correctly.
     */
    init() {
        this.listenForRegisterRequestQuoteEvent();
        this.registerEventHandler();
    }

    /**
     * This method is responsible for listening for the 'register-request-quote-event' event.
     * 
     * It performs the following operations:
     * 
     * 1. It adds a 'click' event listener to the document to handle the close event when clicking outside the modal.
     *    - On click, it prevents the default action and fires a cancel quote event to the data layer.
     * 
     * This method should be called when the page loads to ensure that all event handlers are set up correctly.
     */
    listenForRegisterRequestQuoteEvent() {
        document.addEventListener('register-request-quote-event', (e: Event) => {
            this.registerEventHandler();
        });
    }

    /**
     * This method is responsible for registering event handlers for various elements on the page.
     * 
     * It performs the following operations:
     * 
     * 1. It selects all the elements that match the `requestQuoteButtonSelector` and adds a 'click' event listener to each of them.
     *    - On click, it prevents the default action, sets the current product details, resets the form in the modal, opens the modal, refreshes the captcha, resets the modal state, and sends a request quote event to the data layer.
     * 
     * 2. It adds a 'mouseup' event listener to the document to handle the close event when clicking outside the modal.
     * 
     * 3. It selects all the elements that match the `sendRequestButtonSelector` and are not already bound, and adds a 'click' event listener to each of them.
     *    - On click, it prevents the default action, hides the custom message, validates the form, shows a spinner, sends a POST request to '/MarketplaceRequestProductQuote', handles the response, and finally hides the spinner.
     * 
     * 4. It selects all the elements that match the `cancelRequestButtonSelector` and are not already bound, and adds a 'click' event listener to each of them.
     *    - On click, it prevents the default action and fires a cancel quote event to the data layer.
     * 
     * 5. It selects all the elements that match the `closeModalButtonSelector` and are not already bound, and adds a 'click' event listener to each of them.
     *    - On click, it prevents the default action and fires a cancel quote event to the data layer.
     */
    registerEventHandler() {
        const requestQuoteButtons = document.querySelectorAll<HTMLElement>(this.requestQuoteButtonSelector);

        requestQuoteButtons.forEach((btn: HTMLElement) => {
            btn.addEventListener('click', (e) => {
                e.preventDefault();

                this.currentProductName = btn.dataset.productname;
                this.currentProductId = btn.dataset.productid;
                this.currentProductUrl = location.protocol + '//' + location.host + btn.dataset.url;
                this.requestLocation = btn.dataset.location;

                this.setTextContent(this.productNameSelector, this.currentProductName);
                this.setTextContent(this.productIdSelector, this.currentProductId);

                this.setValueInput(this.hiddenProductNameSelector, this.currentProductName);
                this.setValueInput(this.hiddenProductIdSelector, this.currentProductId);

                document.querySelector<HTMLFormElement>(this.requestQuoteModalSelector + ' form')?.reset();

                this.emptyHtml(this.formMessageTextSelector);

                const requestQuoteModal = document.querySelector(this.requestQuoteModalSelector);
                if(requestQuoteModal && requestQuoteModal.parentElement) {
                    requestQuoteModal.parentElement.style.maxHeight = 'calc(100% - 4rem)';
                }

                import("@eds-modules/modal").then((module) => {
                    module.default.open();
                });

                this.refreshCaptcha();

                this.resetModalState();

                // add GTM data layer to request quote button
                DataLayerService.sendRequestQuoteEvent({
                    productId: this.currentProductId,
                    productURL: this.currentProductUrl,
                    requestLocation: this.requestLocation,
                });
            });
        });

        // handle close event when click outside the modal
        document.addEventListener('mouseup', (e: Event) => {
            const container = document.querySelector<HTMLElement>('.modal__window');
            const target = e.target as HTMLElement;

            if (
                !container?.isEqualNode(target) &&
                !container?.contains(target) &&
                document.querySelectorAll('.modal--open').length > 0 &&
                !this.isFormSubmittedSuccessfully
            ) {
                this.fireCancelQuoteGtm();
            }
        });

        const sendRequestButtons = document.querySelectorAll<HTMLElement>(this.sendRequestButtonSelector + ':not(.bound)');

        sendRequestButtons.forEach((el: HTMLElement) => {
            el.classList.add('bound');

            el.addEventListener('click', (e) => {
                e.preventDefault();
    
                // hide custom message
                document.querySelectorAll<HTMLElement>(this.formMessageSelector).forEach((formMessage: HTMLElement) => {
                    formMessage.classList.add('hidden');
                });;
    
                const isValid = this.formValidator.valid();
    
                if (isValid) {
                    // show spin
                    document.querySelectorAll<HTMLElement>(this.spinSelector).forEach((spin: HTMLElement) => {
                        spin.classList.remove('hidden');
                    });
    
                    const form = document.querySelector<HTMLFormElement>(this.requestQuoteFormSelector);
                    const submitData = form && new FormData(form);
    
                    fetch('/MarketplaceRequestProductQuote', {
                        method: 'POST',
                        body: submitData,
                    })
                        .then(response => response.json())
                        .then(response => {
                            // show message
                            document.querySelectorAll<HTMLElement>(this.formMessageSelector).forEach((formMessage: HTMLElement) => {
                                formMessage.classList.remove('hidden');
                            });
    
                            if (response.succeeded) {
                                this.isFormSubmittedSuccessfully = true;
    
                                document.querySelectorAll<HTMLElement>(this.formMessageSelector).forEach((formMessage: HTMLElement) => {
                                    formMessage.classList.remove('error');
                                });

                                const emailContent = document.querySelector(this.emailContentSelector);

                                if(emailContent) {
                                    emailContent.classList.remove('hidden');
                                    emailContent.innerHTML = response.result.replace(/(?:\r\n|\r|\n)/g, '<br>');
                                }

                                document.querySelectorAll<HTMLElement>(this.formContentSelector).forEach((formContent: HTMLElement) => {
                                    formContent.classList.add('hidden');
                                });
    
                                // Add GTM data layer
                                DataLayerService.sendSubmitQuoteEvent({
                                    productId: this.currentProductId,
                                    productURL: this.currentProductUrl,
                                    requestLocation: this.requestLocation,
                                });
    
                                // close modal after 5 seconds
                                this.closeModalInterval = setInterval(this.closeModal.bind(this), 7000);

                                setTimeout(() => {
                                    clearInterval(this.closeModalInterval);
                                }, 7000);
                            } else {
                                document.querySelectorAll<HTMLElement>(this.formMessageSelector).forEach((formMessage: HTMLElement) => {
                                    formMessage.classList.add('error');
                                });
    
                                document.querySelectorAll<HTMLElement>(this.formMessageTextSelector).forEach((formMessageText: HTMLElement) => {
                                    formMessageText.innerHTML = response.responseError || form?.dataset.errormessage;
                                });
    
                                this.refreshCaptcha();
                            }
                        })
                        .catch(error => {
                            console.log('Error: ' + error);
    
                            // show message
                            const formMessage = document.querySelector(this.formMessageSelector);

                            if(formMessage) {
                                formMessage.classList.add('error');
                                formMessage.classList.remove('hidden');
                            }

                            const formMessageText = document.querySelector(this.formMessageTextSelector);

                            if(formMessageText) {
                                formMessageText.innerHTML = form?.dataset.errormessage || '';
                            }
    
                            this.refreshCaptcha();
                        })
                        .finally(() => {
                            // hide spin
                            document.querySelectorAll<HTMLElement>(this.spinSelector).forEach((spin: HTMLElement) => {
                                spin.classList.add('hidden');
                            });
                        });
                }
            });
        });

        document.querySelectorAll<HTMLElement>(this.cancelRequestButtonSelector + ':not(.bound)').forEach((cancelRequestButton: HTMLElement) => {
            cancelRequestButton.classList.add('bound');
            cancelRequestButton.addEventListener('click', (e: Event) => {
                e.preventDefault();
                this.fireCancelQuoteGtm();
            });
        });

        document.querySelectorAll<HTMLElement>(this.closeModalButtonSelector + ':not(.bound)').forEach((closeModalButton: HTMLElement) => {
            closeModalButton.addEventListener('click', (e) => {
                e.preventDefault();
                this.fireCancelQuoteGtm();
            });
        });
    }

    /**
     * This method is responsible for resetting the state of the modal form.
     * 
     * It performs the following operations:
     * 
     * 1. It selects the form element and resets it.
     * 
     * 2. It selects the form message element and hides it while also removing any error classes.
     * 
     * 3. It selects the spinner element and hides it.
     * 
     * 4. It selects the form content element and makes it visible.
     * 
     * 5. It selects the email content element, hides it, and clears its inner HTML.
     * 
     * 6. It sets the `isFormSubmittedSuccessfully` property to false.
     * 
     * This method should be called whenever the modal form needs to be reset, such as when the form is closed or a new form is opened.
     */
    resetModalState() {
        const form = document.querySelector<HTMLFormElement>(this.requestQuoteFormSelector);
        form?.reset();

        const formMessage = document.querySelector(this.formMessageSelector);

        if(formMessage) {
            formMessage.classList.add('hidden');
            formMessage.classList.remove('error');
        }

        const spin = document.querySelector(this.spinSelector);

        if(spin) {
            spin.classList.add('hidden');
        }

        const formContent = document.querySelector(this.formContentSelector);

        if(formContent) {
            formContent.classList.remove('hidden');
        }

        const emailContent = document.querySelector(this.emailContentSelector);

        if(emailContent) {
            emailContent.classList.add('hidden');
            emailContent.innerHTML = '';
        }

        this.isFormSubmittedSuccessfully = false;
    }

    /**
     * This method is responsible for refreshing the CAPTCHA on the page.
     * 
     * It performs the following operations:
     * 
     * 1. It selects all the elements that match the '.cf-turnstile' selector and retrieves the site key from the first element.
     * 
     * 2. If there is exactly one element that matches the '.cf-turnstile' selector and the site key exists, it selects all the 'iframe' elements within the first '.cf-turnstile' element.
     * 
     * 3. If there is exactly one 'iframe' element within the first '.cf-turnstile' element, it calls the `reset` method on the `turnstile` object in the global `window` object, passing the ID of the 'iframe' element as an argument.
     * 
     * This method should be called whenever the CAPTCHA needs to be refreshed, such as when the form is reset or a new form is opened.
     */
    refreshCaptcha() {
        const captchaContainer = document.querySelectorAll<HTMLElement>('.cf-turnstile');
        const siteKey = captchaContainer[0].dataset.sitekey;

        if (captchaContainer.length === 1 && siteKey) {
            const widget = captchaContainer[0].querySelectorAll('iframe');

            if (widget.length === 1) {
                window.turnstile?.reset(widget[0].id);
            }
        }
    }

    /**
     * This method is responsible for closing the modal.
     * 
     * It performs the following operations:
     * 
     * 1. It clears the interval set by `this.closeModalInterval`.
     * 
     * 2. It calls the `close` method on the `Modal` object to close the modal.
     * 
     * This method should be called whenever the modal needs to be closed, such as when the user clicks on the close button or when the form submission is successful.
     */
    closeModal() {
        clearInterval(this.closeModalInterval);

        import("@eds-modules/modal").then((module) => {
            module.default.close();
        });
    }

    /**
     * This method is responsible for sending a cancel quote event to the data layer.
     * 
     * It sends the current product ID, product URL, and request location as part of the event.
     * 
     * This method should be called whenever a quote request is cancelled.
     */
    fireCancelQuoteGtm() {
        DataLayerService.sendCancelQuoteEvent({
            productId: this.currentProductId,
            productURL: this.currentProductUrl,
            requestLocation: this.requestLocation,
        });
    }

    /**
     * This method is responsible for emptying the HTML content of all elements that match the provided selector.
     * 
     * It selects all the elements that match the provided selector and sets their inner HTML to an empty string.
     * 
     * This method should be called whenever the HTML content of certain elements needs to be cleared.
     */
    emptyHtml(selector: string) {
        document.querySelectorAll<HTMLElement>(selector).forEach((el: HTMLElement) => {
            el.innerHTML = '';
        });
    }

    /**
     * This method is responsible for setting the text content of all elements that match the provided selector.
     * 
     * It selects all the elements that match the provided selector and sets their text content to the provided text or an empty string if no text is provided.
     * 
     * This method should be called whenever the text content of certain elements needs to be updated.
     */
    setTextContent(selector: string, text?: string) {
        document.querySelectorAll<HTMLElement>(selector).forEach((el: HTMLElement) => {
            el.textContent = (text || "");
        });
    }

    /**
     * This method is responsible for setting the value of all input elements that match the provided selector.
     * 
     * It selects all the input elements that match the provided selector and sets their value to the provided value or an empty string if no value is provided.
     * 
     * This method should be called whenever the value of certain input elements needs to be updated.
     */
    setValueInput(selector: string, value?: string) {
        document.querySelectorAll<HTMLInputElement>(selector).forEach((el: HTMLInputElement) => {
            el.value = (value || "");
        });
    }
}

const marketplaceRequestQuoteManager = new MarketplaceRequestQuoteManager({
    requestQuoteButtonSelector: '.mkpl-request-quote-btn',
    requestQuoteModalSelector: '#Modal-RequestQuote',
    productNameSelector: '#productName',
    productIdSelector: '#productId',
    hiddenProductNameSelector: '#hidProductName',
    hiddenProductIdSelector: '#hidProductId',
    sendRequestButtonSelector: '#sendRequest',
    cancelRequestButtonSelector: '#cancelRequest',
    closeModalButtonSelector: '.modal__closeX',
    customerNameInputSelector: '#customerName',
    customerEmailInputSelector: '#customerEmail',
    customerConfirmEmailInputSelector: '#customerConfirmEmail',
    quotationInputSelector: '#quotation',
    agreementInputSelector: '#agreement',
    requestQuoteFormSelector: '#quoteForm',
    spinSelector: '.loader-icon',
    formMessageSelector: '.form-msg',
    formMessageTextSelector: '.form-msg__txt',
    formContentSelector: "#formContent",
    emailContentSelector: "#resultContent",
    isFormSubmittedSuccessfully: false
});


export default MarketplaceRequestQuoteManager;
export { marketplaceRequestQuoteManager };
