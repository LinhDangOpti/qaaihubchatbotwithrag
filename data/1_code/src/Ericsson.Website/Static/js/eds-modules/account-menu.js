String.prototype.replaceParam = function (paramsObject, add) {
    var originalUrl = this.toString();
    var params = Object.keys(paramsObject);
    var newUrl = originalUrl;
    params.forEach(function (param) {
        // Author: iratherscribble@gitHub
        var re = new RegExp("[\\?&:]" + param + "=([^&#]*)", "i"), match = re.exec(newUrl), delimiter, newString;
        // =============
        // Author: slaveofcode@gitHub
        if (match === null && add) {
            // append new param
            var hasQuestionMark = /\?/.test(url);
            var hasColon = /\:/.test(url);
            delimiter = hasColon ? (hasQuestionMark ? "&:" : "?:") : (hasQuestionMark ? "&" : "?");
            newUrl = newUrl + delimiter + param + "=" + paramsObject[param];
        } else if (match) {
            delimiter = match[0].charAt(0);
            newUrl = newUrl.replace(re, delimiter + param + "=" + paramsObject[param]);
        } else {
            console.error("Parameter", "'" + param + "'", "Does not exist in url: ", originalUrl);
            console.error("To add these parameters to this url please change your method call to: replaceParam([Object], [Boolean=true])")
        }
    })

    return newUrl;
}

// build and return an object from query string
function getQueryObject(qryStr) {
    if (!qryStr) return null;

    var nvPairs = qryStr.replace(/(^\?)/ig, '').split('&').map(function (p) {
        return p.split('=');
    });
    return nvPairs.reduce(function (obj, pair) {
        var sval = decodeURIComponent(pair[1]);
        var newObj = new Object();
        newObj[pair[0]] = sval ? sval.split(',') : [];
        return { ...obj, ...newObj };
        //return { ...obj, [key]: value };    // NOTE: spread operator has not worked on Edge
    }, {});
}

function setMarketId(setMarketInfoUrl, marketId) {
    const formData = new FormData();
    formData.append("marketId", marketId);

    var setMarketAjaxRequest = {
        url: setMarketInfoUrl,
        type: "POST",
        success: function (response) {
            console.log("Set market Id success: " + marketId);
        },
        error: function (e) {
            console.log('Error' + e);
        },
        complete: function () {
        }
    };
    return fetch(`${setMarketAjaxRequest.url}`, {
        method: setMarketAjaxRequest.type,
        body: formData,
    }).then(res => res.json()).then(setMarketAjaxRequest.success).catch(setMarketAjaxRequest.error);
}

