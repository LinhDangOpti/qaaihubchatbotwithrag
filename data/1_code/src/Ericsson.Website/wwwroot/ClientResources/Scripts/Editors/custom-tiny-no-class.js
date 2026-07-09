define([
    "dojo/_base/declare",
    "epi-addon-tinymce/Editor"
], function (
    declare,
    Editor
) {

    return declare([Editor], {
        beforeCheckClassVal: null,
        _onChange: function () {
            if(this.editor?.isDirty()){
                arguments[0] = this._clearClass();    
            }
            
            this.inherited(arguments);
        },
        _clearClass: function () {
            for (let node of this.editor.iframeElement.contentWindow.document.body.querySelectorAll('*')) {
                node.removeAttribute('class');
                node.removeAttribute('style');
            }
            return this.editor.getContent();
        }
    });
});
