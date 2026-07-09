(function ($) {
    var _utilsSvc = epi.EPiServer.Forms.Utils,
        originalGetCustomElementValue = epi.EPiServer.Forms.Extension.getCustomElementValue;

    $(".EPiServerForms").on("formsReset formsNavigationPrevStep", function (event) {
        resetRecaptchaElements(event.target);
    });

    $(".EPiServerForms").on("formsStepValidating", function (event) {
        if (event.isValid == true) {
            return;
        }
        // reset reCAPTCHA element if validation failed
        resetRecaptchaElements(event.target);
    });

    $(".EPiServerForms").on("formsSubmitted", function (event) {
        if (event.isSuccess == false) {
            resetRecaptchaElements(event.target);
        }
    });

    // reset reCAPTCH elements in target form
    function resetRecaptchaElements(target) {

        var reCaptchaElements = $(".FormRecaptcha", target);
        $.each(reCaptchaElements, function (index, element) {
            const $widget = $('input[name="cf-turnstile-response"]', element);
            if ($widget !== undefined && $widget.length > 0 && $widget[0].id !== undefined && turnstile) {
                turnstile.reset($widget[0].id.replace("_response", ""));
            }
        });
    };

    var extensions = {
        Validators: {
            "Ericsson.Core.Models.Blocks.Forms.Validators.RecaptchaValidator":
                function (fieldName, fieldValue, validatorMetaData) {
                    return {
                        isValid: fieldValue && fieldValue.length > 0,
                        message: validatorMetaData.model.message
                    };
                }
        },
        Extension: {
            // OVERRIDE, process to get value from CF Turnstile element
            getCustomElementValue: function ($element) {

                if ($element.hasClass("FormRecaptcha")) {
                    // for recaptcha element
                    const $widget = $('input[name="cf-turnstile-response"]', $element);
                    if ($widget !== undefined && $widget.length > 0 && $widget[0].id !== undefined && turnstile) {
                        return turnstile.getResponse($widget[0].id.replace("_response", ""));
                    } else {
                        return null;
                    }
                }

                // if current element is not our job, let others process
                return originalGetCustomElementValue.apply(this, [$element]);
            }
        }
    };

    $.extend(true, epi.EPiServer.Forms, extensions);

})($$epiforms || $);

function initRecaptchaElements() {

    function onVerify($element) {
        return function () {
            return function (response) {
                if (!response || response.length == 0) {
                    return;
                };

                $element.find(".Form__Element__ValidationError").hide();

                // Handle IOS 10+ recaptcha scroll problem
                var isIOS = /iPhone|iPad|iPod/i.test(navigator.userAgent);
                if (isIOS) {
                    var destElementOffset = $element.offset().top - window.innerWidth;
                    window.scrollTo(0, destElementOffset);
                }
            }
        }($element);
    };
}