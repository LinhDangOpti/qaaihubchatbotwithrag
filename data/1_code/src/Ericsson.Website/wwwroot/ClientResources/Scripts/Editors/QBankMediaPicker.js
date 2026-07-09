define([
    "dojo/_base/declare",
    "epi/dependency",
    "qbank/Editors/QBankMediaPicker"
],
    function (
        declare,
        dependency,
        defaultQBankPicker
    ) {
        var mediaStore = null;

        return declare("ericsson/Editors/QBankMediaPicker", [defaultQBankPicker], {
            _qbankExtraInformation: null,
            _qBankExtraInformationClass: 'qbank-extra-information',
            postCreate: function () {
                this.inherited(arguments);

                if (mediaStore == null) {
                    //Register the media store
                    var registry = dependency.resolve("epi.storeregistry");
                    mediaStore = registry.get("qbankPicker.qbankmediastore");
                }

            },

            isValid: function () {
                if (!this.required) {
                    return true;
                }
                if (this.value === "0" || !this.value) {
                    return false;
                }
                return true;
            },

            onChange: function (value) {
                console.log('re validate value ', value);
                this.validate(true)
                this._renderQBankExtraInformation(value)

            },
            _renderQBankExtraInformation: async function (contentId) {
                try {
                    if (!this._isValidContentId(contentId)) {
                        console.debug('content id is empty');
                        this._setQbankExtraInformation(null);
                        return;
                    }
                    const qbankExtraInformation = await this._getQbankExtraInformationApi(contentId);
                    this._setQbankExtraInformation(qbankExtraInformation);
                } catch (error) {
                    console.error(error);
                }
            },
            _getQbankExtraInformationApi: async function (contentId) {
                try {
                    const response = await fetch(`/editor-gui/qbanks/${contentId}`);
                    if (!response.ok) {
                        const errorDetail = (await response.json()).errorMessage ?? `[${response.status}] ${response.statusText}`;
                        throw new Error(errorDetail);
                    }
                    const json = await response.json();
                    if (!json.isSuccess) {
                        throw new Error(`Failed to fetch: ${json.errorMessage}`);
                    }
                    return json.data;
                } catch (error) {
                    console.error(error);
                    return undefined;
                }
            },
            _setQbankExtraInformation: function (data) {
                this._qbankExtraInformation = data;
                this._renderQBankExtraInformationView(data);
            },
            _renderQBankExtraInformationView: function (qbankExtraInformation) {
                this._getExtraInformationView().remove();
                if (!qbankExtraInformation) {
                    console.debug('delete trigger, remove extra view');
                    return;
                }
                const mediaId = qbankExtraInformation.mediaId;
                const hasAiTags = qbankExtraInformation.hasAiTags;
                const watermarkIconUrl = qbankExtraInformation.watermarkIconUrl || '/ClientResources/Images/icons/Ericsson_AI_watermark.svg'
                const qBankIdElement = `
                    <div class='epi-form-container__additional-information ${this._qBankExtraInformationClass}'>
                        <span id="${mediaId}" class="epi-form-container__additional-information">QBank Id: ${mediaId}</span>
                        ${hasAiTags ? `<span class="ai-marker"><img height="20" src="${watermarkIconUrl}"></span>` : ''}
                    </div>
                    `;
                $(qBankIdElement).insertBefore($(this.domNode).find('.epiPicker'))
            },
            _getExtraInformationView: function () {
                return $(this.domNode).find(`.${this._qBankExtraInformationClass}`);
            },
            _isNumber: function (value) {

                if (typeof value === 'number') return true;

                return !isNaN(value) && value.trim() !== '';
            },
            _isValidContentId: function (contentId) {
                return this._isNumber(contentId) && contentId != "0"
            }
        });
    });