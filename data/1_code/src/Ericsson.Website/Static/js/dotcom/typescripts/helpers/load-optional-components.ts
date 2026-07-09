/**
 * Dynamically loads required JavaScript modules based on the presence of specific HTML elements on the page.
 *
 * @return {void}
 */
const optionalComponents = () => {
  if (document.getElementsByClassName("js-loadfacebookscript").length) {
    window.setTimeout(function () {
      requirejs(["//connect.facebook.net/sv_SE/sdk.js#xfbml=1&version=v2.5"]);
    }, 500);
  }

  if (document.querySelectorAll(".container.press-release")) {
    document
      .querySelectorAll<HTMLElement>(
        ".preamble *[style], .container.press-release .main-holder *[style]",
      )
      .forEach((item) => {
        item.removeAttribute("style");
      });
  }

  if (
    document.querySelectorAll(
      ".pressreleasepage .article-body, .bloglist-content",
    )
  ) {
    document
      .querySelectorAll<HTMLElement>(
        ".pressreleasepage .article-body *[style], .bloglist-content *[style]",
      )
      .forEach((item) => {
        item.removeAttribute("style");
      });
  }

  if (document.getElementsByClassName("latest-events-placeholder").length) {
    requirejs(["latest-events-manager"]);
  }

  if (document.getElementsByClassName("filtered-tags").length) {
    requirejs(["filtered-tags-manager"]);
  }

  if (document.getElementsByClassName("search-page-default").length) {
    requirejs(["search-manager"]);
  }

  if (document.getElementsByClassName("search-page-gst").length) {
    requirejs(["gst-search-manager"]);
  }

  if (document.getElementsByClassName("sac-results").length) {
    requirejs(["gst-auto-complete"]);
  }

  if (document.querySelectorAll(".leftnav1-mobile").length) {
    requirejs(["left-nav-mobile"]);
  }

  if (document.querySelectorAll(".left-menu").length) {
    requirejs(["left-menu-nav"]);
  }

  if (document.querySelectorAll(".notifications-feed").length) {
    requirejs(["portal-notifications-feed-manager"]);
  }

  if (document.querySelectorAll(".service-request").length) {
    requirejs(["customer-service-requests-manager"]);
  }

  if (document.querySelectorAll(".eds-account-menu-in").length) {
    requirejs(["my-user-profile-manager"]);
  }

  if (document.querySelectorAll(".notification-feed-block").length) {
    requirejs(["notification-feed-manager"]);
  }

  if (document.querySelectorAll(".section-menu").length) {
    requirejs(["section-menu"]);
  }

  if (document.querySelector("table")) {
    requirejs(["responsive-table-wrapper"]);
  }

  if (document.querySelectorAll(".expandableblock-section").length) {
    requirejs(["expandable-block-manager"]);
  }

  if (document.getElementsByClassName("Form__MainBody").length) {
    requirejs(["episerver-forms-customization"]);
  }

  if (document.getElementsByClassName("notification").length) {
    requirejs(["notification"], function (Notification) {
      Notification.default.init();
    });
  }

  if (document.getElementsByClassName("automated-highlight-block").length) {
    requirejs(["automated-highlight-block-manager"]);
  }

  if (document.querySelectorAll(".donut-graph").length) {
    requirejs(["draw-donut-graph"]);
  }

  if (document.querySelectorAll(".horizontal-bar-graph").length) {
    requirejs(["draw-horizontal-bar-graph"]);
  }

  if (document.querySelectorAll(".multi-line-chart").length) {
    requirejs(["draw-line-chart"]);
  }

  if (document.querySelectorAll(".stacked-area-chart").length) {
    requirejs(["draw-stacked-area-chart"]);
  }

  if (document.querySelectorAll(".bubble-chart").length) {
    requirejs(["draw-bubble-chart"]);
  }

  if (document.querySelectorAll(".scatter-plot").length) {
    requirejs(["draw-scatter-plot"]);
  }

  if (document.getElementsByClassName("counterblock-container").length) {
    requirejs(["counter-ticker-block"]);
  }

  if (document.getElementsByClassName("mcj-page").length) {
    requirejs(["mini-content-journey"]);
  }

  if (document.getElementsByClassName("dialog").length) {
    requirejs(["dialog-view"]);
  }

  if (document.getElementsByClassName("image-with-hotspot-container").length) {
    requirejs(["modal-hotspot-manager"]);
  }

  if (document.getElementsByClassName("sff-btn sff-btn--tu").length) {
    requirejs(["feedback-manager"]);
  }

  if (
    document.getElementsByClassName("eds-tab-list").length ||
    document.getElementsByClassName("tabs").length
  ) {
    requirejs(["tabs"], function (Tabs) {
      Tabs.default.init();
    });
  }

  if (document.getElementsByClassName("autocomplete-search").length) {
    requirejs(["autocomplete-search"]);
  }

  if (document.getElementsByClassName("simpleheroblock").length) {
    requirejs(["simple-hero"]);
  }

  if (document.getElementsByClassName("storytelling-container").length) {
    requirejs(["storytelling"]);
  }

  if (document.getElementsByClassName("sticky-share-fn__items").length) {
    requirejs(["share-social-links"]);
  }

  if (document.getElementsByClassName("popup-block").length) {
    requirejs(["popup"], function (popup) {
      popup.default.init();
    });
  }

  if (document.getElementsByClassName("event-block").length) {
    requirejs(["events-block-manager"], function (eventBlockManager) {
      eventBlockManager.default.init();
    });
  }

  if (
    document.getElementsByClassName("etr-hero").length ||
    document.getElementsByClassName("section-start-page").length
  ) {
    requirejs(["reference-tooltips"]);
    requirejs(["breadcrumbs"], function (Breadcrumbs) {
      Breadcrumbs.default.init();
    });
  }

  if (document.getElementsByClassName("etr-hero").length) {
    requirejs(["modalalt"]);
  }

  if (
    document.querySelector(
      'form.EPiServerForms input[name="__RequestVerificationToken"]',
    )
  ) {
    requirejs(["form"]);
  }

  const page = document.querySelector<HTMLElement>("#page");

  if (page && page.dataset.enableCtrTracking === "true") {
    requirejs(["tracking-block-viewport"]);
  }

  // load tracking click
  if (page && page.dataset.enableTrackingClick === "true") {
    requirejs(["tracking-click-event"]);
  }

  if (document.getElementsByClassName("fake-click").length) {
    requirejs(["fake-click"]);
  }

  if (document.querySelector('[data-gif-image="True"]')) {
    requirejs(["gif-image-manager"]);
  }

  if (document.getElementsByClassName("pause-element").length) {
    requirejs(["pause-element"]);
  }

  if (document.getElementsByClassName("curtain-row").length) {
    requirejs(["curtain"]);
  }

  if (document.getElementsByClassName("txt-rev").length) {
    requirejs(["fading-text"]);
  }
  if (document.getElementsByClassName("expandinghighlightblock").length) {
    requirejs(["expanding-highlight"]);
  }
  if (document.getElementsByClassName("egallery-wrap").length) {
    requirejs(["gallery"]);
  }

  if (document.getElementsByClassName("recommendation-content").length) {
    requirejs(["recommendation"]);
  }
};

export { optionalComponents };
