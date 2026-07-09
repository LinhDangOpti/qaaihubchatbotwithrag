using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Reflection;
using EPiServer.Core;
using EPiServer.Framework.Localization;
using EPiServer.Validation;
using Ericsson.Core.Models.Blocks;

namespace Ericsson.Core.Business.Validations;

public class PromoBlockValidation : IValidate<PromoBlock>
{
    public IEnumerable<ValidationError> Validate(PromoBlock instance)
    {
        if (ContentReference.IsNullOrEmpty(instance.BackgroundImage))
        {
            yield return new ValidationError
            {
                ErrorMessage = Global.ValidationMessageHelper.PropertyRequired("Image"),
                Severity = ValidationErrorSeverity.Error,
                PropertyName = nameof(instance.BackgroundImage),
                ValidationType = ValidationErrorType.AttributeMatched
            };
        }
        
        if (string.IsNullOrWhiteSpace(instance.AltText))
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