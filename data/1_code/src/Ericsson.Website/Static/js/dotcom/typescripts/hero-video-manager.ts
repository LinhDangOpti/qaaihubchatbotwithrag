import handlebars from "handlebars.runtime";
import compiledTemplate from "@handlebars/videoplayer-kaltura-hero.hbs";
import { loadKalturaPlayerJs } from "./helpers/load-script";
import { getHashVersion } from "./helpers/video-helpers";

interface HeroVideoManagerConfigModel {
  heroVideoSelector: string;
  isShowingVideo: string;
  isInitiatedClass: string;
  PlayerElement: string;
}

class HeroVideoManager {
  heroVideoSelector: string;
  isShowingVideo: string;
  isInitiatedClass: string;
  PlayerElement: string;
  videoPlayers: NodeListOf<HTMLElement>;

  constructor({
    heroVideoSelector,
    isShowingVideo,
    isInitiatedClass,
    PlayerElement,
  }: HeroVideoManagerConfigModel) {
    this.heroVideoSelector = heroVideoSelector;
    this.isShowingVideo = isShowingVideo;
    this.isInitiatedClass = isInitiatedClass;
    this.PlayerElement = PlayerElement;
    this.videoPlayers = document.querySelectorAll<HTMLElement>(
      this.heroVideoSelector
    );

    this.init();
  }

  /**
   * Initializes the video players by adding resize event listeners and calling `addPlayer` method.
   */
  init() {
    this.videoPlayers.forEach((videoPlayer) => {
      window.addEventListener("resize", this.onResize.bind(this, videoPlayer));
    });

    this.addPlayer();
  }

  /**
   * Iterates over all video players and initializes them if they are visible.
   */
  addPlayer() {
    this.videoPlayers.forEach((videoPlayer) => {
      if (this.isVisible(videoPlayer)) {
        this.initiatePlayer(videoPlayer);
        this.addHandlebarsHelpers();
      }
    });
  }

  /**
   * Initiates the video player by adding event listeners if the player has video data.
   *
   * @param {HTMLElement} player - The player element to initiate.
   */
  initiatePlayer(player: HTMLElement) {
    if (player.dataset.videodata !== undefined) {
      this.addEvents(player);
    }
  }

  /**
   * Adds event listeners to a player element and marks it as event-bound.
   *
   * @param {HTMLElement} player - The player element to add events to.
   */
  addEvents(player: HTMLElement) {
    this.launchVideo(player);

    player.classList.add("is-event-bound");
  }

  /**
   * Launches the video player for the given player element.
   *
   * @param {HTMLElement} player - The player element to launch the video for.
   */
  launchVideo(player) {
    this.createPlayedEmbed(player);
  }

  /**
   * Creates and embeds the video player based on the player's data attributes.
   *
   * @param {HTMLElement} player - The player element to create the video embed for.
   */
  createPlayedEmbed(player: HTMLElement) {
    const videoData = player.dataset.videodata
      ? JSON.parse(player.dataset.videodata)
      : {};
    const videoService = player.dataset.videoservice;
    const additionalScript = player.dataset.additionalscript;

    if (player.classList.contains(this.isShowingVideo) === false) {
      const rnd = Math.ceil(Math.random() * 100000);
      videoData["UNIQUE_OBJ_ID"] =
        "videoplayer_" + videoData["entryId"] + rnd.toString();
      videoData["playerCss"] = `${
        window.location.origin
      }/static/styles/player.css?v=${getHashVersion()}`;

      if (
        videoService === "kaltura" &&
        typeof additionalScript === "string" &&
        additionalScript.length !== 0 &&
        additionalScript.indexOf("//") === 0
      ) {
        // Load the kaltura required script before generating the player
        loadKalturaPlayerJs(
          window.location.protocol + additionalScript,
          true,
          "text/javascript"
        )
          .then(() => {
            this.generatePlayer(videoData, player);
          })
          .catch(console.log);
      } else {
        // Note: the videoplayer-youtube template use &autoplay=1 to auto play the video when visitor clicks on videoplayer-launchplayer
        // but Chrome browser blocking autoplay(with sound) by default: https://developers.google.com/web/updates/2017/09/autoplay-policy-changes
        this.generatePlayer(videoData, player);
      }
    }
  }

