const Tree = {
    listeners: [],

    addEventListeners(element, action, callback) {
        element.addEventListener(action, callback, false);
        this.listeners.push({ action, element, callback });
    },

    init() {
        const titles = Array.from(document.querySelectorAll('.tree a.title'));

        titles.forEach((title) => {
            const caret = document.createElement('i');
            caret.className = 'icon';
            caret.tabIndex = 0;
            title.prepend(caret);
            this.addEventListeners(caret, 'click', (event) => {
                event.preventDefault();
                title.classList.toggle('opened');
            });
            caret.addEventListener('keydown', (event) => {
                if (event.key === 'Enter') {
                    event.preventDefault();
                    event.stopPropagation();
                    title.classList.toggle('opened');
                }
            });
        });
    },

    destroy() {
        this.listeners.forEach(({ element, action, event }) => {
            element.removeEventListener(action, event);
        });
    },
};

export default Tree;
