import Hls from "hls.js";
interface HeroVideoHtml5ManagerConfigModel {
  videoSelectors: string;
  element?: HTMLElement | null;
}

class HeroVideoHtml5Manager {
  element?: HTMLElement | null;
  videoSelectors: string;
  loadTime: Date;
  isSlowInternet?: boolean;
  container?: HTMLElement | null;
  video?: HTMLVideoElement | null;
  isAndroid?: boolean;
  heroArea?: HTMLElement | null;
  videoPlayerArea?: HTMLElement | null;
  playButton?: HTMLElement | null;
  pauseButton?: HTMLElement | null;

  constructor({ videoSelectors, element }: HeroVideoHtml5ManagerConfigModel) {
    this.videoSelectors = videoSelectors;
    this.loadTime = new Date();
    if (element) this.element = element;

    this.init();
  }

  /**
   * Initializes the video manager by checking internet speed and setting up the video container.
   */
  init() {
    this.isSlowInternet = this._isSlowInternet();
    this.initVideo();
  }

  /**
   * Sets up the video container and video element based on the configuration.
   */
  initVideo() {
    this.container = this.element?.querySelector<HTMLElement>(
      ".videoplayerHtml5 .video-placeholder"
    );
    this.playButton = document.querySelector<HTMLElement>(
      ".hero-play-button"
    );
    this.pauseButton = document.querySelector<HTMLElement>(
      ".hero-pause-button"
    );

    if (!this.container) {
      return;
    }

    this.container.innerHTML = `<iframe class="video-frame" style="border: 0px" tabindex="-1"></iframe>`;
    let frameVideo =
      this.element?.querySelector<HTMLIFrameElement>("iframe.video-frame");

    if (!frameVideo) {
      return;
    }

    if (frameVideo.contentDocument) {
      frameVideo.contentDocument.open();
      frameVideo.contentDocument.close();
      frameVideo.contentDocument.body.outerHTML =
        '<body style="margin:0">' +
        '<div class="videoHolder">' +
        '<div class="videoDisplay">' +
        '<video width="100%" height="100%" class="big-hero-video" muted playsinline autoplay loop style="object-fit: cover;padding:0;margin:0;">' +
        "Your browser does not support the video tag." +
        "</video>" +
        "</div>" +
        "</div>" +
        "</body>";
    }

    this.video =
      frameVideo.contentWindow?.document.querySelector<HTMLVideoElement>(
        this.videoSelectors
      );

    const ua = navigator.userAgent.toLowerCase();

    this.isAndroid = ua.indexOf("android") > -1;

    this.video && this._initializeHls(this.video);

    // pause event
    window.addEventListener("pauseMovingElemEvent", () => {
      this.video?.pause();
    });

    // start event
    window.addEventListener("startMovingElemEvent", () => {
      this.video?.play();
    });

    // optional play/pause button
    this.playButton?.addEventListener("click", () => {
      this.video?.play();
      this.playButton?.classList.add("hidden");
      this.pauseButton?.classList.remove("hidden");
    });

    this.pauseButton?.addEventListener("click", () => {
      this.video?.pause();
      this.pauseButton?.classList.add("hidden");
      this.playButton?.classList.remove("hidden");
    });
  }

  /**
   * Initializes HLS (HTTP Live Streaming) for the video if necessary.
   * 
   * @param {HTMLVideoElement} video - The video element to initialize HLS for.
   */
  _initializeHls(video: HTMLVideoElement) {
    const videoSrc = this.container?.getAttribute("manifestUrl");

    if (!this.isAndroid && video.canPlayType("application/vnd.apple.mpegurl")) {
      video.src = `${videoSrc || ""}`;
    } else if (Hls.isSupported()) {
      const hls = new Hls();

      hls.attachMedia(video);
      videoSrc && hls.loadSource(videoSrc);
    }
  }

  /**
   * Applies new width and optionally height to an element.
   * 
   * @param {HTMLElement} e - The element to apply new sizes to.
   * @param {number} w - The new width for the element.
   * @param {string} [h] - The new height for the element (optional).
   */
  _applyNewSize(e, w, h?: string) {
    if (w) {
      e.style.width = `${w}px`;
    }
    if (h) {
      e.style.height = `${h}px`;
    }
  }

  /**
   * Determines if the internet connection is slow based on the time taken to load the module.
   * 
   * @returns {boolean} True if the internet connection is considered slow, false otherwise.
   */
  _isSlowInternet() {
    if (window.startLoadBundle) {
      const timeToLoadToThisModule =
        this.loadTime.getTime() - window.startLoadBundle.getTime();
      const isSlow = timeToLoadToThisModule > 5000;

      if (isSlow) {
        console.warn("slow internet");
      }
      return isSlow;
    }
    return false;
  }

  /**
   * Play the managed video.
   */
  play() {
    this.video?.play();
  }

  /**
   * Pause the managed video.
   */
  pause() {
    this.video?.pause();
  }
}

const heroVideoHtml5Manager = new HeroVideoHtml5Manager({
  element: document.querySelector<HTMLElement>(".hero.hero-container"),
  videoSelectors: "video.big-hero-video"
});

export default HeroVideoHtml5Manager;
export { heroVideoHtml5Manager };
