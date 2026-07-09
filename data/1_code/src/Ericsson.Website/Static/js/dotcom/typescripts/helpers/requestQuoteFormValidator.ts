import { ZodBoolean, ZodEffects, ZodError, ZodString, ZodLiteral, z } from "zod";

/**
 * Enum representing the fields in the Request Quote Form.
 */
enum RequestQuoteFormFieldsModel {
    customerName = "customerName",
    customerEmail = "customerEmail",
    customerConfirmEmail = "customerConfirmEmail",
    quotation = "quotation",
    agreement = "agreement"
}

/**
 * Type representing the Request Quote Form fields model.
 * @typedef {Object} RequestQuoteFormFieldsModelType
 * @property {string | boolean} [key] - The key in the Request Quote Form fields model.
 */
type RequestQuoteFormFieldsModelType = {
    [key in RequestQuoteFormFieldsModel]?: string | boolean;
};

/**
 * Array containing the key fields in the Request Quote Form.
 * @constant
 */
const RequestQuoteFormKeyFields = [
    RequestQuoteFormFieldsModel.customerName,
    RequestQuoteFormFieldsModel.customerEmail,
    RequestQuoteFormFieldsModel.customerConfirmEmail,
    RequestQuoteFormFieldsModel.quotation,
    RequestQuoteFormFieldsModel.agreement
];

/**
 * Class representing a validator for the Request Quote Form.
 * @class
 */
class RequestQuoteFormValidator {
    customerNameSchema?: ZodString;
    customerEmailSchema?: ZodString;
    customerConfirmEmailSchema?: ZodEffects<ZodString>;
    quotationSchema?: ZodString;
    agreementSchema?: ZodLiteral<true>;
    form: HTMLElement | null;
    values: RequestQuoteFormFieldsModelType = {};
    errors: Map<RequestQuoteFormFieldsModel, string> = new Map();

    /**
     * The constructor for the RequestQuoteFormValidator class.
     * @param {string} formSelector - The CSS selector for the form element.
     */
    constructor(formSelector: string) {
        this.customerNameSchema = z.string({ required_error: "This field is required." })
            .min(1, { message: "This field is required." })
            .min(3, { message:  "Please enter at least 3 characters." })
            .max(50, { message: "Please enter no more than 50 characters." });
        this.customerEmailSchema = z.string({ required_error: "This field is required." })
            .min(1, { message: "This field is required." })
            .email({ message: "Please enter a valid email address." });
        this.customerConfirmEmailSchema = z.string({ required_error: "This field is required." })
            .min(1, { message: "This field is required." })
            .email({ message: "Please enter a valid email address." })
            .refine((data: string) => {
                return data === this.values.customerEmail;
            },
            { message: "Please enter the same value again." }
        );
        this.quotationSchema = z.string({ required_error: "This field is required." })
            .min(1, { message: "This field is required." })
            .min(3, { message: "Please enter at least 3 characters." })
            .max(1000, { message: "Please enter no more than 1000 characters." });
        this.agreementSchema = z.literal(true, {
            errorMap: () => {
                return {
                    message: "This field is required."
                }
            }
        });
        this.form = document.querySelector<HTMLElement>(formSelector);

        if(!this.form) {
            return;
        }

        this.init();
    }

    /**
     * Initializes the form validator.
     */
    init() {
        this.registerEvents();
    }

    /**
     * Registers events for the form fields.
     */
    registerEvents() {
        RequestQuoteFormKeyFields.forEach((key: RequestQuoteFormFieldsModel) => {
            const el = this.form?.querySelector<HTMLInputElement>(`[name="${key}"]`);

            if(['checkbox', 'radio'].includes(el?.type || "")) {
                el?.addEventListener('change', () => {
                    this.validateField(key, this[key + 'Schema']);
                });
            } else {
                el?.addEventListener('input', () => {
                    this.validateField(key, this[key + 'Schema']);
                });
            }
        });

        this.form?.addEventListener('submit', (e: Event) => {
            this.validateFields();

            if(!this.isValid()) {
                e.preventDefault();
            }
        });
    }

    /**
     * Validates all form fields.
     */
    validateFields() {
        // reset errors
        this.errors = new Map();

        // validate all fields
        RequestQuoteFormKeyFields.forEach((key: RequestQuoteFormFieldsModel) => {
            this.validateField(key, this[key + 'Schema']);
        });
    }

    /**
     * Validates a specific form field.
     * @param {RequestQuoteFormFieldsModel} key - The key of the field to validate.
     * @param {ZodString | ZodBoolean | ZodEffects<ZodString>} schema - The schema to use for validation.
     * @returns {boolean} - Returns true if the field is valid, false otherwise.
     */
    validateField(key: RequestQuoteFormFieldsModel, schema: ZodString | ZodBoolean | ZodEffects<ZodString>) {
        const el = this.form?.querySelector<HTMLInputElement>(`[name="${key}"]`);
        let value: string | boolean | undefined = el?.value;

        if(['checkbox', 'radio'].includes(el?.type || "")) {
            value = el?.checked;
        }

        this.values[key] = value;

        try {
            schema.parse(value);

            this.form?.querySelector<HTMLLabelElement>(`#${key}-error`)?.remove();
            el?.classList.remove('error');
            this.errors.delete(key);

            return true;
        } catch (error) {
            if (error instanceof ZodError) {
                // remove old message
                this.form?.querySelector<HTMLLabelElement>(`#${key}-error`)?.remove();

                // add new message
                el?.insertAdjacentHTML("afterend", `<label id="${key}-error" class="error" for="${key}" style="">${error.errors[0].message}</label>`);
                el?.classList.add('error');
                this.errors.set(key, error.errors[0].message);
            }

            return false;
        }
    }

    /**
     * Checks if the form is valid.
     * @returns {boolean} - Returns true if the form is valid, false otherwise.
     */
    isValid() {
        return this.errors.size === 0;
    }

    /**
     * Gets the form errors.
     * @returns {Map<RequestQuoteFormFieldsModel, string>} - Returns a map of form errors.
     */
    getErrors() {
        return this.errors;
    }

    /**
     * Validates the form and checks if it is valid.
     * @returns {boolean} - Returns true if the form is valid, false otherwise.
     */
    valid() {
        this.validateFields();

        return this.isValid();
    }
}

export default RequestQuoteFormValidator;
