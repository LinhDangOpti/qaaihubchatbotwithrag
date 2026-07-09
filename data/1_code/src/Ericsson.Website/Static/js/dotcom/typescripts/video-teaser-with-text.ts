import VideoHtml5 from "./helpers/video-html5";

class VideoTeaserWithText {
  element: HTMLElement;
  videoWrapper: HTMLElement | null;
  video?: VideoHtml5;

  constructor(element: HTMLElement) {
    this.element = element;
    this.videoWrapper = this.element.querySelector<HTMLElement>('.js-video-html5');
  }

  init() {
    this.initVideo();
    this.attachEvents();
  }

  attachEvents() {
    globalThis.addEventListener("pauseMovingElemEvent", this.handlePauseMovingElemEvent.bind(this));
    globalThis.addEventListener("startMovingElemEvent", this.handleStartMovingElemEvent.bind(this));
  }

  handlePauseMovingElemEvent() {
    this.pauseVideo();
  }

  handleStartMovingElemEvent() {
    this.playVideo();
  }

  playVideo() {
    if (!this.video) {
      return;
    }

    this.video.play();
  }

  pauseVideo() {
    if (!this.video) {
      return;
    }

    this.video.pause();
  }

  handleA11yIconClick(event: MouseEvent) {
    event.preventDefault();

    if (!this.video) {
      return;
    }

    if(this.video.isPaused()) {
      this.playVideo();
    } else {
      this.pauseVideo();
    }
  }

  initVideo() {
    if (!this.videoWrapper) {
      return;
    }

    this.video = new VideoHtml5(this.videoWrapper);
    this.video.init();
  }
}

document.querySelectorAll<HTMLElement>('.video-teaser-with-text').forEach(element => {
  const videoTeaserWithText =new VideoTeaserWithText(element);

  videoTeaserWithText.init();
});

export default VideoTeaserWithText;