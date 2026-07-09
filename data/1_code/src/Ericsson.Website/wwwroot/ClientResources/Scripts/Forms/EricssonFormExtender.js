//Init custom epiform for Ericsson site. All validators, extensions, utils... will be defined in here
(function ($) {

    var _utilsSvc = epi.EPiServer.Forms.Utils,

        uploadFileNameValidate = function (fieldName, fieldValue, validatorMetaData) {
            if (fieldValue && fieldValue.length > 0) {
                const files = Array.from(fieldValue);
                let isValid = true;

                files.forEach(function (file) {
                    const fileName = _getFileNameWithoutExtension(file.name);

                    if (fileName) {
                        isValid = /^[a-zA-Z0-9\-_. ]+$/.test(fileName);

                        if (!isValid) {
                            return isValid;
                        }
                    }
                });

                return {
                    isValid: isValid,
                    message: validatorMetaData.model.message
                };
            }

            return {
                isValid: true
            };
        },

        _getFileNameWithoutExtension = function (fileName) {
            if (!fileName)
                return null;

            return fileName.replace(/\.[^/.]+$/, '');
        }

    $.extend(true, epi.EPiServer.Forms, {
        Validators: {
            "Ericsson.Core.Models.Blocks.Forms.Validators.UploadFileNameValidator": uploadFileNameValidate
        }
    });

    if (typeof $$epiforms !== 'undefined') {
        $$epiforms(document).ready(function init() {

            /**
             * The business requires the AllowedFileType validator to support HTML content
             * in the file description.  This necessitates parsing the HTML to plain text
             * for storage/validation purposes.  The code below performs this parsing.
             */
            $$epiforms(".EPiServerForms").on("formsStepValidating", function (event, param1, param2) {

                $('.EPiServerForms .Form__Element__ValidationError').each(function () {
                    const rawHtml = $(this).html();
                    const decodedHtml = $('<textarea/>').html(rawHtml).text();
                    $(this).html(decodedHtml);

                    //Add extras extension to tooltip in case the site is not restarted yet
                    const extensionTooltipContainerList = $(this).find('.tooltip-box');

                    if (extensionTooltipContainerList.length > 0) {
                        const $MainBody = $(event.currentTarget).find(".Form__MainBody");

                        if ($MainBody) {
                            const ericssonUploadFileType = $MainBody.data("ericsson-upload-file-type-blacklist");

                            if (ericssonUploadFileType) {
                                extensionTooltipContainerList.each(function (index, element) {
                                    element.innerHTML = updateExtensionList(element.innerHTML, ericssonUploadFileType);
                                })
                            }
                        }
                    }
                });

            });


            /**
             * Updating RestrictedUploadFileTypes in the site settings normally requires a site restart.
             * This code implements client-side validation to avoid the need for a restart.
             */
            $(".EPiServerForms").on("formsSetupCompleted", function (event) {
                let defaultBlacklist = epi.EPiServer.Forms.UploadExtensionBlackList;

                const $MainBody = $(event.currentTarget).find(".Form__MainBody");

                if ($MainBody) {
                    const ericssonUploadFileType = $MainBody.data("ericsson-upload-file-type-blacklist");

                    if (ericssonUploadFileType) {
                        epi.EPiServer.Forms.UploadExtensionBlackList = updateExtensionList(defaultBlacklist, ericssonUploadFileType);
                    }
                }
            });

            /**
             * FormSelection elements only post the selected option's value to the server.
             * This handler snapshots the selected option display text(s) for every
             * <select> field when submission starts, then performs a one-shot intercept
             * of the next XHR send to append the labels directly into the FormData
             * payload as "__field_XXXX_TempData" entries.
             */
            $(".EPiServerForms").on("formsStartSubmitting", function (event) {
                const $formContainer = $(event.currentTarget);

                // Snapshot label data keyed by the TempData field name
                const labelMap = {};
                $formContainer.find("select[name^='__field_']").each(function () {
                    const $select = $(this);
                    const fieldName = $select.attr("name");
                    const selectedTexts = $select.find("option:selected").map(function () {
                        return $(this).text().trim();
                    }).get().join(",");
                    labelMap[fieldName + "_TempData"] = selectedTexts;
                });

                if (Object.keys(labelMap).length === 0) return;

                // One-shot XHR intercept: injects label data into the FormData of the
                // very next send, then immediately restores the original implementation.
                const originalSend = XMLHttpRequest.prototype.send;
                XMLHttpRequest.prototype.send = function (body) {
                    XMLHttpRequest.prototype.send = originalSend; // restore before calling
                    if (body instanceof FormData) {
                        Object.keys(labelMap).forEach(function (key) {
                            body.append(key, labelMap[key]);
                        });
                    }
                    originalSend.call(this, body);
                };
            });
        });

        function updateExtensionList(defaultStr, extrasStr) {

            const existing = defaultStr.split(',');

            const extras = extrasStr
                .replace('.', '')
                .replace(' ', '')
                .split(',');

            const set = new Set(existing);

            extras.forEach(ext => {
                if (!set.has(ext)) {
                    set.add(ext);
                }
            });

            return Array.from(set).sort().join(',');
        }
    }

})($$epiforms || $)