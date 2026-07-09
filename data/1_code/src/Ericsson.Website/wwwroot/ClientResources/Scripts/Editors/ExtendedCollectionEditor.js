define([
    "dojo/_base/declare",
    "dojo/_base/lang",
    "epi-cms/contentediting/editors/CollectionEditor",
    "ericsson/editors/extendedFormatters"
],
function (
    declare,
    lang,
    CollectionEditor,
    extendedFormatters
) {
    return declare([CollectionEditor], {
        _getGridDefinition: function () {
            var result = this.inherited(arguments);

            for (var i = 0; i < this.mappedImages.length; i++) {
                extendedFormatters.setImageMapping(this.mappedImages[i].id, this.mappedImages[i].imageUrl);
            }
            result.image.formatter = extendedFormatters.imageFormatter;
            return result;
        },

        onExecuteDialog: function () {
            var item = this._itemEditor.get("value");
            var resolveImageMapping = extendedFormatters.resolveImageMapping(item.image);

            resolveImageMapping.then(lang.hitch(this, function () {
                if (this._editingItemIndex !== undefined) {
                    this.model.saveItem(item, this._editingItemIndex);
                } else {
                    this.model.addItem(item);
                }
            }));
        }
    });
});
