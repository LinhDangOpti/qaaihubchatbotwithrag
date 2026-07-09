export const moduleAttrKey = "module-name";
export const observerViewportOptions = {
    root: window.document,
    rootMargin: "600px",
    threshold: 0,
};

/**
 * Asynchronously handles the loading of modules when they are in the viewport.
 *
 * @param {IntersectionObserverEntry[]} entries - An array of IntersectionObserverEntry objects representing the entries of the observer.
 * @param {IntersectionObserver} _observer - The IntersectionObserver object that is calling the callback function.
 * @return {Promise<void>} - A promise that resolves when all modules have been loaded.
 */
const loadModulesHandler = async (entries, _observer) => {
    if (!entries.length) {
        return;
    }

    for (const entry of entries.filter(e => e.isIntersecting)) {
        executeLoadModule(entry);
    }

}

/**
 * Asynchronously executes the load module function when a module is in the viewport.
 *
 * @param {IntersectionObserverEntry} entry - The entry representing the module in the viewport.
 * @return {Promise<void>} A promise that resolves when the module has been loaded.
 */
const executeLoadModule = async (entry) => {
    viewportObserver.unobserve(entry.target);
    const moduleName = entry.target.getAttribute(moduleAttrKey);

    if (moduleName) {
        // remove all others observer using for the same module
        setTimeout(() => {
            const allEntryUsingSameModule = document.querySelectorAll(`[${moduleAttrKey}="${moduleName}"]`);

            allEntryUsingSameModule.forEach(async observerEl => {
                viewportObserver.unobserve(observerEl);
            });
        }, 250);

        const lazyLoadConfig = window.lazyLoadModules[moduleName];

        if (lazyLoadConfig && typeof lazyLoadConfig.moduleHandler == "function") {
            lazyLoadConfig.moduleHandler();
        }
    }
};

/**
 * Lazily loads a module when an element matching the provided selector
 * comes into the viewport. If the device is not mobile, the module is loaded
 * immediately. If a forceLoadHandler is provided and it returns true, the
 * module is loaded immediately. The module is loaded using requirejs.
 *
 * @param {string} selector - The CSS selector to match elements to observe.
 * @param {string} file - The name of the module to load.
 * @param {(module: any) => void | null} [moduleLoader] - A function to call
 * with the loaded module. Defaults to a no-op function.
 * @param {() => boolean} [forceLoadHandler] - A function that returns true if
 * the module should be loaded immediately. Defaults to a function that always
 * returns false.
 * @return {Promise<void>} A Promise that resolves when the module is loaded.
 */
const lazyLoadModuleInViewPort = async (selector, file: 'footer' | 'footer-mobile' | 'video-player-manager' | 'generic-feeds-block-manager', moduleLoader: (module) => void | null = () => { }, forceLoadHandler = () => false) => {
    const elements = document.querySelectorAll(selector);

    if (!elements.length) {
        return;
    }
    // only lazy load if device is mobile, otherwise load directly
    if (!window.optimizedLoadForPoorDevice()) {
        loadFile(file, moduleLoader);

        return;
    }
    if (typeof forceLoadHandler == "function" && forceLoadHandler()) {
        loadFile(file, moduleLoader);

        return;
    }

    const moduleHandler = async () => {
        loadFile(file, moduleLoader);
    };

    const moduleConfig = { moduleName: file, moduleSelector: selector, moduleHandler, isLoaded: false };

    window.lazyLoadModules[file] = moduleConfig;

    elements.forEach(element => {
        // add module file as an attribute of element
        element.setAttribute(moduleAttrKey, file);

        // start obverse element
        viewportObserver.observe(element);
    });
}

const loadFile = (file: 'footer' | 'footer-mobile' | 'video-player-manager' | 'generic-feeds-block-manager', moduleLoader: (module) => void | null = () => { }) => {
    file === 'footer' && import("../../../eds-modules/footer").then((module) => {
        if (typeof moduleLoader == "function") {
            moduleLoader(module);
        }
    }).catch(() => {});
    file === 'footer-mobile' && import("../footer-mobile").then((module) => {
        if (typeof moduleLoader == "function") {
            moduleLoader(module);
        }
    }).catch(() => {});
    file === 'video-player-manager' && import("../video-player-manager").then((module) => {
        if (typeof moduleLoader == "function") {
            moduleLoader(module);
        }
    }).catch(() => {});
    file === 'generic-feeds-block-manager' && import("../generic-feeds-block-manager").then((module) => {
        if (typeof moduleLoader == "function") {
            moduleLoader(module);
        }
    }).catch(() => {});
}

const viewportObserver = new IntersectionObserver(loadModulesHandler, observerViewportOptions);

export { lazyLoadModuleInViewPort };