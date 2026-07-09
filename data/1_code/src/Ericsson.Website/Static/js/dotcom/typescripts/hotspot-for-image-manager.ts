import Modal from "../../eds-modules/modal";
import DataLayerService from "./helpers/dataLayerService";
import "./string-extensions";
import hotspotModalTemplate from "@handlebars/hotspot-modal-content.hbs";
import VideoPlayerUIManager from "./video-player-ui-manager";
import { loadKalturaPlayerJs } from "./helpers/load-script";
import { generateShareUrl, getHashVersion } from "./helpers/video-helpers";

const HOTSPOT_MODAL_CONTENT_ID = "hotspotModalContent";

class HotspotForImageManager {
  imgWithHotspots: NodeListOf<HTMLElement>;

  constructor({ imgContainerSelector }) {
    this.imgWithHotspots =
      document.querySelectorAll<HTMLElement>(imgContainerSelector);

    this.init();
  }

  /**
   * Initializes the manager by attaching event listeners to images for loading hotspots.
   */
  init() {
    this.imgWithHotspots.forEach((el) => {
      const img = el.querySelector<HTMLImageElement>("img");

      if (!img) {
        return;
      }

      if (img.naturalHeight) {
        // image loaded
        this.addHotspotButtonsToImage(img);
      } else {
        // image has not loaded yet
        img.addEventListener("load", () => {
          this.addHotspotButtonsToImage(img);
        });
      }
    });
  }

  /**
   * Adds hotspot buttons to an image based on its associated data.
   * @param {HTMLImageElement} img - The image element to which hotspot buttons are added.
   */
  addHotspotButtonsToImage(img: HTMLImageElement) {
    document
      .querySelectorAll(`.hotspot-data[data-hotspot-target='#${img.id}']`)
      .forEach((hiddenEl) => {
        const data = JSON.parse(hiddenEl.innerHTML.eriDecodeBase64());
        const button = this.newHotspotButton(data);

        img.parentNode?.appendChild(button);
        const buttonWidth = window.getComputedStyle(button).width;
        button.style.left = `calc(${data.coordinates.left}% - ${
          parseFloat(buttonWidth) / 2
        }px)`;
        button.style.top = `calc(${data.coordinates.top}% - ${
          parseFloat(buttonWidth) / 2
        }px)`;
      });
  }

  /**
   * Creates a new hotspot button element.
   * @param {Object} data - The data used to create the hotspot button.
   * @returns {HTMLButtonElement} The created hotspot button.
   */
  newHotspotButton(data) {
    const span = document.createElement("span");
    let hotspotColor = !data.definitions.color
      ? "default"
      : data.definitions.color.toLowerCase();
    span.classList.add(
      "hotspot-icon",
      "hotspot-icon--round",
      `hotspot-icon--${hotspotColor}`
    );
    const button = document.createElement("button");
    button.classList.add("hotspot-icon-container");
    button.title = data.definitions.title || "View hotspot details";
    button.type = "button";
    button.tabIndex = 0;
    button.addEventListener("click", this.hotspotClickHandlerGenerator(data));
    button.appendChild(span);
    button.setAttribute("data-modal", HOTSPOT_MODAL_CONTENT_ID);

    return button;
  }

