const Accordion = {
    items: [],
    listeners: [],

    init(targetElement) {
        targetElement = targetElement || document;
        const accordions = targetElement.getElementsByClassName('accordion');

        Array.from(accordions).forEach((accordion) => {
            const items = accordion.getElementsByClassName('accordion-item');
            Array.from(items).forEach((item) => {
                const title = item.getElementsByClassName('accordion-title');
                title[0].tabIndex = 0;

                title[0].addEventListener('click', () => {
                    item.classList.toggle('open');
                });

                title[0].addEventListener('keydown', (event) => {
                    if (event.keyCode === 32 || event.keyCode === 13) {
                        item.classList.toggle('open');
                    }
                });

                this.listeners.push(title[0]);

                this.items.push(item);
            });
        });
    },

    destroy() {
        this.listeners.forEach((listener) => {
            listener.removeEventListener('click', () => { });
        });
    },
};

export default Accordion;