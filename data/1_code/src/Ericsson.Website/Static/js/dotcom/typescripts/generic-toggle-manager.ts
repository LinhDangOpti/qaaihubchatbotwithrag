interface GenericToggleManagerModel {
    toggleSelector: string;
    closeSelector: string;
    removeSelector: string;
    isInitialized: string;
    isInitializedSelector: string;
    visibleClass: string;
    hiddenClass: string;
    headerSearchSelector: string;
    searchOpenClass: string;
    $w: Window;
    $body: HTMLElement;
    $buttons?: NodeListOf<HTMLElement> | null;
    $togglebuttons?: NodeListOf<HTMLElement> | null;
    $closebuttons?: NodeListOf<HTMLElement> | null;
    $removebuttons?: NodeListOf<HTMLElement> | null;
    addExtraBehavior: ($button: HTMLElement) => void;
    publishingEvents: {
        ON_TOGGLE: string;
    };
    initialize: () => void;
    addEvents: () => void;
    onCloseClick: (e: Event) => void;
    onRemoveClick: (e: Event) => void;
    onToggleClick: (e: Event) => void;
    onHashChange: (e: Event) => void;
    addExtraImmediateAction: ($button: HTMLElement) => void;
    onBodyClick: ($button: HTMLElement, e: Event) => void;
}

