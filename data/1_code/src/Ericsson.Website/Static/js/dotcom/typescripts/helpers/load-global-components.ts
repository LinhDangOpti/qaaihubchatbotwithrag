import { lazyLoadModuleInViewPort } from "./lazyload-module-in-viewport";

/**
 * Initializes global components on the page.
 *
 * This function loads the necessary global components for every page. It
 * requires the "process-cookie-storage", "topnav", and "menu-gtm" modules.
 * It also loads the "footer-mobile" module using lazy loading. If the URL
 * pathname has more than 2 segments, it loads the "breadcrumbs" module and
 * initializes it. It also adds a resize event listener to reinitialize the
 * breadcrumbs when the window is resized.
 *
 * @return {void} This function does not return anything.
 */
const loadGlobalComponents = () => {
    //Get things every page needs. 
    lazyLoadModuleInViewPort('footer', "footer-mobile");

    const pageUrl = new URL(window.location.href);
    const segmentCount = pageUrl.pathname.split('/').length;
    const isStartPage = document.querySelector<HTMLElement>('.start-page') != null;
    
    if (segmentCount > 2 || isStartPage) {
        import("../../../eds-modules/breadcrumbs").then((Breadcrumbs) => {
            Breadcrumbs.default.init();

            window.addEventListener("resize", () => {
                Breadcrumbs.default.init();
            });
        });
    }

}

export { loadGlobalComponents }