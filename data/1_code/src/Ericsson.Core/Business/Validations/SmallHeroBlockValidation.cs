using EPiServer.Core;
using EPiServer.Framework.Localization;
using EPiServer.Validation;
using Ericsson.Core.Models.Blocks;
using System.Collections.Generic;

namespace Ericsson.Core.Business.Validations
{
    /// <summary>
    /// Validation for Small Hero Block
    /// </summary>
    public class SmallHeroBlockValidation : IValidate<SmallHeroBlock>
    {
        public IEnumerable<ValidationError> Validate(SmallHeroBlock instance)
        {
            if (instance.Heading.Length > 40)
            {
                yield return new ValidationError
                {
                    ErrorMessage = LocalizationService.Current.GetString("/validations/herosection/maximumheadinglength"),
                    PropertyName = nameof(instance.Heading),
                    ValidationType = ValidationErrorType.AttributeMatched,
                    Severity = ValidationErrorSeverity.Warning,
                };
            }

            if (!string.IsNullOrWhiteSpace(instance.ButtonText) && instance.ButtonLink == null)
            {
                yield return new ValidationError
                {
                    ErrorMessage = string.Format(LocalizationService.Current.GetString("/validations/shouldnotbeempty"), "Button link"),
                    Severity = ValidationErrorSeverity.Warning,
                    PropertyName = nameof(instance.ButtonLink),
                    ValidationType = ValidationErrorType.AttributeMatched
                };
            }

            if (string.IsNullOrWhiteSpace(instance.ButtonText) && instance.ButtonLink != null)
            {
                yield return new ValidationError
                {
                    ErrorMessage = string.Format(LocalizationService.Current.GetString("/validations/shouldnotbeempty"), "Button text"),
                    Severity = ValidationErrorSeverity.Warning,
                    PropertyName = nameof(instance.ButtonText),
                    ValidationType = ValidationErrorType.AttributeMatched
                };
            }

            if (!ContentReference.IsNullOrEmpty(instance.BackgroundImage) && string.IsNullOrWhiteSpace(instance.AltText))
            {
                yield return new ValidationError
                {
                    ErrorMessage = LocalizationService.Current.GetString("/validations/alttext/required"),
                    Severity = ValidationErrorSeverity.Error,
                    PropertyName = nameof(instance.AltText),
                    ValidationType = ValidationErrorType.AttributeMatched
                };
            }

            if (!string.IsNullOrWhiteSpace(instance.Preamble) && instance.Preamble.Length > 110)
            {
                yield return new ValidationError
                {
                    ErrorMessage = LocalizationService.Current.GetString("/validations/smallheroblock/maximumpreamblelength"),
                    PropertyName = nameof(instance.Preamble),
                    ValidationType = ValidationErrorType.AttributeMatched,
                    Severity = ValidationErrorSeverity.Warning,
                };
            }
        }
    }
}