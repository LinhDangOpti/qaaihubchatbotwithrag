using EPiServer.Framework.Localization;
using EPiServer.Validation;
using Ericsson.Core.Models.Blocks;
using System.Collections.Generic;

namespace Ericsson.Core.Business.Validations;

/// <summary>
/// Validation for ExpandingTextBlock
/// </summary>
public class ExpandingTextBlockValidation : IValidate<ExpandingTextBlock>
{
    public IEnumerable<ValidationError> Validate(ExpandingTextBlock instance)
    {
        if (instance.Text == null)
        {
            yield return new ValidationError
            {
                ErrorMessage =
                    string.Format(LocalizationService.Current.GetString("/validations/required"), "Text"),
                PropertyName = nameof(instance.Text),
                Severity = ValidationErrorSeverity.Error,
                ValidationType = ValidationErrorType.AttributeMatched
            };
        }
    }
}