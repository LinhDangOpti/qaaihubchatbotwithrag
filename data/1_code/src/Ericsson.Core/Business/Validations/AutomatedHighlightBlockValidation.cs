using EPiServer.Validation;
using Ericsson.Core.Models.Blocks;
using System.Collections.Generic;
using System.Linq;
using EPiServer.Framework.Localization;

namespace Ericsson.Core.Business.Validations
{
    /// <summary>
    /// Validation for bar chart block because XhtmlString property doesn't work with Required attribute
    /// </summary>
    public class AutomatedHighlightBlockValidation : IValidate<AutomatedHighlightBlock>
    {
        public IEnumerable<ValidationError> Validate(AutomatedHighlightBlock instance)
        {
            if (instance.WordCloudList?.Any() != true)
            {
                yield break;
            }

            if (instance.WordCloudList.Count() > 10)
            {
                yield return new ValidationError
                {
                    ErrorMessage = LocalizationService.Current.GetString("/validations/automatedHighlightBlock/limitNumberOfWordCloud"),
                    PropertyName = nameof(instance.WordCloudList),
                    ValidationType = ValidationErrorType.AttributeMatched,
                    Severity = ValidationErrorSeverity.Error,
                };
            }
        }
    }
}