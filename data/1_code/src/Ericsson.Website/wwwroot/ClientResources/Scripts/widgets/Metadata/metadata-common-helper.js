define("", [
    "dojo/_base/declare",
    "dijit/_WidgetBase",
    "dijit/_TemplatedMixin",
    "epi/shell/_ContextMixin",
    "dojo/topic",
    "dojox/widget/Standby",
    "epi/shell/DialogService",
    "epi/shell/widget/dialog/Alert",
    "ericssonwidgets/metadata/metadata-view-helper"
], function (
    declare,
    _WidgetBase,
    _TemplatedMixin,
    _ContextMixin,
    topic,
    Standby,
    DialogService,
    Alert,
    ViewHelper
) {
    return declare("", [_ContextMixin, ViewHelper], {
        spinnerArea: null,
        _standby: null,
        getInstance: function () {
            return null;
        },
        createSingletonInstance: function (area, document, window) {
            this._document = document;
            this._window = window;
            this.spinnerArea = area;
            this.settings = this._window?.wordCloud;
            this._settingupSpinner();
            this.initializeViewHelper(document, window);
        },
        contextChanged: function (ctx, caller) {
            this.inherited(arguments);
            this.context = ctx;
            this._document.dispatchEvent(new Event("ContextChanged", { detail: { context: ctx } }));
        },

        _toggleSpinner: function (isShow = true, delay = 200, timeout = 10000) {
            if (this._standby) {
                if (isShow && this._standby.isVisible()) {
                    return;
                }
                const handler =
                    isShow ? this._standby.show.bind(this._standby) : this._standby.hide.bind(this._standby);
                this._delayTime(handler, delay);
            }
        },
        _wrapFunctionWithSpinnerTime: async function (promiseFunc = Promise.resolve(), showTime = 300, timeout = 10000) {
            try {
                this._toggleSpinner(true, 0, timeout);
                if (typeof promiseFunc == "function") {
                    await promiseFunc();
                } else {
                    await promiseFunc;
                }
            } catch (error) {
                console.error(error)
            }

            this._toggleSpinner(false, showTime)
        },
        _delayTime: function (functionHandler, time) {
            setTimeout(() => {
                functionHandler();
            },
                time);
        },
        _settingupSpinner: function () {
            if (!this._standby) {
                this._standby = new Standby({
                    target: this.spinnerArea,
                    color: "#fff",
                    text: "<div class=\"oui-spinner oui-spinner--small\"></div>",
                    centerIndicator: "text"
                }).placeAt(this.spinnerArea);
                this._standby.startup();
            }
        },
        isCurrentContent: function (detailArea) {
            return detailArea && detailArea.classList.contains('current-content');
        },
        formatData: function (data) {
            if (data) {

                const listDuplicateChar = [
                    { char: '  ', replaceChar: ' ' },
                    { char: '\n ', replaceChar: '\n' },
                    { char: '\n', replaceChar: '.' },
                    { char: '..', replaceChar: '.' },
                    { char: ',,', replaceChar: ',' },
                ];
                for (const specChar of listDuplicateChar) {
                    while (data.includes(specChar.char)) {
                        data = data.replaceAll(specChar.char, specChar.replaceChar);
                    }
                }
                data = data.replaceAll(',', ' , ').replaceAll('.', ' . ');
                return data;
            }
            return null;
        },
        removeSelector: function (body, selectors) {
            if (!body || !selectors) {
                return body;
            }
            for (let selector of selectors) {
                body.querySelectorAll(selector).forEach(r => {
                    r.outerHTML = '';
                });
            }

            return body;
        },
        _getUrl(element, isPublished = false) {

            const url = this._getDetailArea(element).getAttribute(isPublished ? "publicUrl" : "editablePreviewUrl");
            return url;
        },

        _onShowMessage: async function (message) {
            return new Promise(r => {
                var dialog = new Alert({ description: message });
                dialog.domNode.style.width = 'auto';
                dialog.domNode.style.height = 'auto';
                dialog.domNode.style['min-width'] = '450px';
                // dialog.domNode.style['min-height'] = '450px';
                dialog.on("action", () => { r() });
                dialog.show();
            })


        },
        _convertDatetimeToRequest: function (datetime = new Date()) {

            return `${datetime.getMonth()}/${datetime.getDate()}/${datetime.getFullYear()} ${datetime.getHours()}:${datetime.getMinutes()}:${datetime.getSeconds()}`
        },
        _add0ToDatetimeNumber: function (datetimeNumber) {
            if (datetimeNumber < 10) {
                return `0${datetimeNumber}`;
            }
            return datetimeNumber;
        },
        _populateModifiedRequestData: function (modifiedItems) {
            return { modifiedItems, modifiedDate: new Date().toJSON() };
        },
        _getOrCreateCurrentContext: function () {

            if (!this.context) {
                const ctxObject = new _ContextMixin();
                const ctx = ctxObject._currentContext;
                this.context = ctx;
            }
            return this.context;
        },
        _isCurrentContentLinkOfContext: function (contentIdentify) {
            const currentContentIdentify = this._getCurrentContentIdentify();
            return contentIdentify == currentContentIdentify;
        },
        _shouldReloadCurrentContext: function (contentIdentify) {
            if (this._isCurrentContentLinkOfContext(contentIdentify)) {
                this._reloadCurrentContext();
                return true;
            }
        },
        _reloadCurrentContext: function () {
            const context = this._getOrCreateCurrentContext();
            setTimeout(() => {
                topic.publish("/epi/shell/context/request",
                    { uri: context.requestedUri },
                    {
                        sender: this,
                        typeIdentifiers: this.typeIdentifiers,
                        hideLoader: true
                    });
            }, 500);

        },
        _getAllCheckedItem: function () {
            const allCheckedItems = [];

            this._document.querySelectorAll("input[name='update-checkbox']:checked").forEach(input => {
                allCheckedItems.push(this._getDetailArea(input));
            })
            return allCheckedItems;
        },
        _getDetailArea: function (element) {
            return element.closest('.detail-page');
        },
        _refreshWidgetPage: function (time = 0) {
            this._wrapFunctionWithSpinnerTime(
                async () => {
                    await new Promise(resolve => {
                        setTimeout(() => {
                            resolve();
                            const contentId = this._getCurrentContentId();
                            this._window.location.href = `/metagenerator/index?contentLink=${contentId}&date=${this._window.wordCloud.modifiedDate}`;
                        },
                            time);
                    });
                }, time);
        },
        _getCurrentContentIdentify: function () {
            const currentContext = this._getOrCreateCurrentContext();
            const identify = `${this._getCurrentContentId(true)}_${currentContext?.language}`
            return identify;
        },
        _getCurrentContentId: function (withWorkId = true) {
            const currentContext = this._getOrCreateCurrentContext();
            if (withWorkId) {
                return currentContext?.id;
            }
            return this._getIdWithoutWorkId(currentContext?.id);
        },
        _getIdWithoutWorkId: function (id) {
            return id?.split('_')?.at(0);
        },
        _getItemViewFromIdentify: function (identify) {
            return this._document.querySelector(`.detail-page[data-contentidentify='${identify}']`);
        },
        _getIdentifyFromView: function (detailArea) {
            return detailArea.dataset["contentidentify"];
        },
        _separateWordCloud: function (apiResponse) {
            const result = [];
            const wordcloudList = apiResponse?.np_chunks?.at(0)?.split(",")?.map(m => m.trim());
            if (!wordcloudList) {
                return result;
            }
            wordcloudList.forEach(wordData => {
                const wordSplit = wordData.split(":").at(0);
                const wordCount = wordData.split(":").at(1) ?? 0;
                result.push({ word: wordSplit, count: wordCount });
            })
            return result;
        }
    })
})