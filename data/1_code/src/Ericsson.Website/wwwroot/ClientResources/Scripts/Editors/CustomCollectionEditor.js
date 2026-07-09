define([
        "dojo/_base/array",
        "dojo/_base/declare",
        "dojo/_base/lang",
        "epi-cms/contentediting/editors/CollectionEditor"
    ],
    function (
        array,
        declare,
        lang,
        CollectionEditor,
        extendedFormaters
    ) {
        return declare([CollectionEditor],
            {
                _onToggleItemEditor: function (item, index) {
                    if (item === null && !this._isEmptyObject(this.defaultItem)) {
                        item = lang.mixin({}, this.defaultItem);    // defaultItem is from our editor descriptor metadata
                    }
                    this.inherited(arguments);  // item is part of arguments
                },
                // simple function to properly test if a JavaScript object is empty
                _isEmptyObject: function (obj) {
                    var name;
                    for (name in obj) {
                        if (obj.hasOwnProperty(name)) {
                            return false;
                        }
                    }
                    return true;
                }
            });
    }
);