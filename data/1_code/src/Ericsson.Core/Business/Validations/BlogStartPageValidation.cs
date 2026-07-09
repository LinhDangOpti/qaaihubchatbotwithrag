using EPiServer.Framework.Localization;
using EPiServer.Validation;
using Ericsson.Core.Models.Pages;
using System.Collections.Generic;

namespace Ericsson.Core.Business.Validations
{
    /// <summary>
    /// Validation for block start page
    /// </summary>
    public class BlogStartPageValidation : IValidate<BlogStartPage>
    {
        public IEnumerable<ValidationError> Validate(BlogStartPage instance)
        {
            if (instance.TimeToDisplayPopup > 0 ||
                !string.IsNullOrWhiteSpace(instance.SubscriptionText) ||
                !string.IsNullOrWhiteSpace(instance.CTAButtonText) ||
                (instance.CTAButtonLink != null && !instance.CTAButtonLink.IsEmpty()))
            {
                return ValidateSubscriptionPopupProperties(instance);
            }

            return new List<ValidationError>();
        }

        private IEnumerable<ValidationError> ValidateSubscriptionPopupProperties(BlogStartPage instance)
        {
            if (instance.TimeToDisplayPopup <= 0)
            {
                yield return new ValidationError
                {
                    ErrorMessage = string.Format(LocalizationService.Current.GetString("/validations/shouldnotbeempty"), "Time to display popup"),
                    PropertyName = "TimeToDisplayPopup",
                    ValidationType = ValidationErrorType.AttributeMatched,
                    Severity = ValidationErrorSeverity.Error,
                };
            }

            if (string.IsNullOrWhiteSpace(instance.SubscriptionText))
            {
                yield return new ValidationError
                {
                    ErrorMessage = string.Format(LocalizationService.Current.GetString("/validations/shouldnotbeempty"), "Subscription popup text"),
                    PropertyName = "SubscriptionText",
                    ValidationType = ValidationErrorType.AttributeMatched,
                    Severity = ValidationErrorSeverity.Error,
                };
            }

            if (string.IsNullOrWhiteSpace(instance.CTAButtonText))
            {
                yield return new ValidationError
                {
                    ErrorMessage = string.Format(LocalizationService.Current.GetString("/validations/shouldnotbeempty"), "CTA button text"),
                    PropertyName = "CTAButtonText",
                    ValidationType = ValidationErrorType.AttributeMatched,
                    Severity = ValidationErrorSeverity.Error,
                };
            }

            if (instance.CTAButtonLink == null || instance.CTAButtonLink.IsEmpty())
            {
                yield return new ValidationError
                {
                    ErrorMessage = string.Format(LocalizationService.Current.GetString("/validations/shouldnotbeempty"), "CTA button link"),
                    PropertyName = "CTAButtonLink",
                    ValidationType = ValidationErrorType.AttributeMatched,
                    Severity = ValidationErrorSeverity.Error,
                };
            }
        }
    }
}