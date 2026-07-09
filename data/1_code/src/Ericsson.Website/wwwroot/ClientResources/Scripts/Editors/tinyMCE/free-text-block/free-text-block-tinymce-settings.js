define(['../../custom-tiny-format-common'], function (common) {
    return function (settings) {
        return Object.assign(settings, {
            content_css: ["/static/styles/eds-libraries.css"],
            content_style: `
                body {
                    margin: 0.25rem 0.25rem 0 !important;
                }
            `,
            toolbar1: "epi-link anchor | epi-personalized-content | cut copy pastetext | removeformat | fullscreen code sectionmenu",
            toolbar2: "superscript subscript | numlist bullist | fontWeightSelect fontSizeSelect | undo redo | searchreplace | alignleft aligncenter",
            extended_valid_elements: "section-menu, script",
            custom_elements: "section-menu, script",
            cache_suffix: common.generateRandomCacheSuffix()
        });
    };
});