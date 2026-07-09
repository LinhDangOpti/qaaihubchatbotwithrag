define([
    "dojo/_base/declare",
    "dojo/_base/lang",
    "dijit/Tooltip",
    "dijit/MenuSeparator",
    "dijit/MenuItem",

    "epi-cms/contentediting/editors/SelectionEditor"
],
    function (
        declare, 
        lang,
        Tooltip,
        MenuSeparator,
        MenuItem,

        SelectionEditor
    ) {

        return declare([SelectionEditor], {
            tooltip: null,

            postCreate: function () {
                this.inherited(arguments);
                this.tooltip = this.tooltip ||
                    new Tooltip({
                        connectId: [this.dropDown.domNode],
                        selector: "tr",
                        getContent: function(matchedNode) {
                            return matchedNode.getAttribute("tooltipText");
                        },
                        position: ["after-centered"]
                    });
            },

            _getMenuItemForOption: function (option) {
                // summary:
                //		Override: to provide a tooltip for each select option

                var item = null;
                if (option.type === "separator") {
                    item = new MenuSeparator();
                } else {
                    var click = lang.hitch(this, "_setValueAttr", option);
                    item = new MenuItem({
                        option: option,
                        label: option.label || this.emptyLabel,
                        onClick: click,
                        disabled: option.disabled || false
                    });
                    item.focusNode.setAttribute("role", "listitem");
                    item.focusNode.setAttribute("tooltipText", this._getKalturaTooltip(option.value));
                }

                this.own(item);
                return item;
            },

            _getKalturaTooltip: function (id) {
                for (var i = 0, l = this.kalturaData.length; i < l; i++) {
                    var item = this.kalturaData[i];
                    if (item && item.kalturaId === id) {
                        var tooltip = '';
                        tooltip += '<table>';
                        tooltip += '<tr><td><b>Kaltura Id</b></td><td>&nbsp:&nbsp</td><td>' + item.kalturaId + '</td></tr>';
                        tooltip += '<tr><td><b>Name</b></td><td>&nbsp:&nbsp</td><td>' + item.name + '</td></tr>';
                        tooltip += '<tr><td><b>Description</b></td><td>&nbsp:&nbsp</td><td>' + item.description + '</td></tr>';
                        tooltip += '<tr><td><b>Email</b></td><td>&nbsp:&nbsp</td><td>' + item.email + '</td></tr>';
                        tooltip += '<tr><td><b>Uploaded File Name</b></td><td>&nbsp:&nbsp</td><td>' + item.uploadedFileName + '</td></tr>';
                        tooltip += '<tr><td><b>Uploaded Date</b></td><td>&nbsp:&nbsp</td><td>' + item.uploadedDate + '</td></tr>';
                        tooltip += '<tr><td><b>User Name</b></td><td>&nbsp:&nbsp</td><td>' + item.userName + '</td></tr>';
                        tooltip += '</table>';
                        return tooltip;
                    }
                }

                return '';
            }
        });
    }
);
