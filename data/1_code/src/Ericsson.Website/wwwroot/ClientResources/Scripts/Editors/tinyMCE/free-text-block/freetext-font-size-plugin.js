tinymce.PluginManager.add("freetext-font-size-tinymce", function (editor) {
    require(["/ClientResources/Scripts/Editors/custom-tiny-format-common.js"], function (common) {
        let items = [
            {text: '16px', format: '16px', class: 'ft-fz-7'},
            {text: '22px', format: '22px', class: 'ft-fz-6'},
            {text: '28px', format: '28px', class: 'ft-fz-5'},
            {text: '40px', format: '40px', class: 'ft-fz-4'},
            {text: '52px', format: '52px', class: 'ft-fz-3'},
            {text: '60px', format: '60px', class: 'ft-fz-2'},
            {text: '88px', format: '88px', class: 'ft-fz-1'}
        ]

        // register custom toolbar button
        common.registerMenuButton(editor, "fontSizeSelect", "Font sizes", items);
        
        // register variant custom font-size formats
        common.registerFontSizeFormats(editor, items);

        return {
            getMetadata: function () {
                return {
                    name: "Custom font-size toolbar button",
                };
            }
        };
    })
})
