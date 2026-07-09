define(["dojo",
    "dojo/_base/declare",
    "epi/_Module",
    "epi/dependency",
    "epi/routes",
    "dojo/topic",
    "epi/shell/command/builder/MenuAssembler",
    "epi-cms/contentediting/command/BlockInlineEdit",
    "epi-cms/contentediting/EditingBase",
    "epi-cms/contentediting/ContentHierarchyService",
    "epi/shell/_ContextMixin", 
    "epi-cms/CMSModule",
    "ericsson/CustomDojo/custom-copy-pages-handler",
    "epi-cms/contentediting/viewmodel/CreateContentViewModel"
], function (
    dojo,
    declare,
    _Module,
    dependency,
    routes,
    topic,
    MenuAssembler,
    BlockInlineEdit,
    EditingBase,
    ContentHierarchyService,
    _ContextMixin,
    CMSModule,
    CustomCopyPageHandler,
    CreateContentViewModel
) {
    return declare("ericsson.ModuleInitializer", [_Module], {

        initialize: function () {
            window.epiLibs = {
                topic, _ContextMixin, CMSModule
            }
            window.topic = topic;
            this.inherited(arguments);
            var registry = dependency.resolve("epi.storeregistry");
            //Register the store
            registry.create("supporteddisplayoptions", this._getRestPath("supporteddisplayoptions"));
            if (BlockInlineEdit) {
                console.warn('custom ignore Quick edit mode of Menu 3 dot and tinyMCE');
                BlockInlineEdit.prototype._execute = function () {
                    if (this.model && this.model.uri) {
                        topic.publish("/epi/shell/context/request", { uri: this.model.uri }, { sender: this });
                    }
                }
                var originalMenuAddCommand = MenuAssembler.prototype._addCommand;
                MenuAssembler.prototype._addCommand = function () {
                    if (arguments) {
                        var command = arguments[0];
                        if (command?.isInstanceOf && command.isInstanceOf(BlockInlineEdit)) {
                            return;
                        }
                    }
                    originalMenuAddCommand.apply(this, arguments);
                }
            }
            this._filterImportDataProperty();
            this._disableAutoComplete();

            this._delayReloadContextAfterModifyContent();

            new CustomCopyPageHandler();
        },

        _getRestPath: function (name) {
            return routes.getRestPath({ moduleArea: "app", storeName: name });
        },
        
        _disableAutoComplete: function () {
            console.warn('custom Ericsson Disable Autocomplete mode ');

            const originalOnSetupEditModeComplete = EditingBase.prototype.onSetupEditModeComplete;
            const offAutoComplete = (input) => {
                if(input.id && input.id.includes('ericsson_editors_DateTimePicker_DateTimeSelector')) {
                    input.setAttribute('autocomplete', 'off');
                    return;
                }

                input.setAttribute('autocomplete', '_')
            }
            if (originalOnSetupEditModeComplete) {
                EditingBase.prototype.onSetupEditModeComplete = function () {
                    originalOnSetupEditModeComplete.apply(this, arguments);
                    const offCompleteInput = this._form.domNode.querySelectorAll('input:not([readonly])[autocomplete=off]');
                    const noneOffCompleteInput = this._form.domNode.querySelectorAll('input[type=text]:not([readonly]):not([autocomplete])');
                    const allFormInputs = [...offCompleteInput, ...noneOffCompleteInput];
                    allFormInputs.forEach(m => {
                        offAutoComplete(m)
                        m.onfocus = () => {
                            if(m.id && m.id.includes('ericsson_editors_DateTimePicker_DateTimeSelector')) {
                                return;
                            }

                            m.removeAttribute('autocomplete');
                        }
                        m.onblur = () => {
                            offAutoComplete(m)
                        }
                    })

                }
            }
        },

        _delayReloadContextAfterModifyContent: function () {
            console.warn('custom Ericsson delay 1s to reload context after modified item ');
            const _handleUpdates = ContentHierarchyService.prototype._handleUpdates;
            ContentHierarchyService.prototype._handleUpdates = function () {
                return new Promise((resolve) => {
                    setTimeout(() => {
                        _handleUpdates.apply(this, arguments).then(response => {
                            resolve(response)
                        });
                    }, 1000)
                })
            }
        },

        // Hide import data property from create content view model
        _filterImportDataProperty :function (){
            const originalCreateContentViewModel = CreateContentViewModel.prototype._propertyFilter;
            if (originalCreateContentViewModel){
                CreateContentViewModel.prototype._propertyFilter = function (ownerMetadata, propertyMetadata) {
                    if (propertyMetadata?.originalGroupName === "Import data"){
                        return false
                    }
                    return originalCreateContentViewModel.apply(this, arguments);
                }
            }
        }
    });
});