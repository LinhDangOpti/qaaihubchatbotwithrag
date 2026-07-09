import { consentMapping, parseCookie } from "./parseCookie";

/**
 * Order of cookie purposes.
 */
const purposeOrder = {
  necessary: 1,
  functional: 2,
  preferences: 2,
  statistics: 3,
  marketing: 4,
}

/**
 * Get cookie purpose names by Consent Manager.
 * @returns {string[]} An array of cookie purpose names.
 */
const getCookiePurposeNameByConsentManager = (): string[] => {
  const data = window.__cmp && window.__cmp('getCMPData');
  const purposeNames = data && data.purposeConsents && data.purposesList && data.purposesList.filter((purpose) => {
      return data.purposeConsents[purpose.id];
  }).map((purpose) => purpose.name.trim().toLowerCase());

  return purposeNames || [];
}

/**
 * Get cookie purpose names.
 * @returns {string[]} An array of cookie purpose names.
 */
const getCookiePurposeNames = () => {
  const purposeNames = getCookiePurposeNameByConsentManager();

  return purposeNames;
}

/**
 * check consent is set or not
 */
const isConsentSet = () => {
  const cookies = parseCookie();

  const hasCMPConsent = Object.keys(cookies).some((key) => {
    return key.includes('__cmpconsent') && !key.includes('expire');
  });

  return hasCMPConsent;
}

/**
 * Check full consent
 */
const isFullConsent = () => {
  const purposeNames = getCookiePurposeNames();
  const initPurposeNames = Object.keys(consentMapping);

  return purposeNames.length === initPurposeNames.length;
}

export { getCookiePurposeNameByConsentManager, getCookiePurposeNames, isConsentSet, isFullConsent };
