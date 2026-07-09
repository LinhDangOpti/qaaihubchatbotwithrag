using System.Collections.Generic;
using EPiServer.Core;
using EPiServer.Framework.Localization;
using EPiServer.Validation;
using Ericsson.Core.Models.Interfaces;

namespace Ericsson.Core.Business.Validations
{
    /// <summary>
    /// Check required for main image property
    /// </summary>
    public class MainImageValidation : IValidate<IHasMainImage>
    {
        public IEnumerable<ValidationError> Validate(IHasMainImage instance)
        {
            if (!ContentReference.IsNullOrEmpty(instance.MainImage) && string.IsNullOrWhiteSpace(instance.AltText))
            {
                var resourceKey = "/validations/alttext/required";
                if (instance is PageData)
                    resourceKey = "/validations/alttext/requiredinpage";

                yield return new ValidationError
                {
                    ErrorMessage = LocalizationService.Current.GetString(resourceKey),
                    PropertyName = nameof(instance.AltText),
                    Severity = ValidationErrorSeverity.Error,
                    ValidationType = ValidationErrorType.AttributeMatched
                };
            }
        }
    }
}