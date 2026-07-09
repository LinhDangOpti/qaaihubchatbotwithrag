/**
 * Adjusts the position of the legacy banner based on the scroll position.
 *
 * @return {void} This function does not return a value.
 */
const legacyBannerPosition = () => {
    const scroll = window.scrollY;
    const banner = document.querySelector<HTMLElement>('.legacy-banner');
    let pos = 56 - scroll;

    if (pos < 0) {
        pos = 0;
    }

    banner?.style.setProperty('top', pos + 'px');
}

export { legacyBannerPosition }