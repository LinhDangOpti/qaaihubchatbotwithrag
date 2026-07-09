using EPiServer.Framework.Localization;
using EPiServer.Validation;
using Ericsson.Core.Models.Blocks;
using System.Collections.Generic;
using EPiBootstrapArea;

namespace Ericsson.Core.Business.Validations
{
    /// <summary>
    /// Validation for Container Block
    /// </summary>
    public class ContainerBlockValidation : IValidate<ContainerBlock>
    {
        public IEnumerable<ValidationError> Validate(ContainerBlock instance)
        {
            if (instance.FirstColumn.IsNullOrEmpty() && instance.SecondColumn.IsNullOrEmpty())
            {
                yield return new ValidationError
                {
                    ErrorMessage = LocalizationService.Current.GetString("/validations/containerblock/empty_column"),
                    Severity = ValidationErrorSeverity.Error,
                    PropertyName = nameof(instance.FirstColumn),
                    ValidationType = ValidationErrorType.AttributeMatched
                };
            }
        }

    }
}