function Dialog() {
    this._dialog = null;
    this._backDrop = null;
    this._closeIcon = null;
};
Dialog.prototype.closeDialog = function (event, isFocusOnSkipNavigation = false) {
    event.stopPropagation();
    const self = this;
    this._dialog.classList.add('animate');
    this._backDrop.classList.add('animate');
    document.body.classList.remove('has-dialog');
    setTimeout(() => {
        document.body.removeChild(self._backDrop);
    }, 800);
    window.focus();
    document.getElementById('SkipNavigation').focus();
    if(!isFocusOnSkipNavigation){
        if (document.activeElement) {
            document.activeElement.blur();
        }
    }
}
Dialog.prototype.generateDialog = function (contentElement) {
    const self = this;

    // backdrop
    this._backDrop = document.createElement('div');
    this._backDrop.classList.add('dialog-backdrop', 'animate', 'video-dialog-backdrop');
    this._backDrop.addEventListener('click', e => self.closeDialog(e), { once: true });
    this._backDrop.tabIndex = 0;

    // dialog element
    this._dialog = document.createElement('div');
    this._dialog.classList.add('video-dialog', 'animate');
    this._dialog.addEventListener('click', e => e.stopPropagation());

    // close
    this._closeIcon = document.createElement('div');
    this._closeIcon.classList.add('video-dialog-close');
    this._closeIcon.tabIndex = 0;
    this._closeIcon.textContent = "Close Video";
    this._closeIcon.addEventListener('click', e => {
        e.preventDefault();
        e.stopPropagation();
        self.closeDialog(e);
    });
    this._closeIcon.addEventListener('keypress', e => {
        e.preventDefault();
        e.stopPropagation();
        if(e.key === 'Enter' || e.code === 'Space'){
            self.closeDialog(e, true);
        }
    });

    const dialogContent = contentElement.cloneNode(true);
    this._dialog.appendChild(dialogContent);
    this._dialog.appendChild(this._closeIcon);
    this._backDrop.appendChild(this._dialog);
    document.body.appendChild(this._backDrop);
    document.body.classList.add('has-dialog');

    this._backDrop.focus();

    setTimeout(() => {
        self._backDrop.classList.remove('animate');
        self._dialog.classList.remove('animate');
    });
    return dialogContent;
}
Dialog.prototype.initAsync = function (element) {
    const self = this;
    return new Promise((resolve, reject) => {
        const dialogContent = self.generateDialog(element);
        resolve(dialogContent);
    });
}
Dialog.prototype.destroy = function () {
    this._dialog = null;
    this._dialog = null;
    this._backDrop = null;
};
export default Dialog;