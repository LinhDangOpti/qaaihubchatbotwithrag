define([
    "dojo/_base/declare",
    "dojo/topic",
    "epi-cms/contentediting/editors/CollectionEditor",
    "dijit/DialogUnderlay",
    "epi/shell/MetadataTransformer",
    "dijit/Dialog",

], function (
    declare,
    topic,
    EditorCollection,
    DialogUnderlay,
    MetadataTransformer,
    Dialog
) {

    return declare([EditorCollection], {
        baseCustomClass: 'custom-dialog-drag',
        childDialogCount: 0,
        underlay: null,
        postCreate: function () {
            this.inherited(arguments);

            this.own(topic.subscribe("/epi/shell/context/request", () => this._resetDialog()));
            this._settingUpUnderlay();
        },
        _settingUpUnderlay: function () {
            this.dialogParams = this.dialogParams || {};
            const baseCustomClass = this.baseCustomClass;
            const newClassParams = `${(this.dialogParams.class || '')} ${baseCustomClass}`
            this.dialogParams = { ...this.dialogParams, class: newClassParams };

        },
        _updateUnderlayDialogLayout: function (isUsingDefault = true) {
            this.underlay = DialogUnderlay?._singleton || new DialogUnderlay(this.dialogParams);
            if (!this.underlay || !this.underlay.domNode) {
                return;
            }
            if (this.underlay.isUsingDefault == isUsingDefault) {
                return;
            }
            this.underlay.isUsingDefault = isUsingDefault;

            const cardContainer = document.querySelector('.epi-cardContainer');
            if (!cardContainer) {
                return;
            }
            if (!this.oldCardContainerZIndex) {
                this.oldCardContainerZIndex = cardContainer.style['z-index'];
            }
            if (isUsingDefault) {
                cardContainer.style['z-index'] = this.oldCardContainerZIndex;
                document.body.appendChild(this.underlay.domNode);
            } else {
                cardContainer.style['z-index'] = "0";
                cardContainer.appendChild(this.underlay.domNode);
            }
        },
        _onShow: function (isChildren) {
            if (isChildren) {
                this.childDialogCount++;
                this._updateUnderlayDialogLayout();
            } else {
                this._updateUnderlayDialogLayout(false);
            }
        },
        _onHide: function (isChildren) {
            if (isChildren) {
                this.childDialogCount--;
            }
            if (!isChildren) {
                this._resetDialog();
            } else if (this.childDialogCount == 0) {
                this._updateUnderlayDialogLayout(false);
            }

        },
        _resetDialog: function () {
            if (Dialog.prototype.isUsingCustomDiaglogFunction) {
                this._updateUnderlayDialogLayout();
                Dialog.prototype.hide = Dialog.prototype.originalHide;
                Dialog.prototype.show = Dialog.prototype.originalShow;
                if (this.underlay) {
                    this.underlay.isUsingDefault = true;
                }
                // release to inject
                Dialog.prototype.isUsingCustomDiaglogFunction = false;
                console.warn('reset dialog drag and drop')
            }
        },
        _shouldResetDialog: function () {
            return Dialog.prototype.isUsingCustomDiaglogFunction;
        },
        _setupItemEditor: function () {
            this.inherited(arguments);
            this._setupEditorForm();
            this._injectCustomFunctionToDiaglog();
        },
        _injectCustomFunctionToDiaglog: function () {
            const baseCustomClass = this.baseCustomClass;
            if (Dialog.prototype.isUsingCustomDiaglogFunction) {
                return;
            }
            // flag here to prevent other custom inject more code
            Dialog.prototype.isUsingCustomDiaglogFunction = true;
            Dialog.prototype.originalShow = Dialog.prototype.show;
            var _onShow = this._onShow.bind(this);
            Dialog.prototype.show = function () {
                console.warn('using custom show dialog drag and drop')
                var showValue = Dialog.prototype.originalShow.apply(this, arguments)
                _onShow(!this.class.includes(baseCustomClass))
                return showValue;

            }

            var _onHide = this._onHide.bind(this);
            Dialog.prototype.originalHide = Dialog.prototype.hide;
            Dialog.prototype.hide = function () {
                console.warn('using custom hide dialog drag and drop')
                var hideValue = Dialog.prototype.originalHide.apply(this, arguments)
                _onHide(!this.class.includes(baseCustomClass))
                return hideValue;
            }
        },
        _setupEditorForm: function () {
            var descriptionString = this.metadata.additionalValues['customDescription'];
            if (!this._itemEditor || !descriptionString) {
                return;
            }

            var additionDescription = JSON.parse(descriptionString);
            var formEditorStartup = this._itemEditor.startup;
            this._itemEditor.startup = function () {
                this.metadataTransformer = this.metadataTransformer || new MetadataTransformer();
                this.metadataTransformer._setTranslatedLabelAndTooltip = function () {
                    console.warn('inject custom set description for property list dialog');
                    if (arguments) {
                        var settings = arguments[0];
                        if (settings) {
                            var tooltip = additionDescription[settings.name];
                            settings.tooltip = tooltip || '';
                        }
                    }
                }
                formEditorStartup.apply(this, arguments);
            }
        },
    })
})