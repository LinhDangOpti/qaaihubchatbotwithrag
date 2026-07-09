/**
 * Checks if the given selector is a valid CSS selector.
 *
 * @param {string} selector - The CSS selector to validate.
 * @return {boolean} Returns true if the selector is valid, false otherwise.
 */
const isValidSelector = (selector) => {
    if (typeof (selector) !== 'string') {
        return false;
    }

    try {
        document.querySelector<HTMLElement>(selector);
    } catch (error) {
        return false;
    }

    return true;
}

const getBuildVersion = () => {
  const agent = document.querySelector<HTMLElement>('meta[name="e.buildversion"]');

  return agent?.getAttribute("content") || "";
}

export { isValidSelector, getBuildVersion };