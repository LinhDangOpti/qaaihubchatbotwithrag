using System.Collections.Generic;
using EPiServer.Core;
using EPiServer.Framework.Localization;
using EPiServer.Validation;
using Ericsson.Core.Models.Pages;

namespace Ericsson.Core.Business.Validations;

public class EventTopicPageValidation : IValidate<EventTopicPage>
{
    public IEnumerable<ValidationError> Validate(EventTopicPage instance)
    {
        if (!ContentReference.IsNullOrEmpty(instance.MainImage) && string.IsNullOrWhiteSpace(instance.AltText))
        {
            yield return new ValidationError
            {
                ErrorMessage = LocalizationService.Current.GetString("/validations/alttext/required"),
                Severity = ValidationErrorSeverity.Error,
                PropertyName = nameof(instance.AltText),
                ValidationType = ValidationErrorType.AttributeMatched
            };
        }
        
        if (!ContentReference.IsNullOrEmpty(instance.ListImage) && string.IsNullOrWhiteSpace(instance.ListImageAltText))
        {
            yield return new ValidationError
            {
                ErrorMessage = LocalizationService.Current.GetString("/validations/alttext/required"),
                Severity = ValidationErrorSeverity.Error,
                PropertyName = nameof(instance.ListImageAltText),
                ValidationType = ValidationErrorType.AttributeMatched
            };
        }
    }
}