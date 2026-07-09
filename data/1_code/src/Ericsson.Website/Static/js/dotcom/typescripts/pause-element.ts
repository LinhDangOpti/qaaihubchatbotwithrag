interface PauseElementModel {
  pauseElement?: HTMLElement | null;
  expandButton?: HTMLElement | null;
  playPauseButton?: HTMLElement | null;
  handleButtonClick: () => void;
  init: () => void;
  close: () => void;
  open: () => void;
  handlerPlayPauseButtonClick: () => void;
  pause: () => void;
  play: () => void;
}

const pauseElement: PauseElementModel = {
  pauseElement: document.querySelector<HTMLDivElement>('.pause-element'),
  init() {
    this.expandButton = this.pauseElement?.querySelector<HTMLButtonElement>('.pause-element__toggle');
    this.playPauseButton = this.pauseElement?.querySelector<HTMLButtonElement>('.pause-element__play-pause'),

    this.expandButton?.addEventListener('click', this.handleButtonClick.bind(this));
    this.playPauseButton?.addEventListener('click', this.handlerPlayPauseButtonClick.bind(this));
    this.playPauseButton?.addEventListener('keydown', (event: KeyboardEvent) => {
      if (event.key === 'Enter') {
        event.preventDefault();
        this.playPauseButton?.click();
      }
    });
  },
  handleButtonClick() {
    if(this.pauseElement?.classList.contains('active')) {
      this.close();
    } else {
      this.open();
    }
  },
  handlerPlayPauseButtonClick() {
    if(this.pauseElement?.classList.contains('animation-play')) {
      this.pause();
    } else {
      this.play();
    }

    this.close();
  },
  open() {
    if(!this.expandButton) {
      return;
    }

    this.pauseElement?.classList.add('active');
    this.expandButton.ariaExpanded = 'true';
    this.playPauseButton?.setAttribute('tabindex', '4');
  },
  close() {
    if(!this.expandButton) {
      return;
    }

    this.pauseElement?.classList.remove('active');
    this.expandButton.ariaExpanded = 'false';
    this.playPauseButton?.setAttribute('tabindex', '-1');
  },
  pause() {
    if(!this.playPauseButton) {
      return;
    }

    this.pauseElement?.classList.remove('animation-play');
    this.pauseElement?.classList.add('animation-pause');
    this.playPauseButton.ariaLabel = this.playPauseButton.dataset.playLabel || "";
    this.playPauseButton.title = this.playPauseButton.dataset.playLabel || "";

    window.dispatchEvent(new CustomEvent('pauseMovingElemEvent'));
  },
  play() {
    if(!this.playPauseButton) {
      return;
    }

    this.pauseElement?.classList.add('animation-play');
    this.pauseElement?.classList.remove('animation-pause');
    this.playPauseButton.ariaLabel = this.playPauseButton.dataset.pauseLabel || "";
    this.playPauseButton.title = this.playPauseButton.dataset.pauseLabel || "";

    window.dispatchEvent(new CustomEvent('startMovingElemEvent'));
  }
};

pauseElement.init();
