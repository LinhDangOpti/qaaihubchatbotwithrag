tinymce.PluginManager.add("common-plugins", function (editor) {
    console.log('---------------common-plugins--------------------', editor)
    editor.on('keydown', function (e) {
        if (e.key === 'Enter') {
            e.preventDefault();
            editor.insertContent('<br>');
        }
    })
    return {
        getMetadata: function () {
            return {
                name: "Common plugins",
            };
        }
    };
});
