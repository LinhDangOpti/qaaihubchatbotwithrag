/* eslint-disable indent */
define([
    "dojo/_base/declare",
    "dojo/_base/lang",
    "dojo/Stateful",

    "epi-cms/contentediting/command/BlockRemove",
    "epi-cms/contentediting/command/BlockEdit",
    "epi-cms/contentediting/command/MoveToPrevious",
    "epi-cms/contentediting/command/MoveToNext",
    "epi-cms/contentediting/command/MoveOutsideGroup",
    "epi-cms/contentediting/command/Personalize",
    "epi-cms/contentediting/command/SelectDisplayOption",

    "epi-cms/contentediting/editors/ContentAreaEditor",
],
    function (
        declare,
        lang,
        Stateful,

        RemoveCommand,
        EditCommand,
        MoveToPrevious,
        MoveToNext,
        MoveOutsideGroup,
        Personalize,
        SelectDisplayOption,

        _ContentAreaEditor,
    ) {
        return declare("ericsson.editors.contentarea.displayoptions", [_ContentAreaEditor], {
            postMixInProperties: function () {
                const commonCommands = [new MoveToPrevious(), new MoveToNext(), new RemoveCommand()];
                const splitter = new Stateful({
                    category: "menuWithSeparator",
                });
                const displayOptionCommand = new SelectDisplayOption();
                // create common command for contentarea
                this._commands = [new EditCommand({ category: null }), splitter, displayOptionCommand, ...commonCommands];
                this.inherited(arguments);
                this.model.watch("selectedItem", (e, oldVal, newVal) => {
                    const typeIsRestricted = this.customDisplayOptions.restrictedDisplayOptions.includes(newVal.typeIdentifier);
                    if (typeIsRestricted) {
                        // disable display option command
                        displayOptionCommand._setCommandAvailable([]);
                        return;
                    }

                    const typeIsAllowed = this.customDisplayOptions.allowedDisplayOptions.includes(newVal.typeIdentifier);
                    if (!typeIsAllowed) {
                        // disable display option command
                        displayOptionCommand._setCommandAvailable([]);
                    }
                });
            },
        });
    });