define(['../../custom-tiny-format-common'], function (common) {
    return function (settings) {
        return Object.assign(settings, {
            toolbar1: "epi-link anchor | epi-personalized-content | cut copy pastetext | removeformat | fullscreen code | sectionmenu",
            toolbar2: "superscript subscript | fontWeightSelect fontSizeSelect | numlist bullist undo redo | searchreplace align-block",
            toolbar3: "table tableprops tabledelete | tablerowprops tablecellprops | tableinsertrowbefore tableinsertrowafter tabledeleterow | tableinsertcolbefore tableinsertcolafter tabledeletecol | tablesplitcells tablemergecells",
            cache_suffix: common.generateRandomCacheSuffix(),
        });
    };
});