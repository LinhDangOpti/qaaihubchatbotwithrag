using EPiServer.Framework.Localization;
using EPiServer.Validation;
using Ericsson.Core.Models.Blocks;
using System.Collections.Generic;
using System.Linq;

namespace Ericsson.Core.Business.Validations
{
    /// <summary>
    /// Validation for Counter Block
    /// </summary>
    public class CounterBlockValidation : IValidate<CounterBlock>
    {
        public IEnumerable<ValidationError> Validate(CounterBlock instance)
        {
            if (instance != null)
            {
                if (instance.Counters == null || !instance.Counters.Any())
                {
                    yield return new ValidationError
                    {
                        ErrorMessage = string.Format(LocalizationService.Current.GetString("/validations/shouldnotbeempty"), "Counter"),
                        PropertyName = "Counters",
                        ValidationType = ValidationErrorType.AttributeMatched,
                        Severity = ValidationErrorSeverity.Error,
                    };
                }

                if (instance.Counters != null && instance.Counters.Count > 4)
                {
                    yield return new ValidationError
                    {
                        ErrorMessage = LocalizationService.Current.GetString("/validations/counterblock/countermaxitem"),
                        PropertyName = "Counters",
                        ValidationType = ValidationErrorType.AttributeMatched,
                        Severity = ValidationErrorSeverity.Error,
                    };
                }
            }
        }
    }
}