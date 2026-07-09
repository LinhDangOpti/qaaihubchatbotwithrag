import TabsManagerHelpers from "./helpers/tabs-manager-helper";

const tabsManager = new TabsManagerHelpers({
    tabsContainerSelector: ".product-custom-tabs"
});

tabsManager.init();