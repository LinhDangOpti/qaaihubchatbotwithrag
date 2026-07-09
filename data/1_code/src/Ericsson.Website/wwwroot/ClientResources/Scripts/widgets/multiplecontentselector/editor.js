require({
    cache: {
        'url:ericssonwidgets/multiplecontentselector/template.html': "﻿<div class=\"dijitReset dijitInputField dijitInputContainer dijitInline epi-resourceInputContainer epi-categorySelector\" id=\"widget_${id}\">\r\n    <div data-dojo-attach-point=\"categoriesGroupContainer\" class=\"dijit dijitReset dijitInline dijitInlineTable dijitLeft dijitTextBox displayNode epi-categoriesGroup\">\r\n    </div> \r\n    <div data-dojo-type=\"dijit/form/Button\" data-dojo-attach-event=\"onClick: _onButtonClick\" data-dojo-attach-point=\"button\" title=\"Add tag\" class=\"epi-categoriesSelectorButton\" data-dojo-props=\"label:'+'\"></div>\r\n</div>"
    }
});
﻿define([
    "dojo/_base/array",
    "dojo/_base/declare",
    "dojo/_base/lang",
    "dojo/promise/all",
    "dojo/dom-attr",
    "dojo/dom-class",
    "dojo/dom-construct",
    "dojo/dom-style",
    "dojo/query",

    "dijit/_TemplatedMixin",
    "dijit/_Widget",
    "dijit/_WidgetsInTemplateMixin",
    "dijit/form/Button",
    "dijit/Tooltip",

    "epi-cms/widget/_HasChildDialogMixin",
    "epi-cms/widget/ContentSelectorDialog",
    "epi/shell/widget/_ValueRequiredMixin",
    "epi/dependency",
    "epi/epi",
    "epi/shell/widget/dialog/Dialog",

    "dojo/text!./template.html",
    "dojo/i18n!./nls/Labels"
],

    function (
        array,
        declare,
        lang,
        all,
        domAttr,
        domClass,
        domConstruct,
        domStyle,
        query,

        _TemplatedMixin,
        _Widget,
        _WidgetsInTemplateMixin,
        Button,
        Tooltip,

        _HasChildDialogMixin,
        ContentSelectorDialog,
        _ValueRequiredMixin,
        dependency,
        epi,
        Dialog,

        template,
        res) {

        return declare("ericssonwidgets.MultipleContentSelector.editor", [_Widget, _TemplatedMixin, _WidgetsInTemplateMixin, _HasChildDialogMixin, _ValueRequiredMixin], {
            // tags:
            //      internal

            templateString: template,

            localization: res,
            //this widget wants a value that is an array
            multiple: true,

            value: null,

            _store: null,

            _selectedContents: null,

            onChange: function (value) {
                // summary:
                //    Fired when value is changed.
                //
                // value:
                //    The value
                // tags:
                //    public, callback
            },

            postMixInProperties: function () {
                // summary:
                //      Initialize properties
                // tags:
                //      protected

                this.inherited(arguments);

                if (!this._store) {
                    var registry = dependency.resolve("epi.storeregistry");
                    this._store = registry.get("epi.cms.content.light");
                }
            },

            destroy: function () {
                this.inherited(arguments);

                if (this._updateDisplayPromise) {
                    this._updateDisplayPromise.cancel();
                    this._updateDisplayPromise = null;
                }
            },

            _setValueAttr: function (value) {
                //summary:
                //    Value's setter.
                //
                // value: array of categories.
                //    Value to be set.
                //
                // tags:
                //    protected

                if (!lang.isArray(value)) {
                    value = [value];
                }
                var filteredValue = array.filter(value, function (v) {
                    return !!v;
                });

                this._selectedContents = filteredValue;
                
                if (filteredValue.length > 0) {
                    this._set("value", filteredValue);
                } else {
                    this._set("value", null);
                }

                this._started && this.validate();

                this.onChange(filteredValue);
                this._updateDisplayNode();
            },

            _getValueAttr: function () {
                //summary:
                //    Value's getter
                // tags:
                //    protected
                return this._selectedContents;
            },

            _setReadOnlyAttr: function (value) {
                this._set("readOnly", value);

                domStyle.set(this.button.domNode, "display", value ? "none" : "");
                domClass.toggle(this.domNode, "dijitReadOnly", value);
            },

            focus: function () {
                this.button.focus();
            },

            _createContentButton: function (content) {
                //summary:
                //    create content button.
                //
                // 

                //
                //
                // tags:
                //    private


                //
                // TODO: create a widget for item with a template instead of creating dom nodes
                //

                //don't add a button if it's already added.
                if (query("div[data-epi-category-id=" + content.contentLink + "]", this.categoriesGroupContainer).length !== 0) {
                    return;
                }

                var containerDiv = domConstruct.create("div", { "class": "dijitReset dijitLeft dijitInputField dijitInputContainer epi-categoryButton" });
                var buttonWrapperDiv = domConstruct.create("div", { "class": "dijitInline epi-resourceName", "title": content.name });
                var contentNameDiv = domConstruct.create("div", { "class": "dojoxEllipsis", innerHTML: content.name });
                domConstruct.place(contentNameDiv, buttonWrapperDiv);

                domConstruct.place(buttonWrapperDiv, containerDiv);

                var removeButtonDiv = domConstruct.create("div", { "class": "epi-removeButton", innerHTML: "&nbsp;" });
                domAttr.set(removeButtonDiv, "data-epi-category-id", content.contentLink);
                var eventName = removeButtonDiv.onClick ? "onClick" : "onclick";

                if (!this.readOnly) {
                    this.connect(removeButtonDiv, eventName, lang.hitch(this, this._onRemoveClick));
                    domConstruct.place(removeButtonDiv, buttonWrapperDiv);
                } else {
                    domConstruct.place(domConstruct.create("span", { innerHTML: "&nbsp;" }), buttonWrapperDiv);
                }

                domConstruct.place(containerDiv, this.categoriesGroupContainer);
            },

            _getContentData: function (contentLink) {
                //summary:
                //    Loads the content data from the store
                // tags:
                //    private

                if (!contentLink) {
                    return null;
                }
                return this._store.get(contentLink);
            },

            _updateDisplayNode: function () {
                //summary:
                //    update content group.
                //
                // tags:
                //    private

                this.categoriesGroupContainer.innerHTML = "";

                if (!this._selectedContents || this._selectedContents.length === 0) {
                    return;
                }

                var dfdList = [];
                this._selectedContents.forEach(function (content) {
                    dfdList.push(this._getContentData(content.contentLink));
                }, this);


                this._updateDisplayPromise = all(dfdList).then(lang.hitch(this, function (contents) {

                    // Clear the pointer to the promise since it is resolved.
                    this._updateDisplayPromise = null;

                    contents.forEach(function (content) {
                        if (content) {
                            this._createContentButton(content);
                        } else {
                            var contentIndex = this._categories.indexOf(content.contentLink);
                            if (contentIndex !== -1) {
                                this._selectedContents.splice(contentIndex, 1);
                            }
                        }
                    }, this);

                }));
            },

            _onRemoveClick: function (arg) {
                //summary:
                //    handles remove click event.
                //
                // arg: event argument .
                //
                // tags:
                //    private

                if (!this._selectedContents) {
                    return;
                }

                var contentId = domAttr.get(arg.target, "data-epi-category-id");
                var remainingContents = this._selectedContents.reduce(function (reducedArray, item) {
                    if (item.contentLink !== contentId) {
                        reducedArray.push(item);
                    }
                    return reducedArray;
                }, []);

                this.set("value", remainingContents);
            },

            _onShow: function () {
                //summary:
                //    Handle onShow dialog event.
                // tags:
                //    private
                this.isShowingChildDialog = true;
                this.contentSelectorDialog._clearSelectedContent();
                this.contentSelectorDialog.onShow();
            },

            _onExecute: function () {
                //summary:
                //    Handle dialog close
                // tags:
                //    private

                var contentReferenceSelected = this.contentSelectorDialog.get("value");
                var tempArray = [];
                if (!this._selectedContents) {
                    tempArray = [{ contentLink: contentReferenceSelected }];
                    this.set("value", tempArray);
                } else {
                    if (!this._selectedContents.some(function (r) { return r.contentLink === contentReferenceSelected; })) {
                        this._selectedContents.push({ contentLink: contentReferenceSelected });
                    }
                    /* if (!this._selectedContents.some(r => r.contentLink === contentReferenceSelected))
                        this._selectedContents.push({ contentLink: contentReferenceSelected }); */
                }

                this.set("value", this._selectedContents);
            },

            _onDialogHide: function () {
                //summary:
                //    Handle dialog close
                // tags:
                //    private
                this.focus();
                this.isShowingChildDialog = false;
            },

            _createDialog: function () {
                // summary:
                //		Create page tree dialog
                // tags:
                //    protected

                this.contentSelectorDialog = new ContentSelectorDialog({
                    canSelectOwnerContent: this.canSelectOwnerContent,
                    showButtons: false,
                    roots: this.roots,
                    allowedTypes: this.allowedTypes,
                    restrictedTypes: this.restrictedTypes,
                    showAllLanguages: this.showAllLanguages,
                    showSearchBox: this.showSearchBox,
                    searchArea: this.searchArea
                });

                this.dialog = new Dialog({
                    title: this.localization.dialogTitle,
                    content: this.contentSelectorDialog,
                    dialogClass: "epi-dialog-portrait"
                });

                this.connect(this.dialog, "onExecute", "_onExecute");
                this.connect(this.dialog, "onShow", "_onShow");
                this.connect(this.dialog, "onHide", "_onDialogHide");

                this.dialog.startup();
            },

            _onButtonClick: function () {
                //summary:
                //    Handle add button click
                // tags:
                //    private

                if (!this.dialog) {
                    this._createDialog();
                }

                this.dialog.show(true);
            }
        });
    });
