import VideoDialog from "../../eds-modules/video-dialog.js";
import handlebars from "handlebars.runtime";
import VideoPlayerUIManager from "./video-player-ui-manager";
import { loadKalturaPlayerJs } from "./helpers/load-script";
import { getHashVersion, VIDEO_DIALOG } from "./helpers/video-helpers";
import YoutubePlayer from "./helpers/youtube-player";

interface VideoPlayerManagerConfigModel {
  videoPlayerSelector: string;
  actionFreeVideoPlayerSelector: string;
  videoPlayerLaunchSelector: string;
  videoPlayerInlistSelector: string;
  isShowingVideo: string;
  uiPath: string;
  isInitiatedClass: string;
  delayBGFixing: number;
  VideoTemplates: {
    [key: string]: string;
  };
  BACKIMAGE_AUTOFIX_REQUIRED: boolean;
}

interface VideoDataModel {
  entryId?: string;
  SHARE_URL?: string;
  UNIQUE_OBJ_ID?: string;
  origin?: string;
  partnerId?: string;
  uiConfId?: string;
  playerCss?: string;
  videoService?: string | null;
}

class VideoPlayerManager {
  videoPlayerSelector: string;
  actionFreeVideoPlayerSelector: string;
  videoPlayerLaunchSelector: string;
  videoPlayerInlistSelector: string;
  isShowingVideo: string;
  uiPath: string;
  isInitiatedClass: string;
  delayBGFixing: number;
  VideoTemplates: {
    [key: string]: string;
  };
  BACKIMAGE_AUTOFIX_REQUIRED: boolean;
  videoPlayers: NodeListOf<HTMLElement>;
  callbackClickEvent?: (e: MouseEvent | KeyboardEvent) => void;
  typeTrigger?: string;

  constructor({
    videoPlayerSelector,
    actionFreeVideoPlayerSelector,
    videoPlayerLaunchSelector,
    videoPlayerInlistSelector,
    isShowingVideo,
    uiPath,
    isInitiatedClass,
    delayBGFixing,
    VideoTemplates,
    BACKIMAGE_AUTOFIX_REQUIRED,
  }: VideoPlayerManagerConfigModel) {
    this.videoPlayerSelector = videoPlayerSelector;
    this.actionFreeVideoPlayerSelector = actionFreeVideoPlayerSelector;
    this.videoPlayerLaunchSelector = videoPlayerLaunchSelector;
    this.videoPlayerInlistSelector = videoPlayerInlistSelector;
    this.isShowingVideo = isShowingVideo;
    this.uiPath = uiPath;
    this.isInitiatedClass = isInitiatedClass;
    this.delayBGFixing = delayBGFixing;
    this.VideoTemplates = VideoTemplates;
    this.BACKIMAGE_AUTOFIX_REQUIRED = BACKIMAGE_AUTOFIX_REQUIRED;

    this.videoPlayers = document.querySelectorAll(this.videoPlayerSelector);

    this.init();
  }

  init() {
    if (this.shouldOpenVideoDialog()) {
      new VideoDialog()
        .initAsync(this.getVideoDialogTarget())
        .then((dialogContent) => {
          this.initiatePlayer(dialogContent);
        });
    }

    this.videoPlayers.forEach((videoPlayer) => {
      this.initiatePlayer(videoPlayer);
    });

    this.addHandlebarsHelpers();

    if (this.BACKIMAGE_AUTOFIX_REQUIRED) {
      this.backImageAutoFix();
    }
    this.setImageAltToEmpty();
  }

  initiatePlayer(player: HTMLElement) {
    if (player.dataset?.videodata) {
      this.addEvents(player);
    }
  }

  addEvents(player: HTMLElement) {
    const launchLink = player.querySelectorAll<HTMLElement>(
      this.videoPlayerLaunchSelector
    );

    this.callbackClickEvent = this.onLaunchClick.bind(this, player);

    launchLink.forEach((el) => {
      this.callbackClickEvent &&
        el.addEventListener("click", this.callbackClickEvent);
      this.callbackClickEvent &&
        el.addEventListener("keydown", this.callbackClickEvent);
    });

    player.classList.add("is-event-bound");
  }

