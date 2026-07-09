/* In EPiServer.Labs.LanguageManager 5.3.0, it provides 3 options when duplicating language version. 
   They are 'Add all children', 'Add related content(s)' & 'Publish added content(s)'
   Business want to hide 'Add all children' option and set 'Add related content(s)', 'Publish added content(s)' checked
   as default. So we have to override SourceLanguageOptions module from LanguageManager package to do it.
   When upgrading version, need to check product again if it allows us setup logic for 3 options above in somewhere then
   we can remove this file.
 */

define("epi-languagemanager/widget/SourceLanguageOptions", [
    // dojo
    "dojo/_base/declare",
    "dojo/_base/lang",
    "dojo/dom-class",
    "dojo/_base/array",
    "dojo/dom-construct",
    // dijit
    "dijit/_TemplatedMixin",
    "dijit/_Widget",
    "dijit/_WidgetsInTemplateMixin",
    // epi
    "epi/shell/widget/dialog/_DialogContentMixin",
    //epi-languagemanager
    "./LanguageOption",
    // template
    "dojo/text!./templates/SourceLanguageOptions.html",
    // resources
    "epi/i18n!epi/cms/nls/languagemanager.addtoproject",
    "dijit/form/Select"
], function (
    // dojo
    declare,
    lang,
    domClass,
    array,
    domConstruct,
    // dijit
    _TemplatedMixin,
    _Widget,
    _WidgetsInTemplateMixin,
    // epi
    _DialogContentMixin,
    //epi-languagemanager
    LanguageOption,
    // template
    template,
    // resources
    resources
){
    return declare([_Widget, _TemplatedMixin, _WidgetsInTemplateMixin, _DialogContentMixin], {
        templateString: template,

        res: resources,

        buildRendering: function () {
            this.inherited(arguments);
            
            //Hack: hide and set options are checked by default
            domClass.toggle(this.addAllChildrenOptionContainerNode, "dijitHidden", true);
            
            this.addRelatedBlocksOption.set("checked", true);
            this._togglePublishChildren(false);
            this.publishChildrenContent.set("checked", true);
        },

        postCreate: function () {
            this.inherited(arguments);

            this.renderListOptions();

            this.own(
                this.addAllChildrenOption.on("click", function (e) {
                    this._togglePublishChildren(!e.target.checked && !this.addRelatedBlocksOption.checked);
                }.bind(this)),

                this.addRelatedBlocksOption.on("click", function (e) {
                    this._togglePublishChildren(!e.target.checked && !this.addAllChildrenOption.checked);
                }.bind(this))
            );
        },

        renderListOptions: function () {
            if (!this.languageBranches || !this.languageBranches.length) {
                return;
            }

            var masterLangID = "";
            var languageOptions = this.languageBranches.map(function (language) {
                var itemSetting = new LanguageOption({ item: language })
                if (language.isMaster) {
                    masterLangID = language.languageID;
                }
                return { label: itemSetting.domNode.outerHTML, value: language.languageID };
            });

            this.languageSources.set("options", languageOptions);
            this.languageSources.set("value", masterLangID);

        },

        _togglePublishChildren: function (hide) {
            domClass.toggle(this.publishChildrenContentContainer, "dijitHidden", hide);
            if (hide) {
                this.publishChildrenContent.set("checked", false);
            }
        }
    });
});