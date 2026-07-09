define([
    "dojo/_base/array",
    "dojo/_base/declare",
    "dojo/_base/lang",
    "dojo/DeferredList",
    "epi-cms/contentediting/editors/CollectionEditor",
    "ericsson/editors/FriendlyUrlFormatters"
],
    function (
        array,
        declare,
        lang,
        DeferredList,
        CollectionEditor,
        urlFormatters
    ) {
        return declare([CollectionEditor], {
            _getGridDefinition: function () {
                var result = this.inherited(arguments);

                urlFormatters.setUrlMappings(this.urlMappings);
                result[this.urlField].formatter = urlFormatters.urlFormatter;

                return result;
            },
            onExecuteDialog: function () {
                this.inherited(arguments); // save model as usual to trigger property change event
                const item = this._itemEditor.get("value");
                const urlValue = item[this.urlField];
                if (!urlValue) {
                    return;
                }

                // The code below is to get the Content Name of internal page
                const contentUrls = [];
                if (isNaN(urlValue)) {
                    contentUrls.push(urlFormatters.getContentUrlByPermanentLink(urlValue));
                } else {
                    contentUrls.push(urlFormatters.getContentUrlByContentLink(urlValue));
                }

                const dl = new DeferredList(contentUrls);
                dl.then(lang.hitch(this,
                    function () {
                        const cloned = Object.assign({}, item);
                        if (this.nameField) {
                            cloned[this.nameField] = urlFormatters.getContentName(urlValue);
                        }

                        // when editingItemIndex is undefined, that means there's a new item added. We need to update model of that item;
                        const editingItemIndex = this._editingItemIndex === undefined ? this.model._itemModels.length - 1 : this._editingItemIndex;
                        this.model.saveItem(cloned, editingItemIndex);
                    }));
            }
        });
    });