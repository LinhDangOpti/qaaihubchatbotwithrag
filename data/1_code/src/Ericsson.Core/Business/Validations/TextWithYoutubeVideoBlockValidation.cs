using EPiServer.Core;
using EPiServer.Framework.Localization;
using EPiServer.Validation;
using Ericsson.Core.Models.Blocks;
using System.Collections.Generic;

namespace Ericsson.Core.Business.Validations
{
    /// <summary>
    /// Validation for Text With Youtube Video block
    /// </summary>
    public class TextWithYoutubeVideoBlockValidation : IValidate<TextWithYoutubeVideoBlock>
    {
        public IEnumerable<ValidationError> Validate(TextWithYoutubeVideoBlock instance)
        {
            if (instance != null)
            {
                if (!ContentReference.IsNullOrEmpty(instance.ThumbnailImage) && string.IsNullOrWhiteSpace(instance.AltText))
                {
                    yield return new ValidationError
                    {
                        ErrorMessage = LocalizationService.Current.GetString("/validations/alttext/required"),
                        Severity = ValidationErrorSeverity.Error,
                        PropertyName = nameof(instance.AltText),
                        ValidationType = ValidationErrorType.AttributeMatched
                    };
                }
            }
        }
    }
}