using EPiServer.Framework.Localization;
using EPiServer.Validation;
using Ericsson.Core.Models.Pages;
using System.Collections.Generic;
namespace Ericsson.Core.Business.Validations
{
    public class SpeakerPageValidation : IValidate<SpeakerPage>
    {

        public IEnumerable<ValidationError> Validate(SpeakerPage instance)
        {
            if (instance.Image != null && string.IsNullOrWhiteSpace(instance.ImageAltText))
            {
                yield return new ValidationError
                {
                    ErrorMessage = LocalizationService.Current.GetString("/validations/alttext/required"),
                    Severity = ValidationErrorSeverity.Error,
                    PropertyName = nameof(instance.ImageAltText),
                    ValidationType = ValidationErrorType.AttributeMatched
                };
            }
        }
    }
}