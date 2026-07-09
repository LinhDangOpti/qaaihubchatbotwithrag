define([], function () {
    return {
        _edsCssUrl: "/static/styles/eds-libraries.css",
        _contentBodyStyles: ` 
            body { 
                   margin: 0 0.25rem!important; 
                 }
                
                p {
                    font-size: 22px;
                    line-height: 28px;
                }`,
        getCommonSettings: function () {
          return  {
              content_css: [this._edsCssUrl],
              paste_as_text: true,
              cache_suffix: this.generateRandomCacheSuffix(),
              content_style: this._contentBodyStyles
          };  
        },
        mergeCommonSettings: function (originSettings, userSettings = {}) {
            return {...this.getCommonSettings(), ...originSettings, ...userSettings};
        },
        toggleFormat: function (editor, items, formatName) {
            items.forEach(item => {
                if (item.format !== formatName) {
                    editor.formatter.remove(item.format);
                }
            });
            editor.execCommand('mceToggleFormat', false, formatName);
        },
        registerMenuButton: function (editor, registerName, buttonName, items) {
            editor.ui.registry.addMenuButton(registerName, {
                text: buttonName,
                fetch: callback => this.createToggleMenuItems(editor, items, callback)
            });
        },
        createToggleMenuItems: function (editor, items, callback) {
            callback(items.map(item => ({
                type: "togglemenuitem",
                text: item.text,
                onAction: () => this.toggleFormat(editor, items, item.format),
                onSetup: api => api.setActive(editor.formatter.match(item.format)),
            })));
        },
        registerFontSizeFormats: function (editor, items) {
            editor.on("init", function () {
                items.forEach((item) => {
                    editor.formatter.register(item.format, {
                        inline: "span",
                        classes: item.class,
                    });
                })
            });
        },
        registerFontWeightFormats: function (editor, items) {
            editor.on("init", () => {
                items.forEach(item => {
                    editor.formatter.register(item.format, {
                        inline: "span",
                        styles: {fontWeight: item.weight},
                    });
                });
            });
        },
        // generate random cache_suffix string to force tinymce to always reload the newest version of plugin
        generateRandomCacheSuffix: function () {
            return `?v1.${Math.floor(Math.random() * 10)}.${Math.floor(Math.random() * 1000)}`;
        }
    }
})