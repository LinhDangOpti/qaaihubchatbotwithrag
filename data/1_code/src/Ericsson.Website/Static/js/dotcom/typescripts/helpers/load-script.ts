export interface KalturaPlayerJSPromiseResult {
    status: boolean;
    message?: string
}

/**
 * Dynamically loads a script into the HTML document.
 * 
 * @param {string} FILE_URL - The URL of the script to be loaded.
 * @param {boolean} [async=true] - Determines if the script should be loaded asynchronously.
 * @param {string} [type="text/javascript"] - The MIME type of the script.
 * @returns {Promise<KalturaPlayerJSPromiseResult>} A promise that resolves with the load status and an optional error message.
 */
const loadScript = (
    FILE_URL: string,
    async: boolean = true,
    type: string = "text/javascript"
): Promise<KalturaPlayerJSPromiseResult> => {
    return new Promise((resolve, reject) => {
        try {
            const scriptEle = document.createElement("script");
            scriptEle.type = type;
            scriptEle.async = async;
            scriptEle.src = FILE_URL;
            scriptEle.addEventListener("load", (ev) => {
                resolve({ status: true });
            });

            scriptEle.addEventListener("error", (ev) => {
                reject({
                    status: false,
                    message: `Failed to load the script ${FILE_URL}`,
                });
            });

            document.body.appendChild(scriptEle);
        } catch (error) {
            reject(error);
        }
    });
};

const loadKalturaPlayerJs = (
    FILE_URL: string,
    async: boolean = true,
    type: string = "text/javascript"
) => {
    return loadJsByOrder(waitKalturaPlayerJs.bind(undefined, FILE_URL, async, type));
}

const waitKalturaPlayerJs = (
    FILE_URL: string,
    async: boolean = true,
    type: string = "text/javascript"
): Promise<KalturaPlayerJSPromiseResult> => {
    return new Promise((resolve, reject) => {
        // check dependencies are loaded or not. e.g: define('file-name')
        checkRequireScriptLoaded().then(() => {
            // check dependencies of dependencies are loaded or not. e.g: define('file-name', ['dependencies'])
            setTimeout(() => {
                checkRequireScriptLoaded().then(() => {
                    let oldAmdFunction;
    
                    if(window.define) {
                        oldAmdFunction = window.define.amd;
                        window.define.amd = undefined;
                    }
    
                    // remove old script
                    const oldScript = document.querySelector<HTMLScriptElement>(`script[src="${FILE_URL}"]`);
    
                    if(oldScript) {
                        oldScript.remove();
                    }
    
                    return loadScript(FILE_URL, async, type).then(() => {
                        window.define.amd = oldAmdFunction || { jQuery: true };
                        resolve({
                            status: true
                        });
                    });
                }).catch(() => {
                    reject({
                        status: false,
                        message: `Failed to load the script ${FILE_URL}`,
                    });
                });
            }, 60);
        }).catch(() => {
            reject({
                status: false,
                message: `Failed to load the script ${FILE_URL}`,
            });
        })
    });
};

const checkRequireScriptLoaded = () => {
    const scripts = document.querySelectorAll<HTMLScriptElement>("script[data-requiremodule]:not([data-loaded])");

    return Promise.all(Array.from(scripts).map((script) => new Promise((resolve, reject) => {
        if(script.getAttribute('data-requiremodule') === 'global.bundle') {
            resolve(true);

            return;
        }

        // if js is loaded but not run yet
        setTimeout(() => {
            if(script.dataset.loaded === 'true') {
                resolve(true);
            }
        }, 60);

        script.addEventListener('load', () => {
            setTimeout(() => {
                resolve(true);
            }, 60);
        });

        script.addEventListener('error', () => {
            setTimeout(() => {
                resolve(true);
            }, 60);
        });
    })));
};

const loadJsByOrder = (callback: () => Promise<KalturaPlayerJSPromiseResult>): Promise<KalturaPlayerJSPromiseResult> => {
    if(!window.loadJsByOrder) {
        window.loadJsByOrder = Promise.resolve(true).then(callback);
    } else {
        window.loadJsByOrder = window.loadJsByOrder.then(callback);
    }

    return window.loadJsByOrder;
}

export { loadScript, loadKalturaPlayerJs }