  onLaunchClick(player: HTMLElement, e: MouseEvent | KeyboardEvent) {
    if (
      e instanceof KeyboardEvent &&
      (e.key === "Enter" || e.key === "Space" || e.key === " ")
    ) {
      this.typeTrigger = "keyboard";
    } else if (e instanceof MouseEvent) {
      this.typeTrigger = "mouse";
    } else {
      return;
    }

    this.callbackClickEvent &&
      (e.currentTarget as HTMLElement).removeEventListener(
        "click",
        this.callbackClickEvent
      );

    e.preventDefault();

    this.vanishBackGround(
      (
        e.currentTarget as HTMLElement
      ).parentElement?.querySelectorAll<HTMLElement>("picture img")
    );

    this.createPlayedEmbed(player);
  }

  vanishBackGround(images?: NodeListOf<HTMLElement>) {
    images?.forEach((el) => {
      el?.style.setProperty("opacity", "0");
    });
  }

  createPlayedEmbed(player: HTMLElement) {
    const displayMode = player.getAttribute("data-videodisplaymode");

    if (displayMode === "inlist") {
      document
        .querySelectorAll<HTMLElement>(this.videoPlayerInlistSelector)
        .forEach((el) => el.remove());

      document
        .querySelectorAll<HTMLElement>("." + this.isShowingVideo)
        .forEach((el) => el.classList.remove(this.isShowingVideo));

      window.scrollTo({
        top: player.getBoundingClientRect().top + window.scrollY,
        behavior: "smooth",
      });
    }

    const videoData: VideoDataModel = player.dataset?.videodata
      ? JSON.parse(player.dataset.videodata)
      : {};
    const videoService = player.getAttribute("data-videoservice");
    const viewPath =
      typeof displayMode === "string" && displayMode.length !== 0
        ? this.VideoTemplates[videoService + displayMode]
        : null;
    const rnd = Math.ceil(Math.random() * 100000);

    if (
      typeof viewPath === "string" &&
      player.classList.contains(this.isShowingVideo) === false
    ) {
      videoData["UNIQUE_OBJ_ID"] =
        "videoplayer_" + videoData["entryId"] + getHashVersion() + rnd.toString();
      videoData["playerCss"] =
        `${window.location.origin}/static/styles/player.css?` +
        getHashVersion();
      videoData.videoService = videoService;
      videoData.origin = globalThis.window.location.origin;

      if (videoService === "kaltura") {
        this.generateKalturaPlayer(videoData, viewPath, player);
      } else {
        this.generatePlayer(viewPath, videoData, player);
      }
    }
  }

  generateKalturaPlayer(
    videoData: VideoDataModel,
    viewPath: string,
    player: HTMLElement
  ) {
    const additionalScript = player.dataset?.additionalscript;

    if (
      typeof additionalScript === "string" &&
      additionalScript.length !== 0 &&
      additionalScript.indexOf("//") === 0
    ) {
      // Load the kaltura required script before generating the player
      loadKalturaPlayerJs(window.location.protocol + additionalScript).then(
        () => {
          videoData.SHARE_URL = this.generateShareUrl(videoData);

          this.generatePlayer(viewPath, videoData, player);
        }
      );
    }
  }

  generatePlayer(
    templatePath: string,
    data: VideoDataModel,
    player: HTMLElement
  ) {
    window.requirejs?.([templatePath], (template) => {
        const content = template(data);

        player
          .querySelector<HTMLElement>("picture img")
          ?.style.setProperty("display", "none");

        player.innerHTML = `${content}`;

        if(data.videoService === 'youtube') {
          this.runYoutubePlayer(player);
        } else {
          this.runKalturaPlayer(data, player);
        }

        player.classList.add(this.isShowingVideo);

        player.querySelectorAll(".js-remove").forEach((el) => {
          el.addEventListener("click", this.handleRemove.bind(this, player));
          el.addEventListener("keydown", this.handleRemove.bind(this, player));
        });

        window.dispatchEvent(new Event("GenericToggleManager-initialize"));

        // remove icon
        const launchLink = player.querySelector<HTMLElement>(
          this.videoPlayerLaunchSelector
        );
        launchLink?.remove();
      });
  }

  runYoutubePlayer(player: HTMLElement) {
    const youtubePlayer = new YoutubePlayer(player);
    
    youtubePlayer.init();
  }

