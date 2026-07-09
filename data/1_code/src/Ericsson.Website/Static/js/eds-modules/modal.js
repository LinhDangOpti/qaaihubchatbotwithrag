const Modal = {
    modalWrapper: null,
    modalWindow: null,
    modalContents: [],
    modalButtons: [],
    cancelButtons: [],
    scripts: [],

    addEventListeners(element, action, callback) {
        element.addEventListener(action, callback, false);
        this.scripts.push({ action, element, callback });
    },

    close(callback = null) {
        this.modalWrapper.classList.remove('modal--open');
        this.modalWrapper.tabIndex = -1;

        // custom for modal hotspots
        if (this.modalWindow && this.modalWindow.classList.contains('modal__hotspots')) {
            this.destroyModalHotspot();
        }

        const modelFeedbackLiked = document.querySelector('.feedback-header.liked');
        const modelFeedbackDisliked = document.querySelector('.feedback-header.disliked');

        // custom for modal feedback
        if (modelFeedbackLiked && modelFeedbackLiked.style.display == 'block') {
            setTimeout(() => {
                document.querySelector('button.sff-btn--tu').focus();
            }, 300);
        }else if (modelFeedbackDisliked && modelFeedbackDisliked.style.display == 'block') {
            setTimeout(() => {
                document.querySelector('button.sff-btn--td').focus();
            }, 300);
        }

        if (callback) {
            callback();
        }

        if (this.onClose) {
            this.onClose();
            this.onClose = null;
        }

        this.modalWindow.dispatchEvent(new Event('modalClose'));
    },

    openWithCloseEvent(content = null, onClose = () => { }) {
        this.onClose = onClose;
        this.open(content, null);
    },

    open(content = null, callback = () => { }, onClose = () => { }) {
        if (content && this.modalWindow) {
            this.modalWindow.prepend(content);
            this.modalContents = Array.from(this.modalWrapper.getElementsByClassName('modal__content'));
        }

        // custom for modal hotspots
        if (this.modalWindow && this.modalWindow.classList.contains('modal__hotspots')) {
            this.destroyModalHotspot();
        }
        // custom for modal feedback
        if (document.querySelectorAll('#feedbackform .input-field').length > 0) {
            setTimeout(() => {
                document.querySelector('#feedbackform .input-field').focus();
            }, 300);
        }
        if (this.modalWrapper) {
            this.modalWrapper.classList.add('modal--open');
            this.modalWrapper.tabIndex = 0;
            this.modalWrapper.focus();
            this.modalWrapper.dispatchEvent(new Event('modalOpen'));
        }

        if (callback) {
            callback();
        }
        if (onClose) {
            this.onClose = onClose;
        }
    },

    modalFromHTML(event) {
        event.preventDefault();
        const targetID = event.target.dataset.modal;

        this.modalContents.forEach((content) => {

            if (content.id === targetID) {
                content.classList.remove('modal__content--hidden');
            } else {
                content.classList.add('modal__content--hidden');
            }
        });
        this.open();
    },

    createWrapper(clickToClose, closeX) {
        if (this.modalWrapper) {
            return;
        }
        this.modalWrapper = document.createElement('div');
        this.modalWrapper.classList.add('modal', 'dotcom');
        this.modalWrapper.tabIndex = -1;

        this.modalWindow = document.createElement('div');
        this.modalWindow.classList.add('modal__window');

        this.closeX = document.createElement('i');
        this.closeBtn = document.createElement('button');
        if (closeX) {
            this.closeX.classList.add('icon', 'icon-cross');

            this.closeBtn.classList.add('modal__closeX');
            this.closeBtn.title = "Close";
            this.closeBtn.appendChild(this.closeX);

            this.modalWindow.appendChild(this.closeBtn);
            this.addEventListeners(this.closeBtn, 'click', () => this.close());
        }

        if (clickToClose) {
            this.addEventListeners(this.modalWrapper, 'click', () => this.close());
            this.addEventListeners(this.modalWindow, 'click', e => e.stopPropagation());
        }

        this.modalWrapper.appendChild(this.modalWindow);
        document.body.appendChild(this.modalWrapper);
        this.modalWrapper.addEventListener('keydown', (e) => {
            e = e || window.event;
            let isEscape = false;
            if ("key" in e) isEscape = (e.key === "Escape" || e.key === "Esc");
            if (isEscape) this.close();
        });
    },
    _contentModalIsInited(triggerElement, initedIfMissing = true) {
        if (!triggerElement) {
            return false;
        }
        const modalIsInited = triggerElement.classList.contains('inited');
        if (initedIfMissing) {
            triggerElement.classList.add('inited');
        }
        return modalIsInited;
    },
    async init(clickToClose = true, closeX = true) {
        this.createWrapper(clickToClose, closeX);
        const initModalContent = async () => {
            Array.from(document.querySelectorAll('.modal__content:not(.inited)')).forEach(async (modal) => {
                if (this._contentModalIsInited(modal)) {
                    return;
                }
                this.modalContents.push(modal);
                this.modalWindow.appendChild(modal);
            });
        }
        initModalContent();
        const initModalClick = async () => {
            Array.from(document.querySelectorAll('.modal__open:not(.inited)')).forEach(async (button) => {
                if (this._contentModalIsInited(button)) {
                    return;
                }
                this.addEventListeners(button, 'click', event => this.modalFromHTML(event));
            });
        }
        initModalClick();

        const initModalCancel = async () => {
            Array.from(document.querySelectorAll('.modal__cancel:not(.inited)')).forEach(async (button) => {
                if (this._contentModalIsInited(button)) {
                    return;
                }
                this.addEventListeners(button, 'click', () => this.close());
            });
        }
        initModalCancel();
    },

    destroy() {
        this.scripts.forEach(({ action, element, callback }) => {
            element.removeEventListener(action, callback);
        });
        if (this.modalWrapper.parentElement) {
            this.modalWindow.parentElement.removeChild(this.modalWindow);
            this.modalWrapper.parentElement.removeChild(this.modalWrapper);
        }
        this.modalContents.splice(0, this.modalContents.length);
    },

    destroyModalHotspot() {

        if (this.modalWindow && this.modalWindow.classList.contains('modal__hotspots')) {
            this.modalWindow.classList.remove('modal__hotspots');
            if (this.modalWindow.classList.contains('video-without-image-content')) this.modalWindow.classList.remove('video-without-image-content');
            if (this.modalWindow.classList.contains('modal__hotspot-image-gift')) this.modalWindow.classList.remove('modal__hotspot-image-gift');
            if (this.modalWindow.classList.contains('has-video')) this.modalWindow.classList.remove('has-video');
            this.modalWindow.querySelector('.modal__content-hotspot').remove();
        }
    }
};

export default Modal;
