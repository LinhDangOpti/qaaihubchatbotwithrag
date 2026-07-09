using System.Collections.Generic;
using EPiServer.Framework.Localization;
using EPiServer.Validation;
using Ericsson.Core.Models.Blocks;

namespace Ericsson.Core.Business.Validations
{
    /// <summary>
    /// Validation for Area chart block because XhtmlString property doesn't work with Required attribute
    /// </summary>
    public class AreaChartBlockValidation : IValidate<AreaChartBlock>
    {
        public IEnumerable<ValidationError> Validate(AreaChartBlock instance)
        {
            if (instance != null)
            {
                if (instance.InputChartParameters == null || string.IsNullOrEmpty(instance.InputChartParameters.ToString()))
                {
                    yield return new ValidationError
                    {
                        ErrorMessage = string.Format(LocalizationService.Current.GetString("/validations/required"), "Input chart parameters"),
                        PropertyName = nameof(instance.InputChartParameters),
                        ValidationType = ValidationErrorType.AttributeMatched,
                        Severity = ValidationErrorSeverity.Error,
                    };
                }
            }
        }
    }
}