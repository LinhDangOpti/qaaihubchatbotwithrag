tinymce.PluginManager.add("freetextblockplugin", function (editor) {
    const avaiableTags = ["H1", "H2", "H3", "H4", "H5", "H6", "P"];
    const findClosestAvailableTag = (el) => {
        let validParent = el;
        while (!avaiableTags.includes(validParent.tagName)) {
            validParent = validParent.parentElement;
        }
        return validParent ?? el;

    };
    // convert chosen section menu text to a heading id 
    // by removing all spaces, special chars.
    const toHeadingId = (sectionMenuHeading) => {
        if (!sectionMenuHeading || sectionMenuHeading === "") {
            return "";
        }

        const letterRegex = /\p{L}/u; 
        let result = "";

        for (const c of sectionMenuHeading) {
            if ((c >= '0' && c <= '9') || c === '_' || letterRegex.test(c)) {
                result += c;
            }
        }

        return result.toLowerCase();
    }
    editor.ui.registry.addButton('sectionmenu', {
        text: 'Section menu',
        stateSelector: "[data-section-menu]",
        onAction: function (s) {
            const activeSection = findClosestAvailableTag(editor.selection.getNode());
            const selection = editor.contentWindow.getSelection();
            const focusText = selection.toString()?.trim() ?? '';
            const sectionMenuHeadingId = toHeadingId(focusText);
            
            if (!focusText) {
                activeSection.removeAttribute('data-section-menu');
                const activeSectionMenu = activeSection.querySelector('.section-menu-target');
                if (!activeSectionMenu) {
                    return;
                }
                activeSectionMenu.outerHTML = '';
                return;
            }
            activeSection.setAttribute('data-section-menu', 'true');
   
            const existedSection = activeSection.querySelector('.section-menu-target');
            if (existedSection) {
                existedSection.dataset["content"] = focusText;
                return;
            }

            if (focusText) {
                let t = editor;
                t.focus();
                t.selection.collapse(!0);
                t.execCommand("mceInsertContent", !1, t.dom.createHTML("a", {
                    id: sectionMenuHeadingId,
                    "data-content": focusText,
                    class: `section-menu-target id_${Date.now()}`,
                }));
            }
        }
    });
    const initContent = (after = 0) => {
        setTimeout(() => {
            if(!editor.contentDocument){
                return;
            }
            const allSectionItems = editor.contentDocument.querySelectorAll('.section-menu-target');
            const allSectionMenus = editor.contentDocument.querySelectorAll('[data-section-menu]');
            allSectionMenus.forEach(section => {
                section.removeAttribute('data-section-menu');
            });
 
            allSectionItems.forEach(e => {
                const parent = findClosestAvailableTag(e);
                if (parent) {
                    parent.setAttribute('data-section-menu', 'true');
                }
            });
        }, after);
    };
    editor.on("change", function () {
        initContent();
    });
    editor.on("init", function () {

        let anchors = editor.contentDocument.querySelectorAll('a.section-menu-target');
        anchors.forEach(anchor => {
            anchor.addEventListener('click',() => openChangeSectionMenuContentDialog(anchor));
        });
        // disable shortcuts
        editor.shortcuts.add("meta+b", "disable bold shortcut", "");

        // disable heading shortcuts
        editor.shortcuts.add("access+1", "disable heading shortcut", "");
        editor.shortcuts.add("access+2", "disable heading shortcut", "");
        editor.shortcuts.add("access+3", "disable heading shortcut", "");
        editor.shortcuts.add("access+4", "disable heading shortcut", "");
        editor.shortcuts.add("access+5", "disable heading shortcut", "");
        editor.shortcuts.add("access+6", "disable heading shortcut", "");
        editor.shortcuts.add("access+7", "disable heading shortcut", "");
        editor.shortcuts.add("access+8", "disable heading shortcut", "");
        editor.shortcuts.add("access+9", "disable heading shortcut", "");
    });

    const openChangeSectionMenuContentDialog = function (anchor) {
        editor.windowManager.open({
            title: 'Change section menu content',
            body: {
                type: 'panel',
                items: [
                    {
                        type: 'input',
                        name: 'content',
                        label: 'Enter new content for this section menu'
                    }
                ]
            },
            buttons: [
                {
                    type: 'cancel',
                    name: 'closeButton',
                    text: 'Cancel'
                },
                {
                    type: 'submit',
                    name: 'submitButton',
                    text: 'Change Text',
                    buttonType: 'primary'
                }
            ],
            initialData: {
                content: anchor.dataset.content
            },
            onSubmit: (api) => {
                const data = api.getData();
                //set anchor data-content from dialog
                anchor.dataset.content = data.content;
                
                // change section menu id
                const headingId = toHeadingId(data.content);
                anchor.setAttribute('id', headingId);
                api.close();
            }
        })
    }

    return {
        getMetadata: function () {
            return {
                name: "Free Text Block Customization",
            };
        }
    };
});