  runKalturaPlayer(data: VideoDataModel, player: HTMLElement) {
    const {
      entryId,
      partnerId,
      uiConfId,
      SHARE_URL,
      playerCss,
      UNIQUE_OBJ_ID,
    } = data;

    const videoPlayerUIManager = new VideoPlayerUIManager(
      {
        targetId: UNIQUE_OBJ_ID,
        provider: {
          partnerId: partnerId,
          uiConfId: uiConfId,
        },
        plugins: {
          share: {
            shareUrl: decodeURIComponent(SHARE_URL || ""),
          },
        },
        ui: {
          css: playerCss,
        },
      },
      entryId
    );

    videoPlayerUIManager.init();

    const kalturaPlayer = videoPlayerUIManager.kalturaPlayer;


    // -------------------------------
    // MEDIA WITH OFFSET INFO CLASS HANDLING
    const mediaWidthOffsetInfo = player.closest('.row-mwoi');

    if (kalturaPlayer && mediaWidthOffsetInfo) {
      kalturaPlayer.addEventListener(kalturaPlayer.Event.PLAY, () => {
        mediaWidthOffsetInfo.classList.add('is-playing-video');
      });
      kalturaPlayer.addEventListener(kalturaPlayer.Event.PAUSE, () => {
        mediaWidthOffsetInfo.classList.remove('is-playing-video');
      });
      kalturaPlayer.addEventListener(kalturaPlayer.Event.ENDED, () => {
        mediaWidthOffsetInfo.classList.remove('is-playing-video');
      });
      kalturaPlayer.addEventListener(kalturaPlayer.Event.ENTER_FULLSCREEN, () => {
        mediaWidthOffsetInfo.classList.add('is-fullscreen-video');
      });
      kalturaPlayer.addEventListener(kalturaPlayer.Event.EXIT_FULLSCREEN, () => {
        mediaWidthOffsetInfo.classList.remove('is-fullscreen-video');
      });
    }
    // END MEDIA WITH OFFSET INFO CLASS HANDLING
    // -------------------------------
  }

  handleRemove(player: HTMLElement) {
    player.classList.remove(this.isShowingVideo);
  }

  generateShareUrl(videoData: VideoDataModel) {
    const urlParams = new URLSearchParams(window.location.search);

    urlParams.set(VIDEO_DIALOG, `${videoData.entryId}`);

    return encodeURIComponent(
      `${window.location.origin}${window.location.pathname}?${urlParams}${window.location.hash}`
    );
  }

  backImageAutoFix() {
    setTimeout(() => {
      this.ratioFixerInvoke();
    }, this.delayBGFixing);

    setTimeout(() => {
      this.ratioFixerInvoke();
    }, this.delayBGFixing * 2);

    setTimeout(() => {
      this.ratioFixerInvoke();
    }, this.delayBGFixing * 4);

    window.addEventListener("resize", () => {
      this.ratioFixerInvoke();
    });

    document.querySelectorAll("*").forEach((el) => {
      el.addEventListener("click", () => {
        this.ratioFixerInvoke();
      });
    });

    document.querySelectorAll("input[type]").forEach((el) => {
      el.addEventListener("keyup", () => {
        this.ratioFixerInvoke();
      });
    });

    document.querySelectorAll(this.videoPlayerSelector).forEach((el) => {
      if (
        el.getAttribute("data-stretched-image") ||
        el.getAttribute("data-stretched-image")
      ) {
        const backImage = el.querySelector<HTMLElement>("picture img");
        const wrapperHeight = el.clientHeight;
        const wrapperWidth = el.clientWidth;

        backImage?.addEventListener("load", (event) => {
          this.ratioFixer(
            event.currentTarget as HTMLElement,
            wrapperHeight,
            wrapperWidth
          );
        });
      }
    });
  }

  setImageAltToEmpty(){
    document.querySelectorAll(this.actionFreeVideoPlayerSelector).forEach((el) => {
        const backImage = el.querySelector<HTMLElement>('picture img');
        backImage?.setAttribute("alt", "");
    });
  }