const AccountMenu = {
    isInited: false,
    scripts: [],
    market: null,
    currentMarketIdSlct: "#hidCurrentMarketId",
    locationLink: "#location-link",
    accountMenuInSlct: ".eds-account-menu-in",
    accountInfoUrl: "/api/account/getAccountInfo",
    setMarketInfoUrl: "/api/account/setMarketInfo",
    isLoggedIn: document.querySelector(".eds-account-menu-in")?.dataset?.username != null,
    selectBtn: null,
    marketSlct: null,
    marketList: null,
    globalMarketId: null,
    langMeta: "html",

    getCookie(name) {
        var dc = document.cookie;
        var prefix = name + "=";
        var begin = dc.indexOf("; " + prefix);
        if (begin == -1) {
            begin = dc.indexOf(prefix);
            if (begin != 0) return null;
        }
        else {
            begin += 2;
            var end = document.cookie.indexOf(";", begin);
            if (end == -1) {
                end = dc.length;
            }
        }
        return decodeURI(dc.substring(begin + prefix.length, end));
    },

    setCookie(name, value, days) {
        var expires = "";
        if (days) {
            var date = new Date();
            date.setTime(date.getTime() + (days * 24 * 60 * 60 * 1000));
            expires = "; expires=" + date.toUTCString();
        }
        document.cookie = name + "=" + (value || "") + expires + "; path=/";
    },

    deleteCookie(name) {
        document.cookie = name + '=;expires=Thu, 01 Jan 1970 00:00:01 GMT;Path=/;';
    },

    addEventListeners(element, action, callback) {
        element.addEventListener(action, callback, false);
        this.scripts.push({ action, element, callback });
    },

    selectMarket() {
        var currentMarketId = document.querySelector(this.currentMarketIdSlct)?.value;
        var selectedMarketId = this.market;
        var isLoggedIn = this.isLoggedIn;
        var base = this;

        if (selectedMarketId !== '0' && selectedMarketId != null) {

            // Find the selected market record
            var marketRecords = this.marketList.filter(function (market) {
                return market.Id === selectedMarketId;
            });
            var marketRecord = marketRecords.length ? marketRecords[0] : null;

            if (currentMarketId !== selectedMarketId) {

                // If the market has site links, redirect to the first site link (eg: Canadian site)
                if (marketRecord && marketRecord.SiteLinks && marketRecord.SiteLinks.length) {
                    base.locationTracking(marketRecord.MarketName, "No", function () {
                        location.href = marketRecord.SiteLinks[0].Link;
                    });
                    return;
                }

                // Set slected market cookie to current page
                if (selectedMarketId) {
                    this.setCookie("UserMarket", selectedMarketId, 365);
                }

                var setMarketInfoUrl = this.setMarketInfoUrl;

                // If latest news page is being opened, add the selected market id to its Advanced filter options.
                if (document.querySelectorAll(".filtered-contents-page").length) {
                    var newLocs = [this.globalMarketId];

                    // update the query with the selected marketId
                    if (!newLocs.includes(selectedMarketId)) {
                        newLocs.push(selectedMarketId);
                    }

                    // build query from the valued filters
                    var newHref = location.href.replaceParam({ locs: newLocs.join(",") });
                    this.locationTracking(marketRecord.MarketName,
                        "No",
                        function () {
                        });
                    if (isLoggedIn) {
                        setMarketId(setMarketInfoUrl, selectedMarketId).then(function () {
                            location.href = newHref;
                        });
                    } else {
                        location.href = newHref;
                    }
                } else {
                    this.locationTracking(marketRecord.MarketName, "No", function () {
                        // Refresh page
                        if (isLoggedIn) {
                            setMarketId(setMarketInfoUrl, selectedMarketId).then(function () {
                                location.reload();
                            });
                        } else {
                            location.reload();
                        }
                    });
                }
            }
        }
    },

    updateMarket(event) {
        this.market = event.target.value;
        var base = this;

        var marketRecords = this.marketList.filter(function (marketItem) {
            return marketItem.Id === base.market;
        });

        if (marketRecords.length) {
            var marketRecord = marketRecords[0];
            if (marketRecord.LocationLink) {
                document.querySelector(base.locationLink)?.classList.remove('hidden');
                document.querySelector(base.locationLink)?.setAttribute("href", marketRecord.LocationLink.Link);
                document.querySelector(`${base.locationLink} span`) && (document.querySelector(`${base.locationLink} span`).innerHTML = marketRecord.LocationLink.Text);
            }
            else {
                document.querySelector(base.locationLink)?.classList.add('hidden');
            }
        }
    },

    locationTracking(marketName, gotoPage, callbackFunc) {
        if (callbackFunc !== null && callbackFunc !== undefined) {
            if (window.google_tag_manager) {
                window['dataLayer'].push({
                    'event': 'selectLocation',
                    'locationSelected': marketName,
                    'locationPage': gotoPage,
                    'eventCallback': callbackFunc,
                    'eventTimeout': 2000
                });
            } else {
                callbackFunc();
            }
        } else {
            if (window.google_tag_manager) {
                window['dataLayer'].push({
                    'event': 'selectLocation',
                    'locationSelected': marketName,
                    'locationPage': gotoPage
                });
            }
        }
    },

    showMarketInfoArea() {
        var marketArea = document.getElementById('marketInfoArea');
        if (!marketArea || !this.selectBtn) return;
    },
    async init() {
        this.selectBtn = document.getElementById('select-market');
        this.marketSlct = document.getElementById('global-dropdown');
        if (!this.selectBtn || !this.marketSlct) {
            return;
        }
        this.internalInit().catch(() => {});

    },

    internalInit() {
        return new Promise((resolve, reject) => {
            this.addEventListeners(this.selectBtn, 'click', (event) => { this.selectMarket(event); });
            this.addEventListeners(this.marketSlct, 'change', (event) => { this.updateMarket(event); });
            // Initialize market dropdown
            var base = this;
            var ajaxOptions = {
                url: "/api/getAllMarkets",
                async: true,
                type: "GET",
                data: {
                    lang: document.querySelector(`${base.langMeta}`)?.getAttribute('lang') || '',
                    host: window.location.host
                },
                dataType: 'json',
                success: function success(response) {
                    var marketSelectElem = base.marketSlct;
                    base.marketList = response;
                    if (response != null && response.length > 0) {

                        var optionsStr = '';
                        const locationButton = document.querySelector('.account-menu-selector');
                        const initMarket = () => {
                            locationButton.removeEventListener('click', initMarket)
                            response.forEach(function (optionItem) {
                                optionsStr += `<option value="${optionItem.Id}">${optionItem.MarketName}</option>`;
                            });
                            marketSelectElem.innerHTML = optionsStr;

                            // Set global market Id for the component
                            var globalMarkets = base.marketList.filter(function (marketItem) {
                                return marketItem.IsGlobalMarket;
                            });
                            if (globalMarkets.length) {
                                base.globalMarketId = globalMarkets[0].Id;
                            }

                            // Preselect the current market
                            var currentMarketId = document.querySelector(base.currentMarketIdSlct)?.value;
                            marketSelectElem.value = currentMarketId;
                            base.market = currentMarketId;

                            // Get selected markets
                            var marketRecords = base.marketList.filter(function (marketItem) {
                                return marketItem.Id === currentMarketId;
                            });

                            // show location link if market existed
                            if (marketRecords.length) {
                                var marketRecord = marketRecords[0];
                                if (marketRecord.LocationLink) {
                                    document.querySelector(base.locationLink)?.classList.remove('hidden');
                                    document.querySelector(base.locationLink)?.setAttribute("href", marketRecord.LocationLink.Link);
                                    document.querySelector(`${base.locationLink} span`) && (document.querySelector(`${base.locationLink} span`).innerHTML = marketRecord.LocationLink.Text);
                                }
                            }
                            else {
                                // Set global-dropdown to global when option is miss (tag page was deleted)
                                base.market = base.globalMarketId;
                                document.querySelector(base.currentMarketIdSlct) && (document.querySelector(base.currentMarketIdSlct).value = base.globalMarketId);
                                base.selectMarket();
                                marketSelectElem.value = base.globalMarketId;
                            }

                            // If current market cookie is not equal the one printed on the page, reset it.
                            var marketCookie = base.getCookie("UserMarket");
                            if (marketCookie !== currentMarketId) {
                                base.setCookie("UserMarket", currentMarketId, 365);
                            }
                            
                            // Enable the market select button
                            base.selectBtn && (base.selectBtn.disabled = false);
                        }

                        // render market selector only when user click open dropdown to recude dom change on loaded page
                        if (locationButton) {
                            locationButton.addEventListener('click', initMarket)
                        }

                        var currentMarketId = document.querySelector(base.currentMarketIdSlct)?.value;
                        base.market = currentMarketId;

                        // If current market cookie is not equal the one printed on the page, reset it.
                        var marketCookie = base.getCookie("UserMarket");
                        if (marketCookie !== currentMarketId) {
                            base.setCookie("UserMarket", currentMarketId, 365);
                        }

                    }
                    resolve(true);
                },
                error: function error(e) {
                    reject(JSON.stringify(e))
                    console.log('Error: ' + JSON.stringify(e));
                },
                complete: function complete() {
                }
            };

            fetch(`${ajaxOptions.url}?land=${ajaxOptions.data.lang}&host=${ajaxOptions.data.host}`).then(res => res.json()).then(ajaxOptions.success).catch(ajaxOptions.error);
            // append & show market selector for logout users
            this.showMarketInfoArea();
        })

    },

    destroy() {
        this.scripts.forEach(({ action, element, callback }) => {
            element.removeEventListener(action, callback);
        });
    },
};

export default AccountMenu;