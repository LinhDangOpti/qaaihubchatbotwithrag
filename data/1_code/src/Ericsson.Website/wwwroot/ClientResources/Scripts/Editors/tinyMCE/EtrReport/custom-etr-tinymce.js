define([
    "dojo/_base/declare",
    "epi-addon-tinymce/Editor"
], function (
    declare,
    Editor
) {

    return declare([Editor], {
        _onChange: function (val) {
            arguments[0] = val
                ?.replace(/<p>.*?\[\/(full|right|left)\].*?<\/p>?/g, '</div>')
                ?.replace(/<p>.*?\[(full|right|left)\].*?<\/p>/g, '<div class="etr-block-inner etr-block-$1">')
                ?.replace(/<p>.*?\[(full|right|left)\]\s*\[\/(full|right|left)\].*?<\/p>/g, '')
            this.inherited(arguments);
        }
    });
});