  ratioFixer(
    backImage: HTMLElement,
    wrapperHeight: number,
    wrapperWidth: number
  ) {
    let portrait = false,
      w,
      h,
      pictureTag = backImage.parentElement;

    backImage.style.setProperty("margin-top", "0px");

    if (window.matchMedia("(min-width: 750px)").matches) {
      w = backImage.clientWidth;
      h = backImage.clientHeight;
      w > h ? (portrait = false) : (portrait = true);

      backImage.setAttribute("data-dimention-portrait", `${portrait}`);

      if (!portrait) {
        backImage.style.setProperty("height", wrapperHeight + "px");
        backImage.style.setProperty("width", "auto");
        pictureTag?.style.setProperty("height", wrapperHeight + "px");
        pictureTag?.style.setProperty("width", "auto");

        if (backImage.clientWidth < wrapperWidth) {
          backImage.style.setProperty("width", `${wrapperWidth}`);
          backImage.style.setProperty("height", "auto");
          pictureTag?.style.setProperty("height", `${wrapperHeight}`);
          pictureTag?.style.setProperty("width", `${wrapperWidth}`);
        }
      } else {
        pictureTag?.style.setProperty("height", wrapperHeight + "px");
        pictureTag?.style.setProperty("width", "100%");
        backImage.style.setProperty("width", "100%");
        backImage.style.setProperty("height", "auto");

        if (backImage.clientHeight > wrapperHeight) {
          const divHeight = wrapperHeight;
          const resultantHeight = backImage.clientHeight;
          const marginVal = -1 * ((resultantHeight - divHeight) / 2);

          backImage.style.setProperty("margin-top", marginVal + "px");
        }
      }
    } else {
      pictureTag?.removeAttribute("style");
      backImage.removeAttribute("style");
    }
  }

  ratioFixerInvoke() {
    const actionFreeVideoPlayer = document.querySelectorAll(
      this.actionFreeVideoPlayerSelector
    );
    const actionFreeVideoPlayerStretchedImage = document.querySelectorAll(
      this.actionFreeVideoPlayerSelector + "[data-stretched-image]"
    );

    if (actionFreeVideoPlayerStretchedImage.length > 0) {
      actionFreeVideoPlayer.forEach((el) => {
        if (
          el.getAttribute("data-stretched-image") ||
          el.getAttribute("data-stretched-image")
        ) {
          const backImage = el.querySelector<HTMLElement>("picture img");
          const wrapperHeight = el.clientHeight;
          const wrapperWidth = el.clientWidth;

          backImage && this.ratioFixer(backImage, wrapperHeight, wrapperWidth);
        }
      });
    }
  }

  addHandlebarsHelpers() {
    handlebars.registerHelper(
      "ParseTags",
      function (this: VideoPlayerManager, options) {
        const content = options.fn(this);
        let result = "";

        if (typeof content === "string" && content.length !== 0) {
          const tags = content.split(",");

          tags.forEach(function (tagString) {
            const tag = tagString.split("|");

            result += '<a href="' + tag[0] + '" class="tag">' + tag[1] + "</a>";
          });
        }

        return new handlebars.SafeString(result);
      }
    );

    handlebars.registerHelper(
      "if_eq",
      function (this: VideoPlayerManager, a, b, opts) {
        if (a === b) return opts.fn(this);
        else return opts.inverse(this);
      }
    );
  }

  shouldOpenVideoDialog() {
    const urlParams = new URLSearchParams(window.location.search);

    return urlParams.has(VIDEO_DIALOG) && !!this.getVideoDialogTarget();
  }

  getVideoDialogTarget() {
    const urlParams = new URLSearchParams(window.location.search);

    return document.querySelector(
      `[data-entry-id='${urlParams.get(VIDEO_DIALOG)}']`
    );
  }
}

const videoPlayerManager = new VideoPlayerManager({
  videoPlayerSelector: ".js-videoplayer:not(.is-event-bound)",
  actionFreeVideoPlayerSelector: ".js-videoplayer",
  videoPlayerLaunchSelector: ".js-launchvideoplayer",
  videoPlayerInlistSelector: ".videoplayer-inlist",
  isShowingVideo: "is-showingvideo",
  uiPath: window["uibasepath"],
  isInitiatedClass: "is-initiated",
  delayBGFixing: 500,
  VideoTemplates: {
    kalturainarticle: "handlebars/videoplayer-kaltura-inarticle",
    youtubeinarticle: "handlebars/videoplayer-youtube-inarticle",
  },
  BACKIMAGE_AUTOFIX_REQUIRED: false,
});

export default VideoPlayerManager;
export { videoPlayerManager };
