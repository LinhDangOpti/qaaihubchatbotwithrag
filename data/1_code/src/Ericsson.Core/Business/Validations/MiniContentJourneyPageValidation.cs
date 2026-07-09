using EPiServer.Framework.Localization;
using EPiServer.Validation;
using Ericsson.Core.Models.Blocks;
using Ericsson.Core.Models.Pages;
using System.Collections.Generic;
namespace Ericsson.Core.Business.Validations
{
    /// <summary>
    /// Validation for mini content journey block to work as required attribute
    /// </summary>
    public class MiniContentJourneyPageValidation : IValidate<MiniContentJourneyPage>
    {
        public IEnumerable<ValidationError> Validate(MiniContentJourneyPage instance)
        {
            if (!string.IsNullOrWhiteSpace(instance.ContactUsText) && instance.ContactUsUrl == null)
            {
                yield return new ValidationError
                {
                    ErrorMessage = string.Format(LocalizationService.Current.GetString("/validations/shouldnotbeempty"), "Button link"),
                    Severity = ValidationErrorSeverity.Warning,
                    PropertyName = nameof(instance.ContactUsUrl),
                    ValidationType = ValidationErrorType.AttributeMatched
                };
            }
            if (string.IsNullOrWhiteSpace(instance.ContactUsText) && instance.ContactUsUrl != null)
            {
                yield return new ValidationError
                {
                    ErrorMessage = string.Format(LocalizationService.Current.GetString("/validations/shouldnotbeempty"), "Button text"),
                    Severity = ValidationErrorSeverity.Warning,
                    PropertyName = nameof(instance.ContactUsText),
                    ValidationType = ValidationErrorType.AttributeMatched
                };
            }
        }
    }
}