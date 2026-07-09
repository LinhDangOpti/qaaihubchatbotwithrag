/**
 * Scrolls to the anchor area specified by window.journey.hash.
 *
 * @param {HTMLElement} sectionMenu - Optional. The section menu element.
 * @return {void} This function does not return anything.
 */
const anchorScroll = (sectionMenu?: HTMLElement) => {
    if(!window.journey || !window.journey.hash) {
        return;
    }

    let anchorArea = document.querySelector<HTMLElement>(window.journey.hash);

    if (!anchorArea) {
        return;
    }

    const anchorPosition = anchorArea.offsetTop;
    const titleArea = document.querySelector<HTMLElement>('.mcj-page__sbar .mcj-sidebar__tgl');
    const titleAreaTop = titleArea ? titleArea.offsetTop + titleArea.clientHeight : 0;
    let sectionBarTop = 0;

    if (sectionMenu && window.innerWidth < 1024) {
        const rect = sectionMenu.getBoundingClientRect();
        let initSectionMenuOffset = rect.top + window.scrollY - titleAreaTop;

        if (anchorPosition > initSectionMenuOffset) {
            sectionBarTop = sectionMenu.clientHeight;
        }
    }

    let actualPosition = anchorPosition - (sectionBarTop + titleAreaTop);

    if (actualPosition !== anchorPosition) {
        if (window.location.hash !== window.journey.hash) {
            window.location.hash = window.journey.hash;
            window.journey = undefined;
        }

        window.scrollTo({
            top: actualPosition,
            behavior: "smooth"
        });
    }
}

/**
 * Delays the scroll to the anchor area by a specified amount of time.
 *
 * @param {HTMLElement} sectionMenu - Optional. The section menu element.
 * @param {number} delayTime - Optional. The delay time in milliseconds. Defaults to 200.
 * @return {void} This function does not return anything.
 */
const scrollDelay = (sectionMenu?: HTMLElement, delayTime = 200) => {
    setTimeout(() => {
        anchorScroll(sectionMenu);
    }, delayTime);
}

export { scrollDelay };
