using EPiServer.Core;
using EPiServer.Framework.Localization;
using EPiServer.Validation;
using Ericsson.Core.Models.Blocks;
using System.Collections.Generic;
using Ericsson.Core.Helpers;

namespace Ericsson.Core.Business.Validations
{
    /// <summary>
    /// Validation for Simple Hero Block
    /// </summary>
    public class SimpleHeroBlockValidation : IValidate<SimpleHeroBlock>
    {
        public IEnumerable<ValidationError> Validate(SimpleHeroBlock instance)
        {
            var rows = instance.Heading.Split('\n');

            if (rows.Length > 2)
            {
                yield return new ValidationError
                {
                    ErrorMessage = LocalizationService.Current.GetString("/validations/simpleheroblock/maximumheadingrow"),
                    PropertyName = nameof(instance.Heading),
                    ValidationType = ValidationErrorType.AttributeMatched,
                    Severity = ValidationErrorSeverity.Error,
                };
            }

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

            if (instance.Links != null && !MenuHelpers.CheckInternalLinkForLinkItemCollection(instance.Links))
            {
                yield return new ValidationError
                {
                    ErrorMessage = LocalizationService.Current.GetString("/validations/simpleheroblock/invalidpage"),
                    PropertyName = nameof(instance.Links),
                    Severity = ValidationErrorSeverity.Error,
                    ValidationType = ValidationErrorType.AttributeMatched
                };
            }
        }
    }
}