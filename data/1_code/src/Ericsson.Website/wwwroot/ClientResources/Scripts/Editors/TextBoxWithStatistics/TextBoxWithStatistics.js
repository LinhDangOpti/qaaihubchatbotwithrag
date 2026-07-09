define([
    "dojo/_base/declare",
    "dojo/_base/lang",
    "dijit/_Widget",
    "dijit/_TemplatedMixin",
    "dijit/_WidgetsInTemplateMixin",
    "epi/epi",
    "epi/shell/widget/_ValueRequiredMixin",
    "dojo/when",
    "dojo/text!./template.html",
    "xstyle/css!./styles.css"
],
    function (
        declare,
        lang,
        _Widget,
        _TemplatedMixin,
        _WidgetsInTemplateMixin,
        epi,
        _ValueRequiredMixin,
        when,
        template
    ) {

        return declare([_Widget, _TemplatedMixin, _WidgetsInTemplateMixin, _ValueRequiredMixin], {
            templateString: template,

            intermediateChanges: false,

            value: null,

            segmenter: null,

            postCreate: function () {
                this.inherited(arguments);

                var _self = this;

                try {
                    this.segmenter = new Intl.Segmenter();
                } catch (e) {
                    require(["/ClientResources/Scripts/editors/TextBoxWithStatistics/intl-segmenter-polyfill.js"], function (intlSegmenter) {

                        var segmenterDef = intlSegmenter.createIntlSegmenterPolyfill().then(function (response) {
                            return new response();
                        });

                        when(segmenterDef, function (result) {

                            _self.segmenter = result;

                        });
                    });
                } 

                this.textbox.set("intermediateChanges", this.intermediateChanges);
                this.connect(this.textbox, "onChange", this._onInputChange);
                this.connect(this.textbox, "onKeyDown", this._refreshStatistics);
                this.connect(this.textbox, "onKeyUp", this._refreshStatistics);
            },

            _setValueAttr: function (value) {
                this._setValue(value, true);
            },

            _setReadOnlyAttr: function (value) {
                this._set("readOnly", value);
                this.textbox.set("readOnly", value);
            },

            _setIntermediateChangesAttr: function (value) {
                this.textbox.set("intermediateChanges", value);
                this._set("intermediateChanges", value);
            },

            _onInputChange: function (value) {
                this._setValue(value);
            },

            _setValue: function (value, updateTextBox) {
                if (this._started && epi.areEqual(this.value, value)) {
                    return;
                }
                this._set("value", value);

                if (updateTextBox) {
                    this.textbox.set("value", value);
                }
                this._refreshStatistics();

                if (this._started && this.validate()) {
                    this.onChange(value);
                }
            },

            _refreshStatistics: function () {
                var value = this.textbox.get("value");

                var _self = this;

                if (this.segmenter) {
                    this.totalCharacters.innerHTML = [...this.segmenter.segment(value)].length;
                    if (value.trim().length > 0) {
                        this.totalWords.innerHTML = value.trim().replace(/\s+/gi, ' ').split(' ').length;
                    } else {
                        this.totalWords.innerHTML = "0";
                    }
                } else {
                    require(["/ClientResources/Scripts/editors/TextBoxWithStatistics/intl-segmenter-polyfill.js"], function (intlSegmenter) {

                        var segmenterDef = intlSegmenter.createIntlSegmenterPolyfill().then(function (response) {
                            return new response();
                        });

                        when(segmenterDef, function (result) {

                            _self.totalCharacters.innerHTML = [...result.segment(value)].length;
                            if (value.trim().length > 0) {
                                _self.totalWords.innerHTML = value.trim().replace(/\s+/gi, ' ').split(' ').length;
                            } else {
                                _self.totalWords.innerHTML = "0";
                            }

                        });
                    });
                }

                //try {
                //    this.segmenter = new Intl.Segmenter();

                //    this.totalCharacters.innerHTML = [...this.segmenter.segment(value)].length;
                //    if (value.trim().length > 0) {
                //        this.totalWords.innerHTML = value.trim().replace(/\s+/gi, ' ').split(' ').length;
                //    } else {
                //        this.totalWords.innerHTML = "0";
                //    }


                //} catch (e) {
                    
                //} 


                //this.totalCharacters.innerHTML = this._visibleLength2(value);
                //if (value.trim().length > 0) {
                //    this.totalWords.innerHTML = value.trim().replace(/\s+/gi, ' ').split(' ').length;
                //} else {
                //    this.totalWords.innerHTML = "0";
                //}
            },

            _visibleLength: function (str) {
                var count = 0;
                var arr = [...str];

                for (c = 0; c < arr.length; c++) {
                    if (
                        arr[c] != '\u{200D}' &&
                        arr[c + 1] != '\u{200D}' &&
                        arr[c + 1] != '\u{fe0f}' &&
                        arr[c + 1] != '\u{20e3}'
                    ) {
                        count++;
                    }
                }
                return count;
            },

            _visibleLength2: function(str) {
                return [...this.segmenter.segment(str)].length;
            }
        });
    });