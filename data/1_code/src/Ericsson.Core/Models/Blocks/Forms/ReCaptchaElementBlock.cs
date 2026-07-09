using EPiServer.Core;
using EPiServer.DataAbstraction;
using EPiServer.DataAnnotations;
using EPiServer.Forms.Core;
using EPiServer.Forms.Core.Models.Internal;
using EPiServer.Forms.Helpers.Internal;
using EPiServer.Forms.Implementation.Elements.BaseClasses;
using EPiServer.ServiceLocation;
using Ericsson.Core.Models.Blocks.Forms.Validators;
using Ericsson.Core.Services.Interfaces.Configuration;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using static Ericsson.Core.Global;

namespace Ericsson.Core.Models.Blocks.Forms
{
    /// <summary>
    /// Captcha element using Goolge reCAPTCHA. This element requires js, in non-js mode the validation will be failed.
    /// For get site key and secret key go to: https://www.google.com/recaptcha/admin#list and register your site.
    /// </summary>
    [ContentType(GUID = "2E7E4A24-8C8D-4C98-9E81-D22534C63542",
        DisplayName = "reCAPTCHA element",
        Description = "Provides Google's reCAPTCHA protection against bots.",
        GroupName = "Custom Elements", Order = 2910)]
    [SiteImageUrl(StaticGraphicsFolderPath + "recaptcha-icon.png")]
    public class RecaptchaElementBlock : ValidatableElementBlockBase, IExcludeInSubmission, IViewModeInvisibleElement
    {
        #region IElementValidateable implement

        /// <summary>
        /// Always use CaptchaValidator to validate this element
        /// <remarks>hide from EditView</remarks>
        /// </summary>
        [Display(GroupName = TabGroupNames.Content, Order = -5000)]
        [ScaffoldColumn(false)]
        public override string Validators
        {
            get
            {
                var captchaValidator = typeof(RecaptchaValidator).FullName;
                var validators = this.GetPropertyValue(content => content.Validators);
                if (string.IsNullOrEmpty(validators))
                {
                    return captchaValidator;
                }
                else
                {
                    return string.Concat(validators, EPiServer.Forms.Constants.RecordSeparator, captchaValidator);
                }
            }
            set
            {
                this.SetPropertyValue(content => content.Validators, value);
            }
        }

        /// <inheritdoc />
        public override object GetSubmittedValue()
        {
            var context = _httpContextAccessor.Service.HttpContext;
            if (context?.Request.Method == "POST")
            {
                return context.Request.Form[Content.GetElementName()];
            }

            return context?.Request.Query[Content.GetElementName()];
        }

        #endregion

        [Ignore]
        public override string Label
        {
            get { return base.Label; }
            set { base.Label = value; }
        }

        [Ignore]
        public override string Description
        {
            get { return base.Description; }
            set { base.Description = value; }
        }

        /// <inheritdoc />
        public override string EditViewFriendlyTitle
        {
            get
            {
                var settingRepo = ServiceLocator.Current.GetInstance<ISettingRepository>();
                var siteSettings = settingRepo.SiteSettings;
                var siteKey = siteSettings?.ReCaptchaPublicKey;
                var secret = siteSettings?.ReCaptchaSecretKey;

                var friendlyTitle = string.IsNullOrEmpty(siteKey) || string.IsNullOrEmpty(secret) ? $"{base.EditViewFriendlyTitle}: ({LocalizationService.GetString("/episerver/forms/editview/notconfigured")})"
                    : LocalizationService.GetString("/recaptchaelementblock/requirejs");
                return friendlyTitle;
            }
        }

        /// <summary>Get validation message for non-js mode</summary>
        /// <returns></returns>
        public override string GetErrorMessage()
        {
            var str = string.Empty;
            var context = _httpContextAccessor.Service.HttpContext;
            if (context != null)
            {
                var source = context.Items.Keys.Contains("__ValidationValidationInfo")
                    ? context.Items["__ValidationValidationInfo"] as IEnumerable<ValidationInfo> : null;
                var validationInfo = source?.FirstOrDefault(o => o.InvalidElementName.Equals(this.FormElement.ElementName));
                if (validationInfo != null)
                    str = validationInfo.ValidationMessage;
            }
            
            return str;
        }

        public override void SetDefaultValues(ContentType contentType)
        {
            base.SetDefaultValues(contentType);
            this.Content.Name = "ReCAPTCHA element";
        }
    }
}
