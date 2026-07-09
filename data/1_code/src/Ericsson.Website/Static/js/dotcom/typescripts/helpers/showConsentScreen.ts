/**
 * Shows the consent screen if the user is not logged in.
 * It checks for the presence of consentManager and calls their respective methods to show the consent screen.
 */
const showConsentScreen = () => {
  const isLoggedIn = document.documentElement.classList.contains("logged-in");

  if (!!isLoggedIn) {
    return;
  }

  // show consent screen for consentManager
  window.__cmp && window.__cmp("showScreen");
};

/**
 * Withdraws the consent if the user is not logged in.
 * It checks for the presence of consentManager and calls their respective methods to withdraw the consent.
 */
const withDrawConsent = () => {
  const isLoggedIn = document.documentElement.classList.contains("logged-in");

  if (!!isLoggedIn) {
    return;
  }

  // set consent for consentManager
  if (window.__cmp) {
    window.__cmp("setConsent", 0);
  }
};

/**
 * Check if the consent banner is already open.
 * @returns {boolean} - True if the consent banner is open, false otherwise.
 */
const checkBannerIsAlreadyOpen = () => {
  return checkConsentManagerIsOpen();
};

/**
 * Check if the consent manager is open.
 * @returns {boolean} - True if the consent manager is open, false otherwise.
 */
const checkConsentManagerIsOpen = () => {
  const cmpWrapper = document.querySelector(".cmpwrapper");

  return (
    cmpWrapper &&
    cmpWrapper.shadowRoot &&
    cmpWrapper.shadowRoot.querySelector("#cmpbox") &&
    !cmpWrapper.shadowRoot
      .querySelector("#cmpbox")
      ?.classList.contains("cmpboxclosed")
  );
};

// check consent manager is loaded
const checkConsentLoaded = () => {
  return new Promise((resolve, reject) => {
    let count = 0;
    let timerId: NodeJS.Timeout;

    if (window.isConsentLoadFailed) {
      reject("Consent not loaded");

      return;
    }

    const isConsentLoaded = () => {
      count++;
      clearTimeout(timerId);

      if (count > 20) {
        reject("Consent not loaded");
        window.isConsentLoadFailed = true;

        return;
      }

      if (
        window.cmpmngr &&
        window.cmpmngr.initDone &&
        window.__cmp &&
        window.cmp_config_data &&
        window.cmpmngr.pvFired
      ) {
        window.isConsentManagerLoaded = true;
        resolve(true);

        return;
      }

      timerId = setTimeout(isConsentLoaded, 500);
    };

    isConsentLoaded();
  });
};

export { showConsentScreen, withDrawConsent, checkBannerIsAlreadyOpen, checkConsentLoaded };
