const Notification = {
    listeners: [],
    notification: null,
    showAfter: 45,
    hideAfter: null,
    showTimeout: null,

    addEventListeners(element, action, callback) {
        element.addEventListener(action, callback, false);
        this.listeners.push({ action, element, callback });
    },

    init() {
        this.notification = document.querySelector('.notification');
        this.closeIcon = document.querySelector('.notification .close');
        this.notification.tabIndex = 0;
        this.closeIcon.tabIndex = 0;

        this.showAfter = this.notification.dataset.showafter;
        this.hideAfter = this.notification.dataset.hideafter;

        this.notification.focus;

        this.addEventListeners(this.closeIcon, 'click', () => {
            this.notification.classList.remove('open');
        });
        this.addEventListeners(this.closeIcon, 'keydown', (e) => {
            if (e.which == 13) {
                this.notification.classList.remove('open');
                document.getElementById('SkipNavigation').focus();
            }
        });

    },

    destroy() {
        this.listeners.forEach(({ element, action, event }) => {
            element.removeEventListener(action, event);
        });
    },
};

export default Notification;
