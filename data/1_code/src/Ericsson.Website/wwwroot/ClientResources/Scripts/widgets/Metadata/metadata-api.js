define("", [
    "dojo/_base/declare",
    "ericssonwidgets/metadata/metadata-common-helper",
], function (
    declare,
    MetaHelperSingleton,
) {
    return declare("",
        [],
        {
            metaCommonHelper: null,
            constructor: function () {
                this.metaCommonHelper = MetaHelperSingleton.prototype.getInstance();
                this.wordCloudApi = this.metaCommonHelper.settings?.wordCloudApi;
                this.clientId = this.metaCommonHelper.settings?.clientId;
                this.clientSecret = this.metaCommonHelper.settings?.clientSecret;
            },
            defaultHeader: {
                'Accept': "application/json",
                'Content-type': 'application/json',
            },
            getQueuePages: async function (id) {
                 try {
                    const res = await fetch(`/metagenerator/pagesInQueue?contentLink=${id}`)
                    if (res && res.ok) {
                        return res.text();
                    }
                    return null;
                } catch (error) {
                    console.error(error);
                    return null;
                }
            },
            updateQueuePage: async function (data, handler = { onSuccess: () => { }, onFail: () => { } }) {
                return this._sendData({ url: '/api/metadata-keyword/updateQueuePage', data: data })
            },
            updateAllQueuePage: async function (data, handler = { onSuccess: () => { }, onFail: () => { } }) {
                return await this._sendData({ url: '/api/metadata-keyword/bulkUpdateQueuePage', data });
            },
            deleteAllQueuePage: async function (data, handler = { onSuccess: () => { }, onFail: () => { } }) {
                return await this._sendData({ url: '/api/metadata-keyword/bulkDeleteQueuePage', data })
            },
            checkRefresh: function (modifyDateString) {
                return this._sendData({ url: `/api/metadata-keyword/checkRefresh?modifyDateString=${modifyDateString}`, method: 'get', shouldMessageOnError: false })
            },
            //request : [{"id": "myDocId","fields": {"content_en": "<html></html>"}}]
            getWordCloud: function (htmlList) {
                return this._sendData({
                    url: "/api/metadata-keyword/generate-metadata",
                    method: "post",
                    data: htmlList
                });
            },
            getPublishView: async function (url, isPublished = false) {
                try {
                    const res = await fetch(url,
                        {
                            credentials: isPublished ? 'omit' : 'same-origin',// include, *same-origin, omit
                            headers: {
                                'Content-Type': 'application/json',
                            },
                        },
                    );
                    if (res && res.ok) {
                        return res.text();
                    }
                    return null;
                } catch (error) {
                    console.error(error);
                    return null;
                }
            },

            _sendData: async function ({ url, data, method = 'post', header = null, handler = { onSuccess: () => { }, onFail: () => { } }, shouldMessageOnError = true }) {
                try {
                    let options = {
                        headers: {
                            ...(header || this.defaultHeader),
                        },
                        method: method

                    };
                    if (data) {
                        options = { ...options, body: JSON.stringify(data) };
                    }
                    const res = await fetch(url, { ...options });
                    if (res && res.ok) {
                        const responseData = await res.json();
                        return responseData;
                    } else {
                        const errorMessage = await res.text() || "";
                        throw Error(errorMessage);
                    }

                } catch (error) {
                    handler.onFail(error);
                    console.error(`metadata generator fetch error`, error);
                    if (shouldMessageOnError) {
                        this.metaCommonHelper._onShowMessage(`<div style="overflow: scroll;max-height: 1000px;max-width: 1000px;">${error.message}</div>`);
                    }
                    return null;
                }
            },
        })
})