const GenericToggleManager: GenericToggleManagerModel = {
    toggleSelector: '.js-togglemanager',
    closeSelector: '.js-close',
    removeSelector: '.js-remove',
    isInitialized: 'is-initialized',
    isInitializedSelector: '.is-initialized',
    visibleClass: 'is-visible',
    hiddenClass: 'is-hidden',
    headerSearchSelector: '#headersearch',
    searchOpenClass: 'search-open',
    $w: window,
    $body: document.body,

    /**
     * Adds extra behavior to the given button element based on its dataset attributes.
     *
     * @param {$button} HTMLElement - The button element to add extra behavior to.
     * @return {void}
     */
    addExtraBehavior($button: HTMLElement) {
        const base = this;
        const extrabehavior = $button.dataset.extrabehavior;

        if (typeof extrabehavior === "string") {
            if (extrabehavior.includes("closeonbodyclick")) {
                base.$body.addEventListener('click', (e: Event) => {
                    const target = e.target as HTMLElement;

                    if($button.contains(target) || target === $button) {
                        base.onBodyClick.call(base, $button, e);
                    }
                });

                base.$body.addEventListener('keydown', (e: Event) => {
                    const target = e.target as HTMLElement;

                    if($button.contains(target) || target === $button) {
                        base.onBodyClick.call(base, $button, e);
                    }
                });
            }
        }
    },

    publishingEvents: {
        ON_TOGGLE: "generic-toggle-manager__toggled",
    },

    /**
     * Initializes the GenericToggleManager by adding event listeners and querying for elements.
     *
     * This function sets up the necessary event listeners for the GenericToggleManager to function properly.
     * It adds a listener for the 'GenericToggleManager-initialize' event, which will trigger the initialize function again.
     * It also adds a listener for the 'hashchange' event, which will trigger the onHashChange function.
     *
     * The function queries for various elements using the toggleSelector, closeSelector, and removeSelector properties.
     * It uses the :not() selector to exclude elements that have the isInitializedSelector class.
     * The resulting elements are stored in the $buttons, $togglebuttons, $closebuttons, and $removebuttons properties.
     *
     * Finally, the addEvents function is called to add any additional event listeners and behavior to the elements.
     *
     * @return {void} This function does not return anything.
     */
    initialize() {
        const base = this;    
        base.$w.addEventListener('GenericToggleManager-initialize', base.initialize.bind(base));
        base.$w.addEventListener('hashchange', base.onHashChange);
        base.$buttons = document.querySelectorAll<HTMLElement>([`${base.toggleSelector}:not(${base.isInitializedSelector})`, `${base.closeSelector}:not(${base.isInitializedSelector})`, `${base.removeSelector}:not(${base.isInitializedSelector})`].join(','));
        base.$togglebuttons = document.querySelectorAll<HTMLElement>(`${base.toggleSelector}:not(${base.isInitializedSelector})`);
        base.$closebuttons = document.querySelectorAll<HTMLElement>(`${base.closeSelector}:not(${base.isInitializedSelector})`);
        base.$removebuttons = document.querySelectorAll<HTMLElement>(`${base.removeSelector}:not(${base.isInitializedSelector})`);
        base.addEvents();
    },

    /**
     * Adds event listeners to the buttons and toggle buttons, and adds the isInitialized class to them.
     *
     * @return {void} This function does not return anything.
     */
    addEvents() {
        const base = this;

        base.$buttons?.forEach(function (button) {
            base.addExtraBehavior(button);
        });
        
        base.$togglebuttons?.forEach(item => {
            item.addEventListener('click', base.onToggleClick.bind(base));
            item.addEventListener('keydown', base.onToggleClick.bind(base));
            item.classList.add(base.isInitialized);
        });

        base.$closebuttons?.forEach(item => {
            item.addEventListener('click', base.onCloseClick.bind(base));
            item.addEventListener('keydown', base.onCloseClick.bind(base));
            item.classList.add(base.isInitialized)
        });

        base.$removebuttons?.forEach(item => {{
            item.addEventListener('click', base.onRemoveClick.bind(base));
            item.addEventListener('keydown', base.onRemoveClick.bind(base));
            item.classList.add(base.isInitialized)
        }});
    },

    /**
     * Handles the click or keydown event on the close button. Removes the visible class from the target element and its closest fieldset's toggle selector elements,
     * sets the aria-expanded attribute to "false" for all toggle selector elements, and dispatches a 'toggle-contracted' event on the button.
     *
     * @param {Event} e - The click or keydown event object.
     */
    onCloseClick(e: Event) {
        if ((e.type === "click") || ((e.type === "keydown") && e instanceof KeyboardEvent && (e.keyCode === 0 || e.keyCode === 13 || e.keyCode === 32))) {
            const base = this;
            const $button = e.currentTarget as HTMLElement;
            let target = $button.getAttribute('aria-controls');
            let $legend: NodeListOf<HTMLElement> | undefined;

            target = ((target?.indexOf('#') === -1) ? '#' : '') + target;
            document.querySelectorAll<HTMLElement>(target).forEach(item => {
                item.classList.remove(base.visibleClass);
            });
            $legend = document.querySelector<HTMLElement>(target)?.closest('fieldset')?.querySelectorAll<HTMLElement>(base.toggleSelector);

            $legend?.forEach(item => {
                item.setAttribute('aria-expanded', "false");
            });

            $button.dispatchEvent(new Event('toggle-contracted'));
        }
    },

    /**
     * Handles the click or keydown event when the remove button is clicked.
     *
     * @param {Event} e - The event object representing the click or keydown event.
     * @return {void} This function does not return anything.
     */
    onRemoveClick(e: Event) {
        if ((e.type === "click") || ((e.type === "keydown") && e instanceof KeyboardEvent && (e.keyCode === 0 || e.keyCode === 13 || e.keyCode === 32))) {
            const base = this;
            const $button = e.currentTarget as HTMLElement;
            let target = $button.getAttribute('aria-controls');

            target = ((target?.indexOf('#') === -1) ? '#' : '') + target;
            base.addExtraBehavior($button);
            document.querySelectorAll<HTMLElement>(target).forEach(item => {
                item.remove();
            });
        }
    },

    /**
     * Handles the click or keydown event on the toggle button. 
     * Toggles the visibility of the target element and dispatches events based on the state of the target element.
     *
     * @param {Event} e - The click or keydown event object.
     */
    onToggleClick(e: Event) {
        if ((e.type === "click") || ((e.type === "keydown") && e instanceof KeyboardEvent && (e.keyCode === 0 || e.keyCode === 13 || e.keyCode === 32))) {
            const base = this;
            const $button = e.currentTarget as HTMLElement;
            let target = $button.getAttribute('aria-controls');
            let $target: HTMLElement | null;
            e.stopPropagation();

            target = ((target?.indexOf('#') === -1) ? '#' : '') + target;
            $target = document.querySelector<HTMLElement>(target);
            base.addExtraImmediateAction($button);
            const hasExpanded = $target?.classList.contains(base.visibleClass);

            if (hasExpanded) {
                $target?.classList.remove(base.visibleClass);
                $button.setAttribute('aria-expanded', "false");
                $button.dispatchEvent(new Event('toggle-expanded'));

                if (target === base.headerSearchSelector) {
                    $target?.parentElement?.classList.remove(base.searchOpenClass);
                    base.$body.classList.remove(base.searchOpenClass);
                }
            } else {
                $target?.classList.add(base.visibleClass);
                $button.setAttribute('aria-expanded', "true");
                $button.dispatchEvent(new Event('toggle-contracted'));
                let focusedControl = $button.getAttribute("aria-control-focused");

                if (typeof focusedControl === "string") {
                    focusedControl = ((focusedControl.indexOf('#') === -1) ? '#' : '') + focusedControl;
                    document.querySelectorAll<HTMLElement>(focusedControl).forEach(item => {
                        item.focus();
                    });
                }

                if (target === base.headerSearchSelector) {
                    $target?.parentElement?.classList.add(base.searchOpenClass);
                    base.$body.classList.add(base.searchOpenClass);
                }

                const event = new CustomEvent(base.publishingEvents.ON_TOGGLE, {
                    detail: {
                        originalEvent: e,
                        hasExpanded: !hasExpanded,
                    },
                });
                e.target?.dispatchEvent(event);
            }
        }
    },

    /**
     * Handles the hash change event and triggers the corresponding toggle button if found.
     *
     * @param {Event} e - The hash change event object.
     * @return {void} This function does not return anything.
     */
    onHashChange(e: Event) {
        const base = this;
        base.$togglebuttons?.forEach(function (button) {
            if (button.getAttribute('aria-controls') === (window.location.hash + '').substring(1)) {
                if (button.classList.contains('js-softscroll') === false) {
                    button.click();
                    window.location.hash = '';
                }
                return false; // Only the first button found should be triggered
            }
        });
    },

    /**
     * Adds extra immediate action to the given button element based on its dataset attributes.
     *
     * @param {$button} HTMLElement - The button element to add extra immediate action to.
     * @return {void}
     */
    addExtraImmediateAction($button: HTMLElement) {
        const base = this;
        const extrabehavior = $button.dataset.extrabehavior;
        const targetSelector = '#' + $button.getAttribute('aria-controls');
        const $target = document.querySelector<HTMLElement>(targetSelector);
        let $targets: NodeListOf<HTMLElement> | null | undefined;
    
        if (typeof extrabehavior === "string") {
            if ($target) {
                if (extrabehavior.includes("closesiblings") || extrabehavior.includes("closesimilar")) {
                    const classarray = (typeof $target.getAttribute('class') !== "undefined") ? $target?.getAttribute('class')?.split(" ") : [];
                    const firstclass = (typeof classarray === "object" && classarray.length !== 0 && typeof classarray[0].length !== "undefined" && classarray[0].length !== 0) ? classarray[0] : "";
    
                    if (typeof firstclass === "string" && firstclass.length !== 0) {
                        $targets = $target.parentElement?.querySelectorAll<HTMLElement>('.' + firstclass + ':not(' + targetSelector + ')');
    
                        if (extrabehavior.includes("closesiblings")) {
                            if ($targets?.length === 0) {
                                $targets = $target.parentElement?.parentElement?.querySelectorAll<HTMLElement>('.' + firstclass + ':not(' + targetSelector + ')');
                            }

                            if ($targets?.length === 0) {
                                $targets = $target.parentElement?.parentElement?.parentElement?.querySelectorAll<HTMLElement>('.' + firstclass + ':not(' + targetSelector + ')');
                            }
                            if ($targets?.length === 0) {
                                $targets = $target.parentElement?.parentElement?.parentElement?.parentElement?.querySelectorAll<HTMLElement>('.' + firstclass + ':not(' + targetSelector + ')');
                            }
                        }
    
                        if (extrabehavior.includes("closesimilar")) {
                            $targets = $target.parentElement?.querySelectorAll<HTMLElement>('.' + firstclass);
                            const isIncludeTargetSelector = $targets && Array.from($targets).some(value => {
                                return value.className.includes(targetSelector);
                            })

                            if ($targets?.length === 0 || !isIncludeTargetSelector) {
                                $targets = $target.parentElement?.parentElement?.querySelectorAll<HTMLElement>('.' + firstclass + ':not(' + targetSelector + ')');
                            }

                            if ($targets?.length === 0 || !isIncludeTargetSelector) {
                                $targets = $target.parentElement?.parentElement?.parentElement?.querySelectorAll<HTMLElement>(`.${firstclass}:not(${targetSelector})`);
                            }

                            if ($targets?.length === 0 || !isIncludeTargetSelector) {
                                $targets = $target.parentElement?.parentElement?.parentElement?.parentElement?.querySelectorAll<HTMLElement>(`.${firstclass}:not(${targetSelector})`);
                            }
                        }
    
                        $targets?.forEach(function (o) {
                            const $targetelm = o;
                            const id = $targetelm.getAttribute('id');
                            const $targetelmbutton = document.querySelector<HTMLElement>("[aria-controls='" + id + "']");

                            $targetelm.classList.remove(base.visibleClass);
                            $targetelmbutton?.setAttribute('aria-expanded', "false");
                        });
    
                        if (extrabehavior.includes("addhiddenclass")) {
                            $targets?.forEach(item => {
                                item.classList.add(base.hiddenClass);
                            });
                        }
                    }
                }
    
                if (extrabehavior.includes("lazyloadimages")) {
                    window.dispatchEvent(new Event('lazyloadimages'));
                }
    
                if (extrabehavior.includes("addhiddenclass")) {
                    if ($target.classList.contains(base.visibleClass)) {
                        $target.classList.add(base.hiddenClass);
                    } else {
                        $target.classList.remove(base.hiddenClass);
                    }
                }
            }
        }
    },    

    /**
     * Handles the click or keydown event on the body. If the event is a click or a keydown event with the keyCode of 27 (ESC key),
     * it checks if the button has the attribute 'aria-expanded' set to "true" and does not have the class 'js-remove'. If so, it checks if the event target's id is not equal to the button's 'aria-controls' attribute and if the event target is a descendant of the element with the id specified in 'aria-controls'. If both conditions are met, it triggers a click event on the button.
     *
     * @param {HTMLElement} $button - The button element that triggered the event.
     * @param {Event} e - The click or keydown event object.
     */
    onBodyClick($button: HTMLElement, e: Event) {
        const base = this;

        if ((e.type === "click") || ((e.type === "keydown") && e instanceof KeyboardEvent && (e.keyCode === 27))) {
            const $eventtarget = e.target as HTMLElement;
            const buttontarget = $button.getAttribute('aria-controls');

            if (($button.getAttribute('aria-expanded') === "true" && !$button.classList.contains('js-remove')) || $button.classList.contains('js-remove')) {
                if (($eventtarget.getAttribute('id') !== buttontarget) &&
                    ($eventtarget?.closest('#' + buttontarget))) {
                    $button.click();
                }
            }
        }
    }
};

GenericToggleManager.initialize();

export {}
