define(['../../custom-tiny-format-common'], function (common) {
    return function (settings, a) {
        return Object.assign(settings, {
            content_css: ["/static/styles/eds-libraries.css"],
            toolbar1: "fontWeightSelect fontSizeSelect | undo | redo | removeformat",
            paste_as_text: true,
            preview_styles: 'line-height font-size font-weight font-family',
            cache_suffix: common.generateRandomCacheSuffix(),
            content_style: `
                body { 
                    margin: 0 0.25rem!important; 
                }
                
                p {
                    font-size: 22px;
                    line-height: 28px;
                }
            `,
        });
    };
});