const Dialog = {
  dialogs: [],
  openDialog: [],

  closeDialog(event, dialogContent) {
    const dialogs = document.querySelectorAll('.dialog img');
    event.stopPropagation();
    if (event.target !== dialogContent) {
      return;
    }
    this.openDialog.forEach((open) => {
      open.classList.add('animate');
      open.removeEventListener('click', () => { });
      setTimeout(() => {
        document.body.removeChild(open);
      }, 1000);
    });
    this.openDialog = [];
    
    Array.from(dialogs)
      .forEach((dialog) => {
        if(dialog.classList.contains('active')){
          dialog.focus();
          dialog.blur();
        }
        dialog.classList.remove('active');
      });
  },

  generateDialog(event, dialog) {
    const self = this;
    const dialogBackdrop = document.createElement('div');
    const dialogContainer = document.createElement('div');
    let dialogContent;

    dialogBackdrop.classList.add('dialog-backdrop');
    dialogBackdrop.classList.add('animate');
    dialogBackdrop.tabIndex = 0;

    dialogContainer.classList.add('dialog-content');
    dialogContainer.classList.add('animate');
    dialogContainer.tabIndex = 0;  

    let { content } = dialog.dataset;
    let { sizes } = dialog.sizes;
    let { src } = dialog.src;
    let { alt } = dialog.alt;

    dialog.classList.add('active');

    if (dialog.tagName === 'IMG') {
        if (content === undefined) {
            content = dialog.srcset;
            src = dialog.src;
            alt = dialog.alt;
            sizes = '(max-width: 479px) 100vw, (min-width: 480px) and (max-width: 1199px) 100vw, (min-width: 1200px) and (max-width: 1919px) 100vw, (min-width: 1920px) and (max-width: 2559px) 100vw, (min-width: 2560px) 100vw';
        }
        dialogContent = document.createElement('img');
        if (content == "") {
          dialogContent.src = src;
          dialogContent.alt = alt;
        } else {
          let srcsetStr = content.split(" ");
          dialogContent.src = srcsetStr[srcsetStr.length - 2];
          dialogContent.alt = alt;
        }
    } else if (content !== undefined) {
        dialogContent = document.createElement('div');
        dialogContent.innerHTML = content;
    } else {
        throw new Error('No content for dialog found');
    }

    dialogContainer.appendChild(dialogContent);
    dialogContainer.style.transformOrigin = `${Math.round(100 * (event.clientX / window.innerWidth))}% ${Math.round(100 * (event.clientY / window.innerHeight))}% 0`;
    dialogContainer.style.display = 'flex';

    document.body.appendChild(dialogContainer);
    document.body.appendChild(dialogBackdrop);

    dialogContainer.focus();

    setTimeout(() => {
      dialogBackdrop.classList.remove('animate');
      dialogContainer.classList.remove('animate');
    });

    if (!self.dialogs.includes(dialogBackdrop)) {
      dialogBackdrop.addEventListener('click', e => self.closeDialog(e, dialogBackdrop));
      dialogBackdrop.addEventListener('keydown', e => self.closeDialog(e, dialogBackdrop));
      self.openDialog.push(dialogBackdrop);
      self.openDialog.push(dialogContainer);
    }
  },

  init() {
    const dialogs = document.querySelectorAll('.dialog img');
    const self = this;
    Array.from(dialogs)
      .forEach((dialog) => {
        dialog.setAttribute('aria-label', 'Enlarge image');
        dialog.addEventListener('click', event => self.generateDialog(event, dialog));
        dialog.tabIndex = 0;
        dialog.addEventListener('keydown', (event) => {
          if(event.which == 13) self.generateDialog(event, dialog);
        });
        self.dialogs.push(dialog);
      });
  },

  destroy() {
    this.dialogs.forEach((dialog) => {
      dialog.removeEventListener('click', () => {});
    });
  },
};

export default Dialog;
