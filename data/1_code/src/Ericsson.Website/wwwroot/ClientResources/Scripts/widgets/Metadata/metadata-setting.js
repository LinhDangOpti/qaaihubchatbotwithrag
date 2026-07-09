/* eslint-disable semi */
/* eslint-disable comma-dangle */
(function initSettingForm() {

    window.wordCloud = window.wordCloud || {};
    window.wordCloud.mappingDictionary = window.wordCloud.mappingDictionary || {};
    const form = document.querySelector('form#save-config-form');
    if (!form) {
        return;
    }
    const triggerFormSubmitBtn = document.querySelector('#submit-trigger');
    if (triggerFormSubmitBtn) {
        triggerFormSubmitBtn.addEventListener('click',
            (e) => {
                e.preventDefault();
                const mappingInput = form.querySelector('#map-dictionary');
                if (mappingInput) {
                    mappingInput.value = JSON.stringify(window.wordCloud.mappingDictionary || []);
                }
                form.submit();
            });
    }

    const totalDescendantEl = document.querySelector("#total-descendants");
    const getTotalDescendants = async () => {
        try {
            var formData = new FormData(form);
            var formValues = Object.fromEntries(formData);
            const descendantsResponse = await fetch("/metadataConfiguration/getDescendants", {
                method: "POST",
                headers: {
                    "content-type": "application/json"
                },
                body: JSON.stringify(formValues)
            });
            if (descendantsResponse.ok) {
                return await descendantsResponse.json();
            }
            return 0;
        } catch (e) {
            console.error(e);
            return 0;
        }
       
    }

    const modal = document.getElementById("myModal");

    const open = document.getElementById("myBtn");
    if (!modal) {
        return;
    }
    const cancel = document.querySelector('.cancel');
    const close = document.querySelector('.close');
    const save = modal.querySelector('.save');
    const initViewHandler = () => {
        modal.querySelectorAll('.remove-item').forEach(i => {
            i.onclick = () => {
                i.closest('.mapping-row').outerHTML = '';
            }
        });
    }
    initAction();
    const mappingDetailTemplate = modal.querySelector('#mapping-detail-template')?.innerHTML;
    const getViewFromItem = (originText, replaceText) => {
        return mappingDetailTemplate
            ?.replace("{{originText}}", originText ?? '')
            ?.replace("{{replaceText}}", replaceText ?? '') ?? '';
    }
    const initView = () => {
        const mappingArea = modal.querySelector('.mapping-area .mapping-detail-list');
        const mappingDictionary = { ...(window.wordCloud.mappingDictionary || {}) };
        if (!mappingArea) {
            return;
        }

        let detailHtml = '';
        if (mappingDetailTemplate) {
            Object.keys(mappingDictionary).forEach(key => {
                const item = mappingDictionary[key];
                const currentDetailView = getViewFromItem(key, item);
                if (currentDetailView) {
                    detailHtml += currentDetailView;
                }
            });
            mappingArea.innerHTML = detailHtml;
        }
        initViewHandler();

    }
    const closeFunc = () => {
        modal.style.display = "none";
    }
    const openFunc = () => {
        modal.style.display = "block";
    }

    function addNewItem() {
        const mappingArea = modal.querySelector('.mapping-area .mapping-detail-list');
        if (mappingArea) {
            const addedItem = getViewFromItem();
            const addedContainer = document.createElement('div');
            addedContainer.innerHTML = addedItem;
            const addedElement = addedContainer.firstElementChild;
            mappingArea.appendChild(addedElement);
            addedElement.classList.add('edit');

            //mappingArea.insertAdjacentHTML('beforeend', addedItem);
            initViewHandler();
        }
    }
    window.onclick = function (event) {
        if (event.target == modal) {
            closeFunc();
        }
    }

    function initAction() {
        const addedItem = modal.querySelector('.add-new-item');
        if (addedItem) {
            addedItem.onclick = () => {
                addNewItem();
            }
        }
    }

    if (save) {
        save.onclick = () => {
            const mappingList = document.querySelectorAll('.mapping-area .mapping-detail-list .mapping-row');
            const mappingDic = {};
            mappingList.forEach(item => {
                const originText = item.querySelector('input.origin')?.value?.trim() ?? '';
                const replaceText = item.querySelector('input.replacement')?.value ?? '';
                if (originText && originText != replaceText) {
                    mappingDic[originText] = replaceText;
                }
            });
            const keysSorted = Object.keys(mappingDic).sort();
            window.wordCloud.mappingDictionary = {};
            keysSorted.forEach(sortKey => {
                window.wordCloud.mappingDictionary[sortKey] = mappingDic[sortKey];
            });
            closeFunc();
        }
    }
    if (close) {
        close.onclick = function () {
            closeFunc();
        }
    }
    if (cancel) {
        cancel.onclick = function () {
            closeFunc();
        }
    }
    if (open) {
        open.onclick = () => {
            openFunc();
            initView();
        }
    }
    const apiPath = '/EPiServer/CMS/ContentTree/GetContentTreeNodes';

    const jsTree = $('#contentTree');
    jsTree.jstree({
        "core": {
            "animation": 0,
            "check_callback": true,
            "themes": { "stripes": true },
            "dblclick_toggle": false,
            'data': function (node, cb) {
                loadTreeNode(node, cb);
            }
        }
    });
    let isLoadingChildren = false;
    const delay = (time = 1000) => {
        return new Promise((r) => {
            setTimeout(() => {
                r(true);
            }, time);
        });
    };
    let initedSelectNodes = [...(window.selectedNodes || [])];
    jsTree.on('load_node.jstree', (e, data) => {
        if (initedSelectNodes.length > 0) {
            const index = initedSelectNodes.indexOf(data.node.id);
            if (index > -1) {
                initedSelectNodes = initedSelectNodes.slice(1);

            }
        }

    });
    const expandPromise = async () => {
        let index = 0;
        while (initedSelectNodes.length > 1) {
            const nodeEl = document.querySelector(`.jstree-closed[id='${initedSelectNodes[0]}'] .jstree-icon`);
            if (nodeEl) {
                nodeEl.click();
                await delay(400);
            } else {
                initedSelectNodes = initedSelectNodes.slice(1);
            }
        }
        if (initedSelectNodes.length) {
            jsTree.jstree('select_node', `${initedSelectNodes[0]}`);
        }
    };
    jsTree.on('loaded.jstree', function () {
        expandPromise();
    });

    function loadTreeNode(node, cb) {
        $.ajax({
            url: node == undefined ? apiPath : `${apiPath}/${node.id}`,
            headers: { "requestverificationtoken": $('input[name="__RequestVerificationToken"]').val() },
            success: function (data) {
                cb({
                    id: data.contentLink ?? data.key,
                    text: data.name ?? data.label,
                    state: {
                        opened: true
                    },
                    children: data.children.map(x => mapTreeNode(x))
                });
            }
        });
    }

    function mapTreeNode(apiNode) {
        return {
            id: apiNode.contentLink ?? apiNode.key,
            text: apiNode.name ?? apiNode.label,
            children: apiNode.hasChildren ? true : []
        };
    }
    const rootGeneratingEl = document.querySelector('#root-generating-id');
    if (rootGeneratingEl) {
        jsTree.on("changed.jstree", function (e, data) {
            if (data.selected?.length) {
                rootGeneratingEl.value = data.selected[0];
            }
        });
    }


})();
