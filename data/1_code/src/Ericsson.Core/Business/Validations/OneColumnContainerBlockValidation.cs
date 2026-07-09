using EPiServer.Framework.Localization;
using EPiServer.Validation;
using Ericsson.Core.Models.Blocks;
using System.Collections.Generic;
namespace Ericsson.Core.Business.Validations
{
    /// <summary>
    /// Validation for Row items on OneColumnContainerBlock.
    /// </summary>
    public class OneColumnContainerBlockValidation : IValidate<OneColumnContainerBlock>
    {
        public IEnumerable<ValidationError> Validate(OneColumnContainerBlock instance)
        {
            if (instance.MainContent == null || instance.MainContent.Items.Count == 0)
            {
                yield return new ValidationError
                {
                    ErrorMessage = LocalizationService.Current.GetString("/validations/onecolumncontainerblock/atleastone"),
                    Severity = ValidationErrorSeverity.Error,
                    PropertyName = nameof(instance.MainContent),
                    ValidationType = ValidationErrorType.AttributeMatched
                };
            }
        }
    }
}