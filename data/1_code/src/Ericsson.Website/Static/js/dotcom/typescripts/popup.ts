import CommonUtils from "./common-utils";
import DataLayerService from "./helpers/dataLayerService";


interface PagePopup {
  pageId: string;
  blockId: string;
  language: string;
  expirationDate: string;
}

const Popup = {
  notification: ".notification",
  closePopupIconSelector: ".notification .close",
  ctaBtnSelector: ".notification .btn",
  popupBlockClosedCookie: "Ericsson_Popup_Block_Closed",
  showPopupAfter: 0,
  closeButtonClickCookieExpireDays: 90,
  ctaButtonClickCookieExpireDays: 540,
  init: function () {
    var base = this;

    //No cookie found, show subscription popup
    if (document.querySelector(base.notification) !== null) {
      const divNotification = document.querySelector(
        base.notification
      ) as HTMLDivElement;
      const showAfterValue = divNotification.dataset.showafter;
      const currentPageId = divNotification.dataset.pageid || "";
      const currentPageLanguage = divNotification.dataset.language || "";
      const currentBlockId = divNotification.dataset.blockid || "";
      const currentBlockName = divNotification.dataset.blockname || "";

      const popup: PagePopup = {
        pageId: currentPageId,
        blockId: currentBlockId,
        language: currentPageLanguage,
        expirationDate: "",
      };

      var cookieData = base.getCurrentPagePopupClosedCookie(popup);

      //If no popup cookie for this page is found or expired then show popup
      if (!cookieData) {
        if (showAfterValue !== undefined) {
          base.showPopupAfter = parseInt(showAfterValue, 10);
        }

        setTimeout(() => {
          divNotification.classList.add("open");
          divNotification.focus();

          //Add GTM data layer
          DataLayerService.sendPopupLoadedEvent({
            popupId: currentBlockName,
            blockId: currentBlockId,
          });
        }, base.showPopupAfter * 1000);
      }

      //cleanup expired popup cookie
      base.cleanupExpiredPagePopupCookie();
    }

    base.registerEventHandler();
  },
  registerEventHandler: function () {
    const self = this;

    const divNotification = document.querySelector(
      self.notification
    ) as HTMLDivElement;
    const closePopupBtn = document.querySelector(self.closePopupIconSelector);
    const ctaBtn = document.querySelector(self.ctaBtnSelector);
    const currentPageId = divNotification.dataset.pageid || "";
    const currentPageLanguage = divNotification.dataset.language || "";
    const currentBlockId = divNotification.dataset.blockid || "";
    const currentBlockName = divNotification.dataset.blockname || "";
    const currentButtonLink = divNotification.dataset.buttonlink || "";

    const popup: PagePopup = {
      pageId: currentPageId,
      blockId: currentBlockId,
      language: currentPageLanguage,
      expirationDate: "",
    };

    closePopupBtn?.addEventListener("click", function () {
      self.setCurrentPagePopupClosedCookie(
        popup,
        self.closeButtonClickCookieExpireDays
      );

      // Add GTM data layer
      DataLayerService.sendPopupCloseEvent({
        popupId: currentBlockName,
        blockId: currentBlockId,
      });
    });

    ctaBtn?.addEventListener("click", function () {
      self.setCurrentPagePopupClosedCookie(
        popup,
        self.ctaButtonClickCookieExpireDays
      );

      // Add GTM data layer
      DataLayerService.sendPopupClickEvent({
        popupId: currentBlockName,
        blockId: currentBlockId,
        targetURL: currentButtonLink,
      });
    });
  },
  getCurrentPagePopupClosedCookie: function (popup: PagePopup) {
    const self = this;

    const cookieData = CommonUtils.getCookie(self.popupBlockClosedCookie);

    if (cookieData) {
      var pages = JSON.parse(cookieData);

      const currentPopup = pages.find((obj: PagePopup) => {
        return obj.blockId === popup.blockId && obj.language === popup.language;
      });

      if (currentPopup) {
        return !(Date.now() > Date.parse(currentPopup.expirationDate));
      }
    }

    return false;
  },
  setCurrentPagePopupClosedCookie: function (popup: PagePopup, exdays: number) {
    const self = this;

    var cookieData = CommonUtils.getCookie(self.popupBlockClosedCookie);

    const d = new Date();
    d.setTime(d.getTime() + exdays * 24 * 60 * 60 * 1000);

    popup.expirationDate = d.toUTCString();

    let pages = cookieData ? JSON.parse(cookieData) : [];

    pages.push(popup);

    // Set maximum value for popup block cookie
    CommonUtils.setCookie(
      self.popupBlockClosedCookie,
      JSON.stringify(pages),
      400
    );
  },
  deleteCurrentPagePopupClosedCookie: function (popup: PagePopup) {
    const self = this;

    var cookieData = CommonUtils.getCookie(self.popupBlockClosedCookie);

    if (cookieData) {
      var pages = JSON.parse(cookieData);

      const findIndex = pages.findIndex(
        (obj: PagePopup) =>
          obj.blockId === popup.blockId && obj.language === popup.language
      );

      findIndex !== -1 && pages.splice(findIndex, 1);

      const jsonStr = JSON.stringify(pages);

      // Set maximum value for popup block cookie
      CommonUtils.setCookie(self.popupBlockClosedCookie, jsonStr, 999999);
    }
  },
  cleanupExpiredPagePopupCookie: function () {
    const self = this;

    var cookieData = CommonUtils.getCookie(self.popupBlockClosedCookie);

    if (cookieData) {
      var pages = JSON.parse(cookieData);

      const remainingPages = pages.filter(
        (page: PagePopup) => Date.parse(page.expirationDate) > Date.now()
      );

      const jsonStr = JSON.stringify(remainingPages);

      // Set maximum value for popup block cookie
      CommonUtils.setCookie(self.popupBlockClosedCookie, jsonStr, 999999);
    }
  },
};

export default Popup;
