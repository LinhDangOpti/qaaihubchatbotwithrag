using System.Collections.Generic;
using EPiServer.Core;
using EPiServer.Validation;
using Ericsson.Core.Models.Blocks;

namespace Ericsson.Core.Business.Validations;

public class TeaserWithBackgroundImageBlockValidation : IValidate<TeaserWithBackgroundImageBlock>
{
    public IEnumerable<ValidationError> Validate(TeaserWithBackgroundImageBlock instance)
    {
        if (instance == null) yield break;

        if (string.IsNullOrWhiteSpace(instance.Heading))
        {
            yield return new ValidationError
            {
                ErrorMessage = Global.ValidationMessageHelper.PropertyRequired("Heading"),
                Severity = ValidationErrorSeverity.Error,
                PropertyName = nameof(instance.Heading),
                ValidationType = ValidationErrorType.AttributeMatched
            };
        }

        if (string.IsNullOrWhiteSpace(instance.Text))
        {
            yield return new ValidationError
            {
                ErrorMessage = Global.ValidationMessageHelper.PropertyRequired("Text"),
                Severity = ValidationErrorSeverity.Error,
                PropertyName = nameof(instance.Text),
                ValidationType = ValidationErrorType.AttributeMatched
            };
        }

        if (ContentReference.IsNullOrEmpty(instance.Image))
        {
            yield return new ValidationError
            {
                ErrorMessage = Global.ValidationMessageHelper.PropertyRequired("Image"),
                Severity = ValidationErrorSeverity.Error,
                PropertyName = nameof(instance.Image),
                ValidationType = ValidationErrorType.AttributeMatched
            };
        }
        
        if (ContentReference.IsNullOrEmpty(instance.BackgroundImage))
        {
            yield return new ValidationError
            {
                ErrorMessage = Global.ValidationMessageHelper.PropertyRequired("Background image"),
                Severity = ValidationErrorSeverity.Error,
                PropertyName = nameof(instance.BackgroundImage),
                ValidationType = ValidationErrorType.AttributeMatched
            };
        }
        
        if (!ContentReference.IsNullOrEmpty(instance.Image) &&
            string.IsNullOrWhiteSpace(instance.ImageAltText))
        {
            yield return new ValidationError
            {
                ErrorMessage = Global.ValidationMessageHelper.PropertyRequired("Image alt text"),
                Severity = ValidationErrorSeverity.Error,
                PropertyName = nameof(instance.ImageAltText),
                ValidationType = ValidationErrorType.AttributeMatched
            };
        }
        
        if(instance.ButtonLink != null && string.IsNullOrEmpty(instance.ButtonLabel))
        {
            yield return new ValidationError
            {
                ErrorMessage = Global.ValidationMessageHelper.PropertyRequired("Button text"),
                Severity = ValidationErrorSeverity.Error,
                PropertyName = nameof(instance.ButtonLabel),
                ValidationType = ValidationErrorType.AttributeMatched
            };
        }
    }
}