define("", [
    "dojo/_base/declare",
], function (
    declare,
) {
    return declare("", [], {
        initializeViewHelper: function (document, window) {
            this._document = document;
            this._window = window;
        },
        _onRenderPreviewPage: function (data) {
            return new Promise(r => {
                const iframe = this._document.createElement('iframe');
                const iframeArea = this._document.getElementById("publish-view");
                iframeArea.appendChild(iframe);
                iframe.style.width = "1200px";
                iframe.onload = () => {
                    console.log('Metadata Generator wait 3s for loading js and render page');
                    setTimeout(() => {
                        console.log('Metadata Generator iframe render page done');
                            r(iframe);
                        },3000);
                }
                iframeArea.appendChild(iframe);
                iframe.contentWindow.document.open();
                iframe.contentWindow.document.write(data);
                iframe.contentWindow.document.close();
            });

        },
        _buildTopWordText: function(data) {
            let textData = '';
            for (let keyword of data.slice(0, 10)) {
                textData = `${textData ? `${textData}, ` : ''}${keyword.word}`;
            }
            return textData;
        },
        // display word cloud view area
        _renderWordOfRelatedPageToView: function (detailArea, data) {
            const metadataArea = detailArea?.querySelector("textarea");
            if (metadataArea && data) {
                const textData = this._buildTopWordText(data);
                if (metadataArea.value == textData) {
                    this._addNoticeMessageToDetailView(detailArea, "No Change")
                    return;
                }
                metadataArea.value = textData;
                metadataArea.style.display = 'block';
            }
        },
        _fillDataOfCurrentContent: function (data) {
            const teamplate = this._document.getElementById("word-detail-template").innerHTML;
            var html = '';
            const textData = this._buildTopWordText(data);
            for (let keyword of data.slice(0,20)) {
                html += teamplate.replace("{{word}}", keyword.word).replace("{{count}}", keyword.count);
            }
            const wordDetailArea = this._document.getElementById("words-detail");
            if (html) {
                html = '<h3>Words Detail</h3>' + `<ul>${html}</ul>`;
            }
            wordDetailArea.innerHTML = html;

            this._document.getElementById("metadata").value = textData;
        },
        _addNoticeMessageToDetailView: function (detailArea, message) {
            let buttonFailArea = detailArea.querySelector(".error-area");
            buttonFailArea.innerHTML = `<span>${message}</span>`;
            this._showHideItemGroup(detailArea, true)
        },
        _showHideItemGroup: function (root, isShow) {
            let parentNode = root.closest('.toggle-area');
            if (isShow) {
                parentNode.classList.add("show-children");
            } else {
                parentNode.classList.remove("show-children");
            }
        },
        // end display word cloud area
    })
})