using EPiServer.Framework.Localization;
using EPiServer.Validation;
using Ericsson.Core.Models.Blocks;
using System.Collections.Generic;
namespace Ericsson.Core.Business.Validations
{
    
    public class PopupBlockValidation : IValidate<PopupBlock>
    {
        public IEnumerable<ValidationError> Validate(PopupBlock instance)
        {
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
        }
    }
}