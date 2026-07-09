define([
    "dojo/_base/declare",
    "dijit/_WidgetBase",
    "dijit/_TemplatedMixin"
], function (
    declare,
    _WidgetBase,
    _TemplatedMixin
) {
    return declare("ericssonwidgets.kaltura.kaltura",
        [_WidgetBase, _TemplatedMixin], {
            templateString: '<iframe src="/kalturauploadfile/index" frameBorder="0" width="100%" height="290" />'
        });
});