define([
    // dojo
    "dojo/_base/declare",
    "dojo/_base/lang",
    "dojo/Deferred",
    // epi
    "epi/dependency",
    "epi-cms/core/PermanentLinkHelper"
], function (
    // dojo
    declare,
    lang,
    Deferred,
    // epi
    dependency,
    PermanentLinkHelper
) {
        var extendedFormatters = {
            urlMaps: null,

            setUrlMappings: function (urlMappings) {
                urlMaps = urlMappings || {};
            },

            urlFormatter: function (value) {
                if (!value) {
                    return null;
                }

                if (!urlMaps[value]) {
                    return value;
                }

                return urlMaps[value].url;
            },

            getContentName: function (value) {
                if (!value) {
                    return null;
                }

                if (!urlMaps[value]) {
                    return value;
                }

                return urlMaps[value].contentName;
            },

            getContentUrlByPermanentLink: function (link) {
                var def = new Deferred();

                if (urlMaps && urlMaps[link]) {
                    def.resolve();
                    return def.promise;
                }

                dojo.when(PermanentLinkHelper.getContent(link), function (contentData) {
                    if (contentData) {
                        urlMaps[link] = { url: contentData.publicUrl, contentName: contentData.name};
                    } else {
                        // Probably an external link.
                        urlMaps[link] = { url: link, contentName: '' };
                    }
                    def.resolve();
                });

                return def.promise;
            },

            getContentUrlByContentLink: function (contentLink) {
                var def = new Deferred();

                if (urlMaps[contentLink]) {
                    def.resolve();
                    return def.promise;
                }

                this._getContentByContentLink(contentLink, function (contentData) {
                    if (contentData) {
                        urlMaps[link] = { url: contentData.publicUrl, contentName: contentData.name };
                    }
                    def.resolve();
                });

                return def.promise;
            },

            _getContentByContentLink: function (contentLink, callback) {
                if (!contentLink) {
                    return null;
                }

                var registry = dependency.resolve("epi.storeregistry");
                var store = registry.get("epi.cms.content.light");
                var contentData;

                dojo.when(store.get(contentLink), function (returnValue) {
                    contentData = returnValue;
                    callback(contentData);
                });

                return contentData;
            }
        }

        return extendedFormatters;
    });