define("", [
    "dojo/_base/declare",
    "epi/shell/_ContextMixin",
    "ericssonwidgets/metadata/metadata-common-helper",
    "ericssonwidgets/metadata/metadata-api",
], function (
    declare,
    _ContextMixin,
    MetaHelperSingleton,
    MetaApi,
) {
    return declare("", [_ContextMixin], {
        _document: null,
        _window: null,
        metaAPI: null,
        metaSettings: null,
        metaHelperSingleton: null,
        refreshButton: null,
        refreshInterval: null,
        refreshDocumentId: null,
        initialize: function (document, window) {
            this._document = document;
            this._window = window;
            this.metaHelperSingleton = MetaHelperSingleton.prototype.getInstance();
            this.metaAPI = new MetaApi();
            this.refreshButton = this._document.getElementById("refreshButton");
            this.metaSettings = this.metaHelperSingleton.settings || {};
            this.refreshInterval = Math.max((this.metaSettings.refreshInterval || 1000), 300) * 1000;
            this._initializeEvent();
        },
        _initializeEvent: function () {
            this._initializeGenerateClick();
            this._initRefreshInterval(this.refreshInterval);
            this._document.addEventListener('ContextChanged',
                (ctx) => {
                    this._updateCurrentView(ctx)
                });
        },
        _updateCurrentView: function (ctx) {
            const currentView = this._document.querySelector('.current-content');
            if (currentView) {
                const itemDetail = this._getCommonRequestContent(currentView) || {};
                itemDetail.contentLinkId = this.metaHelperSingleton._getCurrentContentId();
                currentView.setAttribute('itemdetail', JSON.stringify(itemDetail));
                //currentView.dataset.contentidentify= 
            }
        },
        _initRefreshInterval: function (refreshInterval) {
            this.refreshDocumentId = setInterval(() => {
                this._checkRefresh();
            }, refreshInterval);
        },

        _initializeGenerateClick: function () {
            if (this.refreshButton) {
                this.refreshButton.onclick = () => {
                    this.metaHelperSingleton._refreshWidgetPage(1000);
                }
            }
            this._initCurrentPageEvent();
            this._initRelatedPageEvent();
            this._document.querySelector('.load-related-content')?.addEventListener('click', async () => {
                try {
                    this.metaHelperSingleton._toggleSpinner(true, 0, 20000);
                    const contentId = this.metaHelperSingleton._getCurrentContentId();
                    const html = await this.metaAPI.getQueuePages(contentId);
                    const relatedContentContainer = this._document.querySelector('.related-content-container');
                    if (relatedContentContainer) {
                        relatedContentContainer.innerHTML = html;
                    }
                    this._initRelatedPageEvent();
                } catch (error) {

                } finally {
                    this.metaHelperSingleton._toggleSpinner(false);
                }

            });
        },
        _initCurrentPageEvent: function () {
            const generateCurrentPage = this._document.getElementById("generate-current-page");
            if (generateCurrentPage) {
                generateCurrentPage.onclick = () => {
                    const detailArea = this.metaHelperSingleton._getDetailArea(generateCurrentPage);
                    this.metaHelperSingleton._wrapFunctionWithSpinnerTime(this._generateWordclouds.bind(this)([detailArea]), 300, 20000);
                }
            }
            const updateButton = this._document.getElementById("update-current-page");
            if (updateButton) {
                updateButton.onclick = () => {
                    const detailArea = this.metaHelperSingleton._getDetailArea(generateCurrentPage);
                    this.metaHelperSingleton._wrapFunctionWithSpinnerTime(this._updateWordcloudForPages.bind(this)([detailArea]), 300, 20000);
                }
            }
        },

        _initRelatedPageEvent: function () {
            const rootNode = this._document.getElementsByClassName("toggle-button");
            for (const root of rootNode) {
                root.onclick = () => {
                    root.closest('.toggle-area').classList.toggle('show-children');
                }
            }
            const generateButton = this._document.getElementById("generate-all-related-metadata");
            if (generateButton) {
                generateButton.onclick = () => {
                    const handler = this._onChunksEventTrigger(this._generateWordclouds.bind(this));
                    this.metaHelperSingleton._wrapFunctionWithSpinnerTime(handler, 500, 0);
                }
            }

            const deleteButton = this._document.getElementById("delete-all-pages");
            if (deleteButton) {
                deleteButton.onclick = () => {
                    const handler = this._onChunksEventTrigger(this._deletePagesQueue.bind(this));
                    this.metaHelperSingleton._wrapFunctionWithSpinnerTime(handler, 500, 0);
                }
            }

            const updateButton = this._document.getElementById("update-all-pages");
            if (updateButton) {
                updateButton.onclick = () => {
                    const handler = this._onChunksEventTrigger(this._updateWordcloudForPages.bind(this));
                    this.metaHelperSingleton._wrapFunctionWithSpinnerTime(handler, 500, 0);
                }
            }

        },

        _onChunksEventTrigger: async function (updateHandler = async (checkedData) => { }) {
            const checkedData = this.metaHelperSingleton._getAllCheckedItem();
            if (!this._validateCheckedContent(checkedData)) {
                return;
            }
            const firstUpdatePosition = checkedData[0].offsetTop;
            await updateHandler(checkedData);
            this._window.scrollTo({ top: firstUpdatePosition, behavior: "smooth" });
        },

        _generateWordclouds: async function (allUpdateCheckbox = []) {
            const viewList = await this._getViewForItems(allUpdateCheckbox);
            // word cloud response
            const wordclouds = await this.metaAPI.getWordCloud(viewList);
            this._displayWordCloud(wordclouds);
        },

        _deletePagesQueue: async function (deletedCheckbox) {
            const modifiedItems = deletedCheckbox.map(c => this._getDeleteContent(c));
            this._modifyChunksQueueItem(modifiedItems, this.metaAPI.deleteAllQueuePage);
        },

        _updateWordcloudForPages: async function (allUpdateCheckbox) {
            const modifiedItems = allUpdateCheckbox.map(c => this._getUpdatePageData(c));
            await this._modifyChunksQueueItem(modifiedItems, this.metaAPI.updateAllQueuePage);
        },

        _modifyChunksQueueItem: async function (modifiedItems, apiHandler = async () => { }) {
            const requestData = this.metaHelperSingleton._populateModifiedRequestData(modifiedItems);
            const response = await apiHandler.bind(this.metaAPI)(requestData);
            await this._handleOnUpdateSuccess(response);
        },

        _getViewForItems: async function (elements) {
            const getViewTasks = [];
            elements.forEach(element => {
                const getViewTask = this._createPublishView(element);
                getViewTasks.push(getViewTask);
            });
            const viewList = await Promise.all(getViewTasks);
            return viewList;
        },
        _displayWordCloud: function (wordclouds) {
            if (!wordclouds || !wordclouds.length) {
                return;
            }
            wordclouds.forEach(wordcloudData => {
                const detailArea = this.metaHelperSingleton._getItemViewFromIdentify(wordcloudData.id);
                if (!detailArea) {
                    return;
                }
                /*  const data = this.metaHelperSingleton._separateWordCloud(wordcloudData);*/
                if (this.metaHelperSingleton.isCurrentContent(detailArea)) {
                    this.metaHelperSingleton._fillDataOfCurrentContent(wordcloudData.wordsCount);
                    return;
                }
                this.metaHelperSingleton._renderWordOfRelatedPageToView(detailArea, wordcloudData.wordsCount);
            });
        },

        _checkRefresh: async function () {
            const messageArea = this._document.getElementById("refresh-message");
            if (!messageArea || messageArea.classList.contains("need-refresh")) {
                return;
            }
            const modifyDateString = this.metaSettings.wordCloud?.modifiedDate;
            if (!modifyDateString) {
                return;
            }
            const res = await this.metaAPI.checkRefresh(modifyDateString);
            if (res && res.needRefresh) {
                messageArea.classList.add("need-refresh");
                clearInterval(this.refreshDocumentId);
            } else if (!res) {
                clearInterval(this.refreshDocumentId);
                this.refreshInterval = this.refreshInterval * 2;
                this._initRefreshInterval(this.refreshInterval);
            }
        },

        /*
        response {contentLink:string,errorMessage:string }
         */
        _onUpdateSuccessPageInQueue: function (detailItemResponse) {
            if (this.metaHelperSingleton._isCurrentContentLinkOfContext(detailItemResponse.contentIdentify)) {
                this.metaHelperSingleton._reloadCurrentContext();
                return;
            }
            const elementArea = this.metaHelperSingleton._getItemViewFromIdentify(detailItemResponse.contentIdentify);
            if (elementArea) {
                elementArea.remove();
            }

        },
        _createPublishView: async function (detailArea) {
            const url = this.metaHelperSingleton._getUrl(detailArea);
            const contentIdentify = this.metaHelperSingleton._getIdentifyFromView(detailArea)
            const contentViewResult = { id: contentIdentify, fields: { content_en: "" } };
            try {
                const data = await this.metaAPI.getPublishView(url);
                if (!data) {
                    return undefined;
                }
                const iframe = await this.metaHelperSingleton._onRenderPreviewPage(data);
                return new Promise(resolve => {
                    setTimeout(() => {
                        var selectNodes = ["#primarycontent", ".hero-container"];
                        const removeNodes = ['div[class="hotspot-data"]', ".blog-tags", "header", "footer", "script", "noscript", "style", "link"];
                        let contentString = '';
                        const body = iframe.contentWindow.document.querySelector(`html body #page`);
                        const bodyReduce = this.metaHelperSingleton.removeSelector(body, removeNodes);
                        selectNodes.forEach(nodeSelector => {
                            const node = body.querySelector(nodeSelector);
                            if (node) {
                                contentString = `${contentString}. ${node?.innerText ?? ''}`;
                            }
                        });
                        const textData = this.metaHelperSingleton.formatData(contentString);
                        //console.log("metadata generator need 1s to remove script tag");
                        setTimeout(() => {
                            iframe.remove();
                            contentViewResult.fields.content_en = textData;
                            resolve(contentViewResult);
                        }, 100);

                    }, 500);
                }).catch(e => {
                    console.error(e);
                    this.metaHelperSingleton._onShowMessage(e);
                });
            } catch (error) {
                this.metaHelperSingleton._onShowMessage(error);
            }
            return undefined;
        },
        _updateModifiedDate: function (modifyDate) {
            this.metaSettings.modifiedDate = modifyDate;
            if (this.refreshButton) {
                this.refreshButton.setAttribute("modifyDate", modifyDate);
            }
        },
        _handleOnUpdateSuccess: async function (data) {
            await this.metaHelperSingleton._onShowMessage(`${data.successMessage} </br> ${data.errorMessage}`)
            data?.itemResultDetail.map((item) => {
                switch (item.status) {
                    case 'Success':
                        this._onUpdateSuccessPageInQueue(item);
                        this._updateModifiedDate(data.modifyDate);
                        break;
                    case 'Error':
                        this._handleWhenUpdatePageFail(item);
                        break;
                    case 'NoChange':
                        this._handleWhenUpdatePageFail(item);
                        break;
                }
            });
            this.metaHelperSingleton._refreshWidgetPage(1000);
        },
        /*
        response {contentLink:string,errorMessage:string }
         */
        _handleWhenUpdatePageFail: function (detailItemResponse) {
            const detailArea = this._getItemViewFromDetailResponse(detailItemResponse);
            this.metaHelperSingleton._addNoticeMessageToDetailView(detailArea, detailItemResponse.errorMessage);

        },
        _getUpdatePageData: function (detailArea) {
            const textData = detailArea.querySelector("textarea").value;
            const commonData = this._getCommonRequestContent(detailArea);
            const data = { metadata: textData, ...commonData };
            return data;
        },
        _getDeleteContent(detailArea) {
            return this._getCommonRequestContent(detailArea);
        },

        _getCommonRequestContent: function (detailArea) {
            return JSON.parse(detailArea.getAttribute('itemDetail'));
        },

        _validateCheckedContent: function (checkedData) {
            if (!checkedData || checkedData.length == 0) {
                this.metaHelperSingleton._onShowMessage("No Item is selected");
                return false;
            }
            return true;
        }
    })
})