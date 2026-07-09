define([
    // Dojo
    "dojo/_base/declare",

    // Dijit
    "dijit/form/ValidationTextBox",
    "dijit/form/ComboBoxMixin",

    // EPi
    "epi/shell/store/JsonRest"
],
    function (
        // Dojo
        declare,

        // Dijit
        ValidationTextBox,
        ComboBoxMixin,

        // EPi
        JsonRest
    ) {
        return declare("ericsson.editors.EditableSelectEditor", [ValidationTextBox, ComboBoxMixin], {
            // summary: a enterable selection editor, credit from the epi/shell/form/SuggestionSelectionEditor.js with not autoComplete
            // tags:
            //      public

            autoComplete: false,

            postMixInProperties: function () {
                var store = new JsonRest({
                    target: this.storeurl
                });
                this.set("store", store);

                this.inherited(arguments);
            },
            _setValueAttr: function () {
                if (arguments && arguments.length > 0) {
                    let value = arguments[0];
                    if (value) {
                        const trimValue = value.trim();
                        arguments[0] = trimValue;
                    }
                   
                }
                this.inherited(arguments)
            }
        });
    });