import Hls from "hls.js";

class VideoHtml5 {
  element: HTMLElement;
  videoUrl: {
    mp4: string;
    hls: string;
  };
  partnerId?: string;
  entryId?: string;
  hls?: Hls;
  video?: HTMLVideoElement;

  constructor(element: HTMLElement) {
    this.element = element;
    this.partnerId = this.element.dataset.partnerId;
    this.entryId = this.element.dataset.entryId;
    this.videoUrl = this.getVideoUrl();
  }

  init() {
    this.attachVideo();
  }

  attachVideo() {
    const videoPlaceholder = this.element.querySelector<HTMLElement>('.video-placeholder');

    if (!videoPlaceholder || !this.videoUrl.hls || !this.videoUrl.mp4) {
      return;
    }

    this.video = document.createElement('video');

    this.video.loop = true;
    this.video.muted = true;
    this.video.playsInline = true;
    this.video.autoplay = true;

    // replace video placeholder with video element
    videoPlaceholder.replaceWith(this.video);

    // set video source
    if (this.video.canPlayType('application/vnd.apple.mpegurl')) {
      this.video.src = this.videoUrl.hls;
    } else if(Hls.isSupported()) {
      this.hls = new Hls();
      this.hls.loadSource(this.videoUrl.hls);
      this.hls.attachMedia(this.video);
    } else {
      this.video.src = this.videoUrl.mp4;
    }
  }

  getVideoUrl() {
    if (!this.partnerId || !this.entryId) {
      return {
        mp4: '',
        hls: '',
      };
    }

    const url = `https://cdnapisec.kaltura.com/p/${this.partnerId}/sp/${this.partnerId}00/playManifest/entryId/${this.entryId}/format/$format/protocol/https`;

    return {
      mp4: url.replace('$format', 'url'),
      hls: url.replace('$format', 'applehttp'),
    };
  }

  play() {
    if (!this.video) {
      return;
    }

    this.video.play();
  }

  pause() {
    if (!this.video) {
      return;
    }

    this.video.pause();
  }

  isPaused() {
    if (!this.video) {
      return false;
    }

    return this.video.paused;
  }
}

export default VideoHtml5;