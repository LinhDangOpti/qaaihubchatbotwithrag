tinymce.PluginManager.add("custom-font-weight", function (editor) {
    require(["/ClientResources/Scripts/Editors/custom-tiny-format-common.js"], function (common) {
        const fontsSettings = [
            {text: "Hilda Extra Light", format: "extraLight", weight: "200"},
            {text: "Hilda Light", format: "light", weight: "300"},
            {text: "Hilda Regular", format: "regular", weight: "400"},
            {text: "Hilda Medium", format: "medium", weight: "500"},
            {text: "Hilda Bold", format: "bold", weight: "bold"},
            {text: "Hilda Extra Bold", format: "extraBold", weight: "900"},
        ];
        // register custom toolbar button
        common.registerMenuButton(editor, "fontWeightSelect", "Font weights", fontsSettings);

        // register variant custom font weight formats
        common.registerFontWeightFormats(editor, fontsSettings);

        return {
            getMetadata: function () {
                return {
                    name: "Custom font-weight toolbar button",
                };
            }
        };
    });
});
