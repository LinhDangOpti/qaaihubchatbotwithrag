define([
    "dojo/_base/declare",
    "dijit/_WidgetBase",
    "dijit/_TemplatedMixin",
    "epi/shell/_ContextMixin",
    "dojo/topic",
    "ericssonwidgets/metadata/metadata-handler",
    "ericssonwidgets/metadata/metadata-common-helper",
], function (
    declare,
    _WidgetBase,
    _TemplatedMixin,
    _ContextMixin,
    topic,
    MetadataHandler,
    MetaHelperSingleton

) {
    return declare("", [_WidgetBase, _TemplatedMixin, _ContextMixin], {
        oldContext: null,
        _standby: null,
        _document: null,
        metadataHandler: null,

        startup: function () {
            this.inherited(arguments);
            this.initialize();
        },
        postCreate: function () {
            this.inherited(arguments);
            this.metadataHandler = new MetadataHandler();
        },
        initialize: function () {

            topic.subscribe("/epi/cms/content/statuschange/", this._onContentChangeStatus.bind(this));
            this._initFisrtContentData().then((ctx) => {
                this._initCurrentView(ctx);
            });

        },
        _initCurrentView: function (ctx) {
            this.metadataIframe.onload = (e) => {
                this._document = this.metadataIframe.contentWindow.document;
                if (this._document && this._document.readyState === 'complete') {
                    console.warn('on load metadata iframe');
                    if (this.metadataIframe.contentWindow.wordCloud?.isConfigMode) {
                        console.warn('In config mode')
                        return;
                    }
                    setTimeout(() => {
                        this._initializeDependencies(this._document, this.metadataIframe.contentWindow, ctx);

                    }, 500);

                }
            }
            const addonUrl = `/metagenerator/index?contentLink=${ctx.id}`;
            this.metadataIframe.src = addonUrl;
            //: `/metadataConfiguration/Index?returnUrl=${addonUrl}`;

        },
        _initializeDependencies: function (document, window, context) {
            this._createSingletonHelper(document, window, context);
            this.metadataHandler.initialize(document, window);
        },
        _createSingletonHelper: function (document, window) {
            // create singleton MetaHelper
            const singletonHelper = new MetaHelperSingleton();
            singletonHelper.createSingletonInstance(this.spinnerArea, document, window);
            MetaHelperSingleton.prototype.getInstance = () => {
                return singletonHelper;
            }
        },
        _initFisrtContentData: function () {
            const ctxObject = new _ContextMixin();
            const ctx = ctxObject._currentContext;
            this.oldContext = ctx;
            return new Promise(resolve => {
                resolve(ctx);
            })
        },
        _onContentChangeStatus: function (status, contentIdentity) {
            if (status == 3 && this.oldContext && this.oldContext.capabilities.isBlock) {
                this.metadataIframe.contentWindow.location.reload();
            }
        },
        contextChanged: function (context, caller) {
            this.inherited(arguments);
            if (!this._compareContent(this.oldContext, context)) {
                this.oldContext = context;
                this.metadataIframe.src = `/metagenerator/index?contentLink=${this.oldContext.id}`;

            }
        },
        _getContentLinkWithoutVersion: function (content) {
            return (content && content.id) ? content.id.split('_')[0] : '';
        },
        _compareContent: function (oldCtx, newCtx) {
            return this._getContentLinkWithoutVersion(oldCtx) == this._getContentLinkWithoutVersion(newCtx);
        },
        templateString: `<div data-dojo-attach-point="spinnerArea"> 
                                    <iframe data-dojo-attach-point="metadataIframe" frameBorder="0" width="100%" height="100%" />
                                 </div>`,
    });

});
