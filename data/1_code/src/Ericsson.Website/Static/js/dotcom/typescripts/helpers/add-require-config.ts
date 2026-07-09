/**
 * Sets up the RequireJS configuration with the specified paths for modules.
 * This function initializes the RequireJS configuration object with the provided paths
 * for various modules, such as jQuery, Handlebars, and more. It also sets
 * the `waitSeconds` option to 0 to avoid timeouts when requiring modules.
 *
 * @return {void} This function does not return anything.
 */
const addRequireConfig = () => {
    const config = {
        waitSeconds: 0, // avoid timeout of requiring,
        paths: {
            "handlebars.runtime": 'handlebars.runtime.min',
            accordion: 'accordion',
            breadcrumbs: 'breadcrumbs',
            dialog: 'dialog',
            dropdown: 'dropdown',
            accountMenu: 'accountMenu',
            navigation: "navigation",
            "menu-gtm": "menu-gtm",
            modal: "modal",
            tabList: "tabList",
            tabs: "tabs",
            calendar: "calendar",
            keyboardNav: "keyboardNav",
            tree: 'tree',
            leftMenu: 'leftMenu',
            notification: 'notification',
            donutGraph: 'donutGraph',
            horizontalBarGraph: 'horizontalBarGraph',
            lineChart: 'lineChart',
            stackedAreaChart: 'stackedAreaChart',
            bubbleChart: 'bubbleChart',
            scatterPlot: 'scatterPlot',
            "CryptoJS": "https://cdnjs.cloudflare.com/ajax/libs/crypto-js/3.1.2/rollups/aes",
        },
        onNodeCreated: (node: HTMLScriptElement) => {
            node.addEventListener('load', () => {
                node.setAttribute('data-loaded', 'true');
            });
        }
    };
    requirejs.config(config);
}

export { addRequireConfig };