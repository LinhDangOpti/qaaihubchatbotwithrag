using EPiServer.Framework.Localization;
using EPiServer.Validation;
using Ericsson.Core.Models.Blocks;
using System.Collections.Generic;

namespace Ericsson.Core.Business.Validations
{
    /// <summary>
    /// Validation for Highlighted Teaser Block
    /// </summary>
    public class HighlightedTeaserValidation : IValidate<HighlightedTeaserBlock>
    {
        public IEnumerable<ValidationError> Validate(HighlightedTeaserBlock instance)
        {
            if (instance?.Link != null && string.IsNullOrWhiteSpace(instance.LinkText))
            {
                yield return new ValidationError
                {
                    ErrorMessage = LocalizationService.Current.GetString("/validations/highlightedteaserblock/buttontitlerequired"),
                    PropertyName = nameof(instance.LinkText),
                    Severity = ValidationErrorSeverity.Warning,
                    ValidationType = ValidationErrorType.AttributeMatched
                };
            }

            if (instance?.Link == null && !string.IsNullOrWhiteSpace(instance?.LinkText))
            {
                yield return new ValidationError
                {
                    ErrorMessage = LocalizationService.Current.GetString("/validations/highlightedteaserblock/buttonlinkrequired"),
                    PropertyName = nameof(instance.Link),
                    Severity = ValidationErrorSeverity.Warning,
                    ValidationType = ValidationErrorType.AttributeMatched
                };
            }
        }
    }
}