  /**
   * Generates the video player using the provided data and inserts it into the DOM.
   *
   * @param {Object} data - The data to generate the player with.
   * @param {HTMLElement} player - The player element to generate the player for.
   */
  generatePlayer(data, player: HTMLElement) {
    const content = compiledTemplate(data);

    player.classList.add(this.isShowingVideo);
    player.insertAdjacentHTML("afterend", content);

    player.querySelectorAll<HTMLElement>(".js-remove").forEach((el) => {
      const callback = (player: HTMLElement) => {
        player.classList.remove(this.isShowingVideo);

        el.removeEventListener("click", callbackBind);
        el.removeEventListener("keydown", callbackBind);
      };
      const callbackBind = callback.bind(null, player);

      el.addEventListener("click", callbackBind);
      el.addEventListener("keydown", callbackBind);
    });

    window.dispatchEvent(new CustomEvent("GenericToggleManager-initialize"));
  }

  /**
   * Handles the resize event for a video player, adjusting its size if necessary.
   *
   * @param {HTMLElement} player - The player element to handle the resize event for.
   */
  onResize(player: HTMLElement) {
    // Incase the player hasn't been initialized due to window width < 768px
    if (this.videoPlayers.length) {
      this.addPlayer();
    } else {
      // Incase the player is fully visible when resize operation begin.
      const playerIframe = player.querySelector<HTMLElement>("iframe");

      if (playerIframe) {
        const embeddedPlayer = playerIframe.querySelectorAll<HTMLElement>(
          this.PlayerElement
        );

        if (embeddedPlayer.length) {
          const embeddedPlayerWidth = embeddedPlayer[0].clientWidth;
          const embeddedPlayerHeight = embeddedPlayer[0].clientHeight;
          const videoRatio = embeddedPlayerWidth / embeddedPlayerHeight;

          // Now set the appropriate width of the outer video element so that it will fill & crop the hero video
          const heroVideo =
            document.querySelectorAll<HTMLElement>(".hero.hero-video");
          const heroHeight = heroVideo && heroVideo[0].clientHeight;
          const heroWidth = heroVideo && heroVideo[0].clientWidth;

          if (heroHeight > embeddedPlayerHeight) {
            const videoWidth = heroHeight * videoRatio;

            player.style.width = videoWidth + "px";
          } else {
            if (heroWidth > embeddedPlayerWidth) {
              player.style.width = window.innerWidth + "px";
            }
          }
        }
      }
    }
  }

  /**
   * Registers Handlebars helpers for parsing tags and comparing values.
   */
  addHandlebarsHelpers() {
    handlebars.registerHelper("ParseTags", function (this: any, options) {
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
    });

    handlebars.registerHelper("if_eq", function (this: any, a, b, opts) {
      if (a === b) return opts.fn(this);
      else return opts.inverse(this);
    });
  }

  /**
   * Checks if the given element is visible in the viewport.
   *
   * @param {HTMLElement} element - The element to check visibility for.
   * @returns {boolean} True if the element is visible, false otherwise.
   */
  isVisible(element: HTMLElement) {
    const style = window.getComputedStyle(element);
    return (
      style.display !== "none" &&
      style.visibility !== "hidden" &&
      style.opacity !== "0"
    );
  }
}

const heroVideoManager = new HeroVideoManager({
  heroVideoSelector: ".js-herovideo:not(.is-event-bound)",
  isShowingVideo: "is-showingvideo",
  isInitiatedClass: "is-initiated",
  PlayerElement: ".mwEmbedPlayer",
});

export default HeroVideoManager;
export { heroVideoManager };
