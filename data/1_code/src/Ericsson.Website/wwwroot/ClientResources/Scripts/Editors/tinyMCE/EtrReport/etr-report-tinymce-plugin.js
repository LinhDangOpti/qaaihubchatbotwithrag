tinymce.PluginManager.add("etr-report-tinymce-plugin", function (editor) {
    editor.ui.registry.addSplitButton('align-block', {
        text: 'Align block',
        onAction: () => {},
        onItemAction: (api, value) => editor.insertContent(value),
        fetch: (callback) => {
            const items = [
                {
                    type: 'choiceitem',
                    text: 'Left',
                    value: '<p>[left] [/left]</p>'
                },
                {
                    type: 'choiceitem',
                    text: 'Right',
                    value: '<p>[right] [/right]</p>'
                },
                {
                    type: 'choiceitem',
                    text: 'Wide',
                    value: '<p>[full] [/full]</p>'
                }
            ];
            callback(items);
        }
    });
    
    // Show editor friendly align block tag
    editor.on("init", function () {
        for (let node of editor.contentDocument.body.querySelectorAll('div.etr-block-inner.etr-block-full')) {
            node.outerHTML = `<p>[full]</p>${node.innerHTML}<p>[/full]</p>`;
        }
        for (let node of editor.contentDocument.body.querySelectorAll('div.etr-block-inner.etr-block-right')) {
            node.outerHTML = `<p>[right]</p>${node.innerHTML}<p>[/right]</p>`;
        }
        for (let node of editor.contentDocument.body.querySelectorAll('div.etr-block-inner.etr-block-left')) {
            node.outerHTML = `<p>[left]</p>${node.innerHTML}<p>[/left]</p>`;
        }
    });

    return {
        getMetadata: function () {
            return {
                name: "ETR report template",
            };
        }
    };
});
