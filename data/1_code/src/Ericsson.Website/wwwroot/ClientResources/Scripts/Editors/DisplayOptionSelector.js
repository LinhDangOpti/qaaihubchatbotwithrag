// NOTE: override and use the same name of the CMS editor
define("epi-cms/widget/DisplayOptionSelector", [
    "dojo/_base/array",
    "dojo/_base/declare",
    "dojo/_base/lang",
    "dojo/when",
    "dijit/MenuSeparator",

    "epi/dependency",
    "epi/shell/DestroyableByKey",
    "epi-cms/widget/SelectorMenuBase",
    // Resouces
    "epi/i18n!epi/cms/nls/episerver.cms.contentediting.editors.contentarea.displayoptions",
    // Widgets used in template
    "epi/shell/widget/RadioMenuItem",

    "ericsson/CacheManager"
], function (
    array,
    declare,
    lang,
    when,
    MenuSeparator,

    dependency,
    DestroyableByKey,
    SelectorMenuBase,
    // Resouces
    resources,
    RadioMenuItem,

    CacheManager
) {
        return declare([SelectorMenuBase, DestroyableByKey], {
            // summary:
            //      Used for selecting display options for a block in a content area
            //
            // tags:
            //      internal

            // model: [public] epi-cms.contentediting.viewmodel.ContentBlockViewModel
            //      View model for the selector
            model: null,

            // _resources: [private] Object
            //      Resource object used in the template
            headingText: resources.title,

            _rdAutomatic: null,
            _separator: null,

            // Custom properties for custom implementation.
            _cacheManager: null,

            // Adapted from EPiServer and slightly modified.
            // Added initialization of cache manager.
            postCreate: function () {
                // summary:
                //      Create the selector template and query for display options

                this.inherited(arguments);

                this.own(this._rdAutomatic = new RadioMenuItem({ label: resources.automatic, value: "" }));
                this.addChild(this._rdAutomatic);
                this.own(this._rdAutomatic.on("change", lang.hitch(this, this._restoreDefault)));

                this.own(this._separator = new MenuSeparator({ baseClass: "epi-menuSeparator" }));
                this.addChild(this._separator);

                this._cacheManager = this._getCacheManager();
            },

            destroy: function () {
                this._removeMenuItems();

                this.inherited(arguments);
            },

            // Adapted from EPiServer. No modifications.
            _restoreDefault: function () {
                this.model.modify(function () {
                    this.model.set("displayOption", null);
                }, this);
            },

            // Adapted from EPiServer. No modifications.
            _setModelAttr: function (model) {
                this._set("model", model);

                this._setup();
            },

            // Adapted from EPiServer. No modifications.
            _setDisplayOptionsAttr: function (displayOptions) {
                this._set("displayOptions", displayOptions);

                this._setup();
            },

            // Adapted from EPiServer and modified.
            // Called on load and when a display option is selected.
            _setup: function () {
                if (!this.model || !this.displayOptions) {
                    return;
                }

                // Destroy the old menu items
                this._removeMenuItems();

                var selectedDisplayOption = this.model.get("displayOption");
                this._setSupportedDisplayOptions(selectedDisplayOption);
            },

            // Custom method. Called in _setup method. Calls the rest store to
            // get supported display options. The result is cached.
            _setSupportedDisplayOptions: function (selectedDisplayOption) {
                var cacheKey = this._getCacheKey();
                var supportedDisplayOptions = this._cacheManager.load(cacheKey);

                if (supportedDisplayOptions) {
                    this._setMenuItems(supportedDisplayOptions, selectedDisplayOption);
                    return;
                }

                var storeRegistry = dependency.resolve("epi.storeregistry");
                var store = storeRegistry.get("supporteddisplayoptions");

                when(store.get(this.model.typeIdentifier), lang.hitch(this, function (respondedOptions) {
                    supportedDisplayOptions = array.filter(this.displayOptions, function (displayOption) {
                        return array.indexOf(respondedOptions, displayOption.id) > -1;
                    });

                    // Add to cache
                    this._cacheManager.add(this._getCacheKey(), supportedDisplayOptions);

                    this._setMenuItems(supportedDisplayOptions, selectedDisplayOption);
                }), lang.hitch(this, function (err) {
                    // An error occured. Fallback to unfiltered/standard display options
                    this._setMenuItems(this.displayOptions, selectedDisplayOption);
                }));
            },

            // Extracted from the original _setup method.
            _setMenuItems: function (displayOptions, selectedDisplayOption) {
                array.forEach(displayOptions, function (displayOption) {
                    var item = new RadioMenuItem({
                        label: displayOption.name,
                        iconClass: displayOption.iconClass,
                        displayOptionId: displayOption.id,
                        checked: selectedDisplayOption === displayOption.id,
                        title: displayOption.description
                    });

                    this.ownByKey("items", item.watch("checked", lang.hitch(this, function (property, oldValue, newValue) {
                        if (!newValue) {
                            return;
                        }
                        //Modify the model
                        this.model.modify(function () {
                            this.model.set("displayOption", displayOption.id);
                        }, this);
                    })));

                    this.addChild(item);
                }, this);

                this._rdAutomatic.set("checked", !selectedDisplayOption);
            },

            // Adapted from EPiServer. No modifications.
            _removeMenuItems: function () {
                var items = this.getChildren();
                this.destroyByKey("items");
                items.forEach(function (item) {
                    if (item === this._rdAutomatic || item === this._separator) {
                        return;
                    }
                    this.removeChild(item);
                    item.destroy();
                }, this);
            },

            // Custom method. Gets the global cache manager.
            _getCacheManager: function () {
                window.supportedDisplayOptionsCache = window.supportedDisplayOptionsCache || new CacheManager();
                return window.supportedDisplayOptionsCache;
            },

            // Custom method. Gets the supported display options cache key for each content type.
            _getCacheKey: function () {
                return "supportedDisplayOptions-" + this.model.typeIdentifier;
            }
        });
    });