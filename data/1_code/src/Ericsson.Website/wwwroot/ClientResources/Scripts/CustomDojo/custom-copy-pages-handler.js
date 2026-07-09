define([
    "dojo/_base/declare",
    "epi-cms/widget/ContentTreeStoreModel",
    "epi/shell/DialogService"
], function (
    declare,
    ContentTreeStoreModel,
    dialogService
) {

    return declare("ericsson.CustomCopyPageHandler", null, {
        constructor: function (args) {
            console.warn('custom modifyContentTreeStoreModel');
            this._modifyContentTreeStoreModel();
        },
        _modifyContentTreeStoreModel:

            function () {
                console.warn('Add popup warning content auto published when user copy');
                const createContentHeading = (content) => {
                    return `<span>${content?.name}</span>`
                }

                window.handleSynchronousCopyTask = new Promise((resolve, reject) => {
                    resolve()
                });
                const originCopy = ContentTreeStoreModel.prototype.copy;
                ContentTreeStoreModel.prototype.copy = function (sourceItems, target) {

                    let isCopySubItems = false;
                    let callTime = Date.now();
                    let inputId = `copy-sub-items-${callTime}`
                    const scopeCopySubFunctionName = `onCopySubItemsChange_${callTime}`;
                    window.onCopySubItemsChange = function (element) {
                        isCopySubItems = element.checked;
                        const subItemWarningElements = document.querySelectorAll('.sub-items-message');
                        subItemWarningElements.forEach((element) => {
                            element.style.display = isCopySubItems ? 'inline-block' : 'none'
                        })
                    }
                    const _queryOptions = {
                        "ignore": [
                            "query"
                        ],
                        "comparers": {},
                        "sort": []
                    };

                    const checkSubItemsTasks = sourceItems.map(async sourceItem => {
                        const query = {
                            "referenceId": sourceItem.data.contentLink,
                            "query": "getchildren",
                            "allLanguages": true
                        };
                        return await this.store.query(query, _queryOptions);
                    })
                    return Promise.all(checkSubItemsTasks)
                        .then(results => results.some(s => s.length > 0))
                        .then(anyContentHasSubItems => dialogService.dialog({
                            defaultActionsVisible: true,
                            content: `
                            <style>
                                .sub-items-message{
                                    display: none;
                                    /*color: red;*/
                                }
                                .copy-warning-actions:not(.has-sub-items){
                                 display: none !important;
                                }
                                .copy-warning-actions{
                                    margin-bottom: 20px;
                                    display: flex;
                                    column-gap: 20px;
                                }
                                .copy-warning-actions input{
                                    width: 15px;
                                    height: 16px;
                                    margin: 0 2px 0 0;
                                }
                                
                            </style>
                            <div class="copy-warning-dialog epi-contentReferences dijitLayoutContainer dijitContainer">
                                <div class="copy-warning-actions ${anyContentHasSubItems ? 'has-sub-items' : ''}">
                                    <label for="${inputId}"><span>Copy sub items:</span></label>
                                    <input type="checkbox" id="${inputId}" type="checkbox" value="false" onchange="window.onCopySubItemsChange(this)">
                                </div>
                                <div class="epi-notificationBar epi-notificationBarWithBorders epi-notificationBarItem epi-statusIndicator epi-statusIndicatorWarning">
                                <div class="epi-notificationBarText">
                                    <p>The content(s) <span class="sub-items-message"> and its sub items </span> will be published immediately. </p>                                                        
                            </div>
                        `, title: "Copied contents warning",
                            dialogClass: "epi-dialog-contentReferences",
                            description: `
                            <p>
                                Would you like to copy these content(s) ${sourceItems?.map(p => `<span>${createContentHeading(p.data)}</span>`).join(', ')} 
                                <span class="sub-items-message"> and its sub items </span>  to ${createContentHeading(target)}? 
                            </p>
                        `
                        })).then(async s => {
                            // wait for copy task complete
                            try {
                                await window.handleSynchronousCopyTask;
                            } catch (e) {
                                console.error(e);
                            }
                            const store = this.service?.store;
                            if (store) {
                                if (!store.originTarket) {
                                    store.originTarket = store.target;
                                }
                                const isSingleMode = !isCopySubItems;
                                if (isSingleMode) {
                                    store.target = store.originTarket + `?IsSingleCopyMode=${isSingleMode}`;

                                } else {
                                    store.target = store.originTarket;
                                }

                            }
                            const promise = window.handleSynchronousCopyTask = originCopy.apply(this, arguments);

                            const result = await promise;
                            if (store?.originTarket) {
                                store.target = store.originTarket;

                            }
                            return result;
                        })


                }
            }
    })
});