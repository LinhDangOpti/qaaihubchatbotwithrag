import { checkConsentLoaded } from "./helpers/showConsentScreen";
import "./bottom-icons";
import "./top-nav";
import "./menu-gtm";
import "@dotcom/non-requiredJs/src/hash-scroll";
import { loadGlobalComponents } from "./helpers/load-global-components";
import { lazyLoadModuleInViewPort } from "./helpers/lazyload-module-in-viewport";

loadGlobalComponents();

const optionalComponents = () => {
  const url = new URL(window.location.href);

  if (document.getElementsByClassName("carouselheroblock").length) {
    import("./carousel-hero-block-manager").catch(() => {});
  }

  if (document.getElementsByClassName("videoplayerHtml5").length) {
    import(`./hero-video-html5-manager`).catch(() => {});
  }

  if (document.querySelector(".video-teaser-with-text")) {
    import(`./video-teaser-with-text`).catch(() => {});
  }

  if (document.querySelector(".card-qwhb")) {
    import(`./quote-with-background`).catch(() => {});
  }

  if (document.querySelector(".mwc-hero")) {
    import(`./hub-hero`).catch(() => {});
  }

  if (document.querySelector(".expanding-text-block")) {
    import(`./expanding-text-block`).catch(() => {});
  }

  if (document.querySelector(".podcast-page")) {
    import(`./podcast-page`).catch(() => {});
  }

  if (document.getElementsByClassName("related-podcast").length) {
    import(`./related-podcast-manager`).catch(() => {});
  }

  if (document.getElementsByClassName("mkpl-list-search").length) {
    import(`./manager-mkpl-list-search`).catch(() => {});
  }

  if (
    document.getElementsByClassName("mkpl-request-quote-btn").length ||
    document.getElementsByClassName("mkpl-list").length
  ) {
    import(`./market-place-request-quote-manager`).catch(() => {});
  }

  if (document.getElementsByClassName("mkpl-list").length) {
    import(`./filtered-market-place-listing-page`).catch(() => {});
  }

  if (document.querySelectorAll(".channel-partner-list-container").length) {
    import(`./channel-partner-list-manager`).catch(() => {});
  }

  if (document.querySelectorAll(".blog-post-page").length) {
    import(`./blog-post-page`).catch(() => {});
  }

  if (document.getElementsByClassName("related-blogs").length) {
    import(`./related-blogs-manager`).catch(() => {});
  }

  if (document.getElementsByClassName("filtered-blogs").length) {
    import(`./filtered-blogs-manager`).catch(() => {});
  }

  if (document.getElementsByClassName("author-related-blogs").length) {
    import(`./author-related-contents-manager`).catch(() => {});
  }

  if (document.getElementsByClassName("story-block").length) {
    import(`./story-block`).catch(() => {});
  }

  if (document.getElementsByClassName("latest-news-page").length) {
    import(`./filtered-news-manager`).catch(() => {});
  }

  if (document.getElementsByClassName("generic-list-page").length) {
    import(`./generic-list-manager`).catch(() => {});
  }

  if (document.getElementsByClassName("rapp-list").length) {
    import(`./rapp-filters`).catch(() => {});
  }

  if (document.getElementsByClassName("carouselblock").length) {
    import("./carousel-block-manager").catch(() => {});
  }

  if (document.getElementsByClassName("small-carousel-block").length) {
    import("./small-carousel-block-manager").catch(() => {});
  }

  if (document.getElementsByClassName("accordion microdatafaqblock").length) {
    import("./faq-tracking").catch(() => {});
  }

  if (
    document.getElementsByClassName("js-add-event-to-calendar").length ||
    document.getElementsByClassName("event-block").length
  ) {
    import("./add-event-to-calendar").catch(() => {});
  }

  if (
    document.getElementsByClassName("js-togglemanager").length ||
    document.getElementsByClassName("js-close").length ||
    document.getElementsByClassName("js-remove").length
  ) {
    import("./generic-toggle-manager").catch(() => {});
  }

  if (document.getElementsByClassName("js-herovideo").length) {
    import(`./hero-video-manager`).catch(() => {});
  }

  lazyLoadModuleInViewPort(
    ".generic-feeds-block",
    "generic-feeds-block-manager",
  );

  lazyLoadModuleInViewPort(
    ".js-launchvideoplayer",
    "video-player-manager",
    undefined,
    () => url.searchParams.has("video-dialog"),
  );

  // handle consent if consent is loaded
  checkConsentLoaded()
    .then(() => {
      import("./process-consent-cookie").then((consentManager) => {
        consentManager.default.init();
      });
    })
    .catch((error) => {
      console.log(error);
    });

  if (document.querySelectorAll(".product-custom-tabs").length) {
    import("./tabs-manager").catch(() => {});
  }

  if (document.querySelectorAll(".productdesc-cnt > .fulldsc").length) {
    import("./portfolio-page").catch(() => {});
  }

  if (document.getElementsByClassName("js-audio-player-media-block").length) {
    import("./audio-player-media-block-manager").catch(() => {});
  }

  if (document.getElementsByClassName("js-audio-player-pcp").length) {
    import("./audio-player-pcp-manager").catch(() => {});
  }

  if (document.getElementsByClassName("social-network-wrap").length) {
    import("./social-media-feeds-block-manager").catch(() => {});
  }

  if (document.getElementsByClassName("related-contents").length) {
    import("./related-contents-manager").catch(() => {});
  }

  if (document.getElementsByClassName("bright-edge-related-contents").length) {
    import("./bright-related-contents-manager").catch(() => {});
  }

  if (document.querySelectorAll(".pressreleasesubscriptionformblock").length) {
    import("./press-release-subscription-form-manager").catch(() => {});

    document.querySelectorAll<HTMLElement>(".pr-sub").forEach((item) => {
      item.addEventListener("click", () => {
        if (!item.classList.contains("active")) item.classList.add("active");
      });
    });

    document
      .querySelectorAll<HTMLInputElement>("#InputEmail")
      .forEach((item) => {
        item.addEventListener("focus", () => {
          if (!item.closest(".pr-sub")?.classList.contains("active"))
            item.closest(".pr-sub")?.classList.add("active");
        });
      });
  }
};

optionalComponents();

export default optionalComponents;
