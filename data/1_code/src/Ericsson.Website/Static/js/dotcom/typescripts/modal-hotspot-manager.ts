import Modal from "../../eds-modules/modal.js";
import "./string-extensions";
import hotspotModalTemplate from "@handlebars/hotspot-modal-content.hbs";
import VideoPlayerUIManager from "./video-player-ui-manager";
import { loadKalturaPlayerJs } from "./helpers/load-script";
import { generateShareUrl, getHashVersion } from "./helpers/video-helpers";
import DataLayerService from "./helpers/dataLayerService";

(function () {
  const HOTSPOT_MODAL_CONTENT_ID = "hotspotModalContent";
  const imgWithHotspots = document.querySelectorAll(
    ".image-with-hotspot-container"
  );
  Modal.init();
  imgWithHotspots.forEach((el) => {
    const img = el.querySelector("img");
    if (img?.naturalHeight) {
      // image loaded
      addHotspotButtonsToImage(img);
    } else {
      // image has not loaded yet
      img?.addEventListener("load", () => {
        addHotspotButtonsToImage(img);
      });
    }
  });

  function newHotspotButton(data) {
    const span = document.createElement("span");
    const hotspotColor = !data.definitions.color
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
    button.addEventListener("click", hotspotClickHandlerGenerator(data));
    button.addEventListener("click", function () {
      this.classList.add("active");
    });
    button.appendChild(span);
    button.setAttribute("data-modal", HOTSPOT_MODAL_CONTENT_ID);

    return button;
  }

  function generateVideoPlayer({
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
      .then((data) => {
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
              }/static/styles/player.css?v=${getHashVersion()}`,
            },
          },
          `${entryId}`
        );

        videoPlayerUIManager.init();

        if (videoPlayerUIManager.kalturaPlayer) {
          videoPlayerUIManager.kalturaPlayer.addEventListener(
            videoPlayerUIManager.kalturaPlayer.Event.FIRST_PLAY,
            () => {
              if (window.dataLayer) {
                DataLayerService.sendHotspotVideoPlayEvent({
                  hotspotId,
                  hotspotURL: window.location.href.split("?")[0],
                  hotspotName,
                  hotspotVideoname: entryId,
                });
              }
            }
          );
        }
      })
      .catch((error) => {
        console.error("Failed to load the script:", error.message);
      });
  }

  /**
   * @param {Event} e
   */
  function hotspotClickHandlerGenerator(buttonData) {
    return (e) => {
      const content = document.createElement("div");
      content.id = HOTSPOT_MODAL_CONTENT_ID;
      content.classList.add("modal__content", "modal__content-hotspot");
      let modalData = {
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

      let videoData = {};
      if (modalData.hasVideo) {
        const { entryId, partnerId, uiConfId } =
          buttonData.definitions.videoData;
        const hotspotTarget = modalData.hotspotPointerEvent
          .currentTarget as HTMLElement;
        const hotspotId =
          hotspotTarget?.parentElement?.getAttribute("data-blockname");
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

      // add listener for image loading
      if (modalData.imgMarkup && !modalData.hasContent && !modalData.hasVideo) {
        addImageLoadListener(content, modalData);
      }

      // set modal visibility hidden to calculate width of modal before showing video
      const modalWindow = document.querySelector(".modal");
      if (modalData.hasVideo)
        modalWindow?.parentElement?.classList.add("is-loading-modal");
      Modal.open(
        content as any,
        onModalOpenedGenerator(modalData),
        onModalClose()
      );
    };
  }

  function setVideoSize(
    videoContainer: HTMLElement,
    modalHotSpots?: HTMLElement | null,
    videoplayerDetails?: HTMLElement | null
  ) {
    if (window.innerWidth <= 1024) {
      const videoWidth = (modalHotSpots as HTMLElement).offsetWidth;
      const videoHeight = (videoWidth * 9) / 16;
      (videoContainer as HTMLElement).style.width = videoWidth + "px";
      (videoContainer as HTMLElement).style.height = videoHeight + "px";
      (videoplayerDetails as HTMLElement).style.display = "block";
    }
  }

  function onModalOpenedGenerator(modalData) {
    return function onModalOpened() {
      const modalHotSpots = document.querySelector<HTMLElement>(
        ".modal__content-hotspot"
      );
      const parent = modalHotSpots?.closest(".modal__window");
      parent?.classList.add("modal__hotspots");

      addGtmEvent(modalData);

      // remove custom class for add new
      parent?.classList.remove("has-image");
      parent?.classList.remove("has-content");
      parent?.classList.remove("has-video");

      // set image class to modal window
      if (modalData.imgMarkup) {
        parent?.classList.add("has-image");
      }

      // set content class to modal window
      if (modalData.hasContent) {
        parent?.classList.add("has-content");
      }

      // case 1 content only
      if (!modalData.imgMarkup && !modalData.hasVideo) {
        parent?.classList.add("modal__hotspots-content-only");
      } else {
        parent?.classList.remove("modal__hotspots-content-only");

        // case has video
        if (modalData.hasVideo) {
          parent?.classList.add("has-video");

          const videoplayerDetails = modalHotSpots?.querySelector<HTMLElement>(
            ".videoplayer-details"
          ) as HTMLElement;
          let videoContainer = videoplayerDetails?.querySelector(
            ".videoplayer-inarticle-videocontainer"
          ) as HTMLElement;
          const videoplayerImg = modalHotSpots?.querySelector(
            ".videoplayer-launchplayer"
          ) as HTMLElement;

          // video has thumb image
          if (videoplayerImg) {
            setTimeout(() => {
              videoContainer.style.width = videoplayerImg.offsetWidth + "px";
              videoContainer.style.height = videoplayerImg.offsetHeight + "px";
            }, 1000);

            videoplayerImg.addEventListener("click", () => {
              modalHotSpots?.querySelector(".hotspots-img")?.remove();
              videoplayerDetails.style.display = "block";
              generateVideoPlayer(modalData);
            });

            videoplayerImg.addEventListener("keydown", (event) => {
              if (event.key === "Enter") {
                event.preventDefault();
                modalHotSpots?.querySelector(".hotspots-img")?.remove();
                videoplayerDetails.style.display = "block";
                generateVideoPlayer(modalData);
              }
            });

            const body = document.querySelector("body");
            body?.classList.remove("is-loading-modal");
          } else {
            // video without thumb image
            setTimeout(() => {
              setVideoSize(videoContainer, modalHotSpots, videoplayerDetails);
              generateVideoPlayer(modalData);

              const body = document.querySelector("body");
              body?.classList.remove("is-loading-modal");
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

          // check if the image type is GIF or not
          const isGif =
            modalData.imgMarkup.length > 0 &&
            modalData.imgMarkup.includes(".gif");
          if (isGif) parent?.classList.add("modal__hotspot-image-gift");
        }
      }

      // hide all modal contents when open modal hotspot
      const modalContents = parent?.querySelectorAll(".modal__content");
      modalContents?.forEach((content) => {
        if (content.id !== HOTSPOT_MODAL_CONTENT_ID)
          content.classList.add("modal__content--hidden");
      });

      // add target='_blank' to open new tab for links in the content
      const links = modalHotSpots?.querySelectorAll(".hotspots-desc a");
      if (links && links.length > 0) {
        links.forEach((link) => link.setAttribute("target", "_blank"));
      }
    };
  }

  function onModalClose() {
    return () => {
      const activeHotspot = document.querySelector(
        ".hotspot-icon-container.active"
      ) as HTMLElement;
      activeHotspot?.focus();
      activeHotspot?.classList.remove("active");
    };
  }

  /**
   * @param {Element} img
   */
  function addHotspotButtonsToImage(img) {
    document
      .querySelectorAll(`.hotspot-data[data-hotspot-target='#${img.id}']`)
      .forEach((hiddenEl) => {
        const data = JSON.parse(hiddenEl.innerHTML.eriDecodeBase64());
        const button = newHotspotButton(data);
        img.parentNode.appendChild(button);
        const buttonWidth = window.getComputedStyle(button).width;
        button.style.left = `calc(${data.coordinates.left}% - ${
          parseFloat(buttonWidth) / 2
        }px)`;
        button.style.top = `calc(${data.coordinates.top}% - ${
          parseFloat(buttonWidth) / 2
        }px)`;
      });
  }

  function addGtmEvent(modalData) {
    // add GTM when hotspot modal opens
    const hotspotTarget = modalData.hotspotPointerEvent
      .currentTarget as HTMLElement;
    const hotspotId = hotspotTarget.parentElement?.dataset.blockname;

    window["dataLayer"].push({
      event: "hotspotOpen",
      hotspotId,
      hotspotURL: window.location.href.split("?")[0],
    });

    // bind GTM to <a> tag on modal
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
      .querySelectorAll<HTMLAnchorElement>(`#${HOTSPOT_MODAL_CONTENT_ID} a`)
      .forEach((item) => {
        item.addEventListener("click", function (e) {
          const anchor = this as HTMLAnchorElement;

          window["dataLayer"].push({
            event: "hotspotClick",
            hotspotId,
            hotspotURL: window.location.href.split("?")[0],
            hotspotName,
            hotspotReference: anchor.href,
          });
        });
      });
  }

  function addImageLoadListener(content: HTMLElement, modalData) {
    const img = content.querySelector("img");

    // change src set
    const newSizes = img?.sizes?.replace(/(25vw|18vw|22vw)/g, "50vw");
    img && img.sizes && newSizes && (img.sizes = newSizes);

    if (img?.naturalHeight) {
      // image loaded
      adjustImageDimension(img);
    }

    // image has not loaded yet
    img?.addEventListener("load", () => {
      adjustImageDimension(img);
    });
  }

  function checkImageHasScroll(img: HTMLImageElement) {
    const modelWindow = document.querySelector<HTMLElement>(
      ".modal__window.modal__hotspots"
    );

    if (window.innerWidth <= 1024) return;

    if (!modelWindow) return;

    if (modelWindow.offsetHeight < img.offsetHeight) {
      return true;
    }
  }

  function getNaturalHeightImageDimension(src: string): Promise<number> {
    return new Promise((resolve, reject) => {
      var image = new Image();

      image.onload = function () {
        resolve(image.naturalHeight);
      };

      image.onerror = function () {
        reject(false);
      };

      image.src = src;
    });
  }

  function adjustImageDimension(img: HTMLImageElement) {
    const modelWindow = document.querySelector<HTMLElement>(
      ".modal__window.modal__hotspots"
    );

    if (!modelWindow) return;

    modelWindow.style.removeProperty("--natural-height");
    modelWindow.classList.remove("no-scroll-image");

    const isScroll = checkImageHasScroll(img);

    modelWindow.classList.add("hide-image");

    if (isScroll) {
      modelWindow.classList.add("no-scroll-image");

      getNaturalHeightImageDimension(img.currentSrc || img.src)
        .then((height: number) => {
          modelWindow.style.setProperty("--natural-height", `${height}px`);
          modelWindow.classList.remove("hide-image");
        })
        .catch(() => {
          modelWindow.classList.remove("hide-image");
        });
    } else {
      modelWindow.classList.remove("hide-image");
    }
  }
})();
