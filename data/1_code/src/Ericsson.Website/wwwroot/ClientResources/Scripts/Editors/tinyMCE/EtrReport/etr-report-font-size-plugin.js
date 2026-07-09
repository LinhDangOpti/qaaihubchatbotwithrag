tinymce.PluginManager.add("etrreport-font-size-tinymce", function (editor) {
    let items = [
        {text: 'Heading 2', format: 'h2'},
        {text: 'Heading 3', format: 'h3'},
        {text: 'Heading 4', format: 'h4'},
        {text: 'Heading 5', format: 'h5'},
        {text: 'Heading 6', format: 'h6'},
        {text: 'Paragraph', format: 'p'},
        {text: 'Small', format: 'small', selector: 'p', class: 'text-sm'},
        {text: 'Large', format: 'large', selector: 'p', class: 'text-lg'}
    ]

    // register toolbar button
    editor.ui.registry.addMenuButton("fontSizeSelect", {
        text: "Font sizes",
        fetch: callback => createToggleMenuItems(items, callback)
    });

    const createToggleMenuItems = (items, callback) => {
        callback(items.map(item => ({
            type: "togglemenuitem",
            text: item.text,
            onAction: function () {
                editor.execCommand('mceToggleFormat', false, item.format)
            },
            onSetup: (api) => {
                api.setActive(editor.formatter.match(item.format))
                if (item.hasOwnProperty('selector')) {
                    api.setEnabled(editor.formatter.match(item.selector));
                }
            }
        })));
    };

    // register variant custom font size
    editor.on("init", function () {
        items.forEach((item) => {
            if (item.hasOwnProperty('class') && item.hasOwnProperty('selector')) {
                editor.formatter.register(item.format, {
                    selector: item.selector,
                    classes: item.class,
                });
            } else {
                editor.formatter.register(item.format, {
                    block: item.format
                });
            }
        })
    });

    return {
        getMetadata: function () {
            return {
                name: "Custom font size select",
            };
        }
    };
});
