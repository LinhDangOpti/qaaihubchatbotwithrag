/**
 * Calculates the scroll position of an element relative to the top of the viewport.
 *
 * @param {HTMLElement} el - The element to calculate the scroll position for.
 * @return {number} The scroll position of the element relative to the top of the viewport.
 */
const getScrollTop = (el: HTMLElement) => {
    const headerHeight = document.querySelector<HTMLElement>(".header")?.offsetHeight || 0;
    const sectionMenuHeight = document.querySelector<HTMLElement>(".section-menu")?.offsetHeight || 0;
    const rect = el.getBoundingClientRect();
    const scrollTop = rect.top + window.scrollY - headerHeight - sectionMenuHeight + 1;

    return scrollTop;
}

/**
 * Scrolls to the element specified by the current URL's hash, waiting for any preloader elements to be hidden first.
 *
 * @return {void} This function does not return anything.
 */
const scrollToHashtag = () => {
    function smoothScrollTo(position) {
        window.scrollTo({
            top: position,
            behavior: "smooth"
        });
    }

    const preloader = document.querySelectorAll<HTMLElement>(".preloader");
    const preloaderHidden = document.querySelectorAll<HTMLElement>(".preloader.hidden");

    if (preloader.length !== preloaderHidden.length) {
        const interval = setInterval(function () {
            if (preloader.length === preloaderHidden.length) {
                const hashEl = document.querySelector<HTMLElement>(window.location.hash);

                hashEl && setTimeout(() => {
                    smoothScrollTo(getScrollTop(hashEl));
                });

                clearInterval(interval);
            }
        }, 200);
    } else {
        const hashEl = document.querySelector<HTMLElement>(window.location.hash);
        hashEl && setTimeout(() => {
            smoothScrollTo(getScrollTop(hashEl));
        }, 500);
    }
}

export { scrollToHashtag };