  /**
   * Generates a click handler function for a hotspot button.
   * @param {Object} buttonData - The data associated with the hotspot button.
   * @returns {Function} The click handler function.
   */
  hotspotClickHandlerGenerator(buttonData) {
    return (e) => {
      const content = document.createElement("div");
      content.id = HOTSPOT_MODAL_CONTENT_ID;
      content.classList.add("modal__content", "modal__content-hotspot");
      let modalData: { [key: string]: any } = {
        imgMarkup: buttonData.definitions.mediaHtmlMarkups.length
          ? buttonData.definitions.mediaHtmlMarkups[0]
          : null,
        alt: buttonData.definitions.altText || "",
        link: buttonData.definitions.link,
        title: buttonData.definitions.title,
        description: buttonData.definitions.message,
        hasVideo: !!buttonData.definitions.videoData,
        hotspotPointerEvent: e,
        hasContent:
          !!buttonData.definitions.title || !!buttonData.definitions.message,
      };

      let videoData;

      if (modalData.hasVideo) {
        const { entryId, partnerId, uiConfId } =
          buttonData.definitions.videoData;
        const hotspotId = document.querySelector<HTMLElement>(
          modalData.hotspotPointerEvent.currentTarget
        )?.parentElement?.dataset.blockname;
        let cleanDescription = modalData.description
          ? modalData.description.replace(/(<([^>]+)>)/gi, "")
          : "";
        let hotspotName = modalData.title;

        if (!hotspotName)
          hotspotName =
            cleanDescription.indexOf(".") > 0
              ? cleanDescription.substring(0, cleanDescription.indexOf("."))
              : cleanDescription;
        videoData = {
          UNIQUE_OBJ_ID: `videoplayer_${entryId}_${Math.ceil(
            Math.random() * 100000
          )}`,
          entryId,
          partnerId,
          uiConfId,
          hotspotId,
          hotspotName,
        };

        modalData = { ...modalData, ...videoData };
      }

      content.innerHTML = hotspotModalTemplate(modalData);
      // set modal visibility hidden to calculate width of modal before show video
      const modalWindow = document.querySelector(".modal");

      if (modalData.hasVideo)
        modalWindow?.parentElement?.classList.add("is-loading-modal");

      Modal.default.open(content, this.onModalOpenedGenerator(modalData));
    };
  }

  /**
   * Generates a function to be called when the modal is opened.
   * @param {Object} modalData - The data to be used when the modal is opened.
   * @returns {Function} The function to be executed when the modal is opened.
   */
  onModalOpenedGenerator(modalData) {
    return () => {
      const modalHotSpots = document.querySelector<HTMLElement>(
        ".modal__content-hotspot"
      );
      const parent = modalHotSpots?.closest<HTMLElement>(".modal__window");
      parent?.classList.add("modal__hotspots");

      this.addGtmEvent(modalData);

      // case 1 content only
      if (!modalData.imgMarkup && !modalData.hasVideo) {
        parent?.classList.add("modal__hotspots-content-only");
      } else {
        parent?.classList.remove("modal__hotspots-content-only");

        // case has video
        if (modalData.hasVideo) {
          parent?.classList.add("has-video");

          const videoPlayerDetails = modalHotSpots?.querySelector<HTMLElement>(
            ".videoplayer-details"
          );
          let videoContainer = videoPlayerDetails?.querySelector<HTMLElement>(
            ".videoplayer-inarticle-videocontainer"
          );
          const videoPlayerImg = modalHotSpots?.querySelector<HTMLElement>(
            ".videoplayer-launchplayer"
          );

          // video has thumb image
          if (videoPlayerImg) {
            setTimeout(() => {
              if (videoContainer && videoPlayerImg) {
                videoContainer.style.width = videoPlayerImg.offsetWidth + "px";
                videoContainer.style.height =
                  videoPlayerImg.offsetHeight + "px";
              }
            }, 1000);

            videoPlayerImg?.addEventListener("click", () => {
              modalHotSpots?.querySelector(".hotspots-img")?.remove();

              if (videoPlayerDetails) {
                videoPlayerDetails.style.display = "block";
              }

              this.generateVideoPlayer(modalData);
            });

            document.body.classList.remove("is-loading-modal");
          } else {
            // video without thumb image
            let videoWidth: number = 0;
            let videoHeight: number = 0;

            setTimeout(() => {
              videoWidth = modalHotSpots?.offsetWidth || 0;
              videoHeight = (videoWidth * 9) / 16;

              if (videoContainer) {
                videoContainer.style.width = videoWidth + "px";
                videoContainer.style.height = videoHeight + "px";
              }

              if (videoPlayerDetails) {
                videoPlayerDetails.style.display = "block";
              }

              this.generateVideoPlayer(modalData);

              document.body.classList.remove("is-loading-modal");
            }, 1000);
          }

          const modalHotSpotsContent =
            document.querySelector(".hotspots-content");

          if (!modalHotSpotsContent && !modalData.imgMarkup) {
            parent?.classList.add("video-without-image-content");
          } else {
            parent?.classList.remove("video-without-image-content");
          }
        } else {
          // case has image

          // check image type is gif or not
          const isGif =
            modalData.imgMarkup.length > 0 &&
            modalData.imgMarkup.includes(".gif")
              ? true
              : false;
          if (isGif) parent?.classList.add("modal__hotspot-image-gift");
        }
      }

      // hide all modal contents when open modal hotspot
      const modalContents = parent?.querySelectorAll(".modal__content");

      modalContents?.forEach((content) => {
        if (content.id !== "hotspotModalContent")
          content.classList.add("modal__content--hidden");
      });

      // add target='_blank' to open new tab for link in the content
      const links = modalHotSpots?.querySelectorAll(".hotspots-desc a");

      if (links && links.length > 0) {
        links.forEach((link) => link.setAttribute("target", "_blank"));
      }
    };
  }

  /**
   * Generates and initializes a video player within the modal.
   * @param {Object} param0 - The data required to generate the video player.
   */
  generateVideoPlayer({
    UNIQUE_OBJ_ID,
    partnerId,
    uiConfId,
    entryId,
    hotspotId,
    hotspotName,
    imgMarkup,
  }) {
    const isAutoPlay = !!imgMarkup;

    loadKalturaPlayerJs(
      `//cdnapisec.kaltura.com/p/${partnerId}/embedPlaykitJs/uiconf_id/${uiConfId}`,
      true,
      "text/javascript"
    )
      .then(() => {
        const videoPlayerUIManager = new VideoPlayerUIManager(
          {
            targetId: `${UNIQUE_OBJ_ID}`,
            provider: {
              partnerId: `${partnerId}`,
              uiConfId: `${uiConfId}`,
            },
            plugins: {
              share: {
                shareUrl: decodeURIComponent(generateShareUrl(entryId)),
              },
            },
            ui: {
              css: `${
                window.location.origin
              }/static/styles/player.css?${getHashVersion()}`,
            },
          },
          `${entryId}`
        );

        videoPlayerUIManager.init();

        if (videoPlayerUIManager.kalturaPlayer) {
          videoPlayerUIManager.kalturaPlayer.addEventListener(
            videoPlayerUIManager.kalturaPlayer.Event.FIRST_PLAY,
            () => {
              DataLayerService.sendHotspotVideoPlayEvent({
                hotspotId: hotspotId,
                hotspotURL: window.location.href.split("?")[0],
                hotspotName: hotspotName,
                hotspotVideoname: entryId,
              });
            }
          );
        }
      })
      .catch(console.log);
  }

  /**
   * Adds a Google Tag Manager (GTM) event when the hotspot modal is opened.
   * @param {Object} modalData - The data associated with the modal.
   */
  addGtmEvent(modalData) {
    //add GTM when hotspot modal open
    const hotspotId = document.querySelector<HTMLElement>(
      modalData.hotspotPointerEvent.currentTarget
    )?.parentElement?.dataset.blockname;

    DataLayerService.sendHotspotOpenEvent({
      hotspotId: hotspotId,
      hotspotURL: window.location.href.split("?")[0],
    });

    //bind GTM to <a> tag on modal
    let cleanDescription = modalData.description
      ? modalData.description.replace(/(<([^>]+)>)/gi, "")
      : "";
    let hotspotName = modalData.title;

    if (!hotspotName)
      hotspotName =
        cleanDescription.indexOf(".") > 0
          ? cleanDescription.substring(0, cleanDescription.indexOf("."))
          : cleanDescription;

    document
      .querySelectorAll<HTMLAnchorElement>(
        "#" + HOTSPOT_MODAL_CONTENT_ID + " a"
      )
      .forEach((el) => {
        el.addEventListener("click", (e) => {
          DataLayerService.sendHotspotClickEvent({
            hotspotId: hotspotId,
            hotspotURL: window.location.href.split("?")[0],
            hotspotName: hotspotName,
            hotspotReference: el.href,
          });
        });
      });
  }
}

const hotspotForImageManager = new HotspotForImageManager({
  imgContainerSelector: ".image-with-hotspot-container",
});

export default HotspotForImageManager;
export { hotspotForImageManager };
