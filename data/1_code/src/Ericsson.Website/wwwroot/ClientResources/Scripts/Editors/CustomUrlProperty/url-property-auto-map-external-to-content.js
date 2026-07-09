define([
    "dojo/_base/declare",
    "dojo/when",
    "epi-cms/widget/UrlSelector",
    "epi-cms/core/PermanentLinkHelper",
], function (
    declare,
    when,
    UrlSelector,
    PermanentLinkHelper,
) {

    return declare([UrlSelector], {
        _setValue: function (value) {
            this.inherited(arguments);
            if (value?.startsWith("http")) {
                let mappedUrlValue = new URL(value);
                const remainingSearchParams = mappedUrlValue.search;
                mappedUrlValue.search = '';
                when(PermanentLinkHelper.getContent(value)).then((content) => {
                    if (content) {
                        mappedUrlValue.searchParams.set('epslanguage', content.currentLanguageBranch?.languageId ?? 'en');
                    }
                    if (remainingSearchParams) {
                        mappedUrlValue.searchParams.set('epsremainingpath', remainingSearchParams);
                    }
                    this.value = content.permanentLink + mappedUrlValue.search;
                });

            }
        },
    });
});