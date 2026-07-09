import { encodeConsentManagerCookie } from "./encodeCookie";

const mappingConsentPurpose = {
  51: 'necessary',
  53: 'preferences',
  54: 'statistics',
  52: 'marketing',
}

export const consentMapping = {
  necessary: 'c51',
  preferences: 'c53',
  statistics: 'c54',
  marketing: 'c52',
}

/**
 * Parses the document's cookies into an object.
 * @returns {Object} An object where each property is a cookie name and its value is the cookie value.
 */
const parseCookie = (): { [key: string]: string } => {
  let cookies = document.cookie.split(';');
  let cookieValues = {};
  
  cookies.forEach(function(cookie) {
    const index = cookie.indexOf('=');
    const name = cookie.slice(0, index).trim();
    const value = decodeURIComponent(cookie.slice(index + 1));

    cookieValues[name] = value;
  });
  
  return cookieValues;
}

/**
 * Retrieves the value of a cookie by its name.
 *
 * @param {string} name - The name of the cookie to retrieve.
 * @return {string | undefined} The value of the cookie, or undefined if the cookie does not exist.
 */
const getCookieByName = (name: string) => {
  return parseCookie()[name];
};

/**
 * Reads the consent from the cookie.
 * @returns {string | undefined} The consent string if found, undefined otherwise.
 */
const readConsentFromCookie = () => {
  let consentCookie: string | undefined;

  try {
    const cookies = parseCookie();
    
    consentCookie = readConsentManagerCookie(cookies);
  } catch (error) {
    console.log(error);
  }

  return consentCookie;
}

/**
 * Reads the old consent from the cookie.
 * @returns {string | undefined} The old consent string if found, undefined otherwise.
 */
const readOldConsentFromCookie = () => {
  let consentCookie: string | undefined;

  try {
    const cookies = parseCookie();
  
    consentCookie = readConsentManagerCookie(cookies);
  } catch (error) {
    console.log(error);
  }

  return consentCookie;
}

/**
 * Reads the Consent Manager cookie.
 * @param {Object} cookies - The cookies object.
 * @returns {string | undefined} The Consent Manager cookie if found, undefined otherwise.
 */
const readConsentManagerCookie = (cookies: { [key: string]: string }) => {
  const cookieKey = Object.keys(cookies).find((key) => {
    return key.includes('__cmpccc') && !key.includes('expire');
  });
  const cookieValue = cookieKey && cookies[cookieKey];

  if(!cookieValue) {
    return;
  }

  const reader = new encodeConsentManagerCookie(cookieValue);

  reader.readInt(6);

  const version = reader.readInt(6);
  const timeCreated = reader.readDate();
  const hasUserChoice = reader.readBool();
  const purposesAllowed = reader.readRange();

  return purposesAllowed.reduce((accumulator: string, currentValue: number) => {
    return `${accumulator}${mappingConsentPurpose[currentValue]}:true;`;
  }, '');
}

export { parseCookie, readConsentFromCookie, readOldConsentFromCookie, getCookieByName };
