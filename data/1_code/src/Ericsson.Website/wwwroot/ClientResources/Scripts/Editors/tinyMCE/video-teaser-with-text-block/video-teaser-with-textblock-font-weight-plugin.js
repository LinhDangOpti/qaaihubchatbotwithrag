tinymce.PluginManager.add("video-teaser-with-text-block-font-weight-tinymce", function (editor) {
    require(["/ClientResources/Scripts/Editors/custom-tiny-format-common.js"], function (common) {
        const items = [
            {text: "Hilda Extra Light", format: "extraLight", weight: "200"},
            {text: "Hilda Light", format: "light", weight: "300"},
            {text: "Hilda Regular", format: "regular", weight: "400"},
            {text: "Hilda Medium", format: "medium", weight: "500"},
            {text: "Hilda Bold", format: "bold", weight: "bold"},
            {text: "Hilda Extra Bold", format: "extraBold", weight: "900"},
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
});
