/**
* A plugin that wraps around jstree to normalize all content trees which are used in plugins.
* This plugin depends on jquery and jstree(https://www.jstree.com/) libraries.
*/
(function ($) {
    const contentTreeApitPath = "/EPiServer/CMS/ContentTree/GetContentTreeNodes/";
    function loadTreeNode(node, cb) {
        $.ajax({
            url: node == undefined ? contentTreeApitPath
                : contentTreeApitPath + node.id,
            headers: { "requestverificationtoken": $('input[name="__RequestVerificationToken"]').val() },
            success: function (data) {
                cb({
                    id: data.contentLink,
                    text: data.name,
                    state: {
                        opened: true,
                    },
                    children: data.children.map(x => mapTreeNode(x)),
                });
            },
        });
    }

    function mapTreeNode(apiNode) {
        return {
            id: apiNode.contentLink,
            text: apiNode.name,
            children: apiNode.hasChildren ? true : [],
        };
    }

    $.fn.eriPageTree = function (options = {}) {
        const jsTreeInstance = this.jstree({
            "core": {
                "animation": 0,
                "check_callback": true,
                "themes": { "stripes": true },
                'data': function (node, cb) {
                    loadTreeNode(node, cb);
                },
            },
        });

        const { onSelectionChanged } = options;
        if (typeof (onSelectionChanged) === "function") {
            this.on("changed.jstree", function (event, eventData) {
                onSelectionChanged.call(this, eventData);
            });
        }

        return jsTreeInstance;
    };
})(window.jQuery);