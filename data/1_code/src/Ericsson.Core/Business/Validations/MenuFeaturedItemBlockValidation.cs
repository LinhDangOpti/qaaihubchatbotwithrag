using System.Collections.Generic;
using EPiServer.Core;
using EPiServer.Validation;
using Ericsson.Core.Models.Blocks;

namespace Ericsson.Core.Business.Validations;

public class MenuFeaturedItemBlockValidation : IValidate<MenuFeaturedItemBlock>
{
    public IEnumerable<ValidationError> Validate(MenuFeaturedItemBlock instance)
    {
        if (string.IsNullOrWhiteSpace(instance.Heading))
        {
            yield return new ValidationError
            {
                ErrorMessage = Global.ValidationMessageHelper.PropertyRequired("Heading"),
                PropertyName = nameof(instance.Heading),
                Severity = ValidationErrorSeverity.Error,
                ValidationType = ValidationErrorType.AttributeMatched
            };
        }
        
        if (string.IsNullOrWhiteSpace(instance.Text))
        {
            yield return new ValidationError
            {
                ErrorMessage = Global.ValidationMessageHelper.PropertyRequired("Preamble"),
                PropertyName = nameof(instance.Text),
                Severity = ValidationErrorSeverity.Error,
                ValidationType = ValidationErrorType.AttributeMatched
            };
        }
        
        if (ContentReference.IsNullOrEmpty(instance.MainImage))
        {
            yield return new ValidationError
            {
                ErrorMessage = Global.ValidationMessageHelper.PropertyRequired("Image"),
                PropertyName = nameof(instance.MainImage),
                Severity = ValidationErrorSeverity.Error,
                ValidationType = ValidationErrorType.AttributeMatched
            };
        }
        
        if (instance.Link == null)
        {
            yield return new ValidationError
            {
                ErrorMessage = Global.ValidationMessageHelper.PropertyRequired("Link"),
                PropertyName = nameof(instance.Link),
                Severity = ValidationErrorSeverity.Error,
                ValidationType = ValidationErrorType.AttributeMatched
            };
        }
    }
}