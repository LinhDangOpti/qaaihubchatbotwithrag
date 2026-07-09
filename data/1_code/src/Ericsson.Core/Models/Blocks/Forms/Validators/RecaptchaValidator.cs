using EPiServer.Forms.Core.Validation;
using EPiServer.Forms.Implementation.Validation;
using EPiServer.ServiceLocation;
using Ericsson.Core.Services.Interfaces.Configuration;
using Ericsson.Core.WebApi.Interfaces;

namespace Ericsson.Core.Models.Blocks.Forms.Validators
{
    /// <summary>
    /// Validator for validate Recaptcha element.
    /// </summary>
    public class RecaptchaValidator : InternalElementValidatorBase
    {
        /// <inheritdoc />
        public override bool? Validate(IElementValidatable targetElement)
        {
            // NOTE: when run in none-js mode, the recaptcha element value will be null and validation failed.
            var submittedValue = targetElement.GetSubmittedValue().ToString();
            if (string.IsNullOrEmpty(submittedValue))
            {
                return false;
            }

            var recaptchaElment = targetElement as RecaptchaElementBlock;
            if (recaptchaElment == null)
            {
                return false;
            }

            var apiHelper = ServiceLocator.Current.GetInstance<IApiHelper>();

            var settingRepo = ServiceLocator.Current.GetInstance<ISettingRepository>();
            var siteSettings = settingRepo.SiteSettings;

            var reCaptchaResponse = apiHelper.ValidateCaptcha(Global.CaptchaVerifyEndpoint, siteSettings?.ReCaptchaSecretKey, submittedValue);

            return reCaptchaResponse is { Success: true };
        }
    }
}
