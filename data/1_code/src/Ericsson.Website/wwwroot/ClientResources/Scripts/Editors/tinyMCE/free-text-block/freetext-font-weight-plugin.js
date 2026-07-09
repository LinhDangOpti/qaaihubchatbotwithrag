tinymce.PluginManager.add("freetext-font-weight-tinymce", function (editor) {
    require(["/ClientResources/Scripts/Editors/custom-tiny-format-common.js"], function (common) {
        const items = [
            {text: "Extra light", format: "extraLight", weight: "200"},
            {text: "Light", format: "light", weight: "300"},
            {text: "Regular", format: "regular", weight: "400"},
            {text: "Medium", format: "medium", weight: "500"},
            {text: "Bold", format: "bold", weight: "bold"},
            {text: "Extra bold", format: "extraBold", weight: "800"},
        ];

        // register custom toolbar button
        common.registerMenuButton(editor, "fontWeightSelect", "Font weights", items);

        // register variant custom font weight formats
        common.registerFontWeightFormats(editor, items);

        return {
            getMetadata: function () {
                return {
                    name: "Custom font-weight toolbar button",
                };
            }
        };
    });
})
