using EPiServer.Framework.Localization;
using EPiServer.Validation;
using Ericsson.Core.Models.Blocks;
using System.Collections.Generic;
using System.Linq;

namespace Ericsson.Core.Business.Validations
{
    /// <summary>
    /// Validation for Counter Collection Block
    /// </summary>
    public class CounterCollectionBlockValidation : IValidate<CounterCollectionBlock>
    {
        public IEnumerable<ValidationError> Validate(CounterCollectionBlock instance)
        {
            if (instance == null)
            {
                yield break;
            }

            if (instance.Counters?.Any() != true)
            {
                yield return new ValidationError
                {
                    ErrorMessage = string.Format(LocalizationService.Current.GetString("/validations/shouldnotbeempty"),
                        nameof(instance.Counters)),
                    PropertyName = nameof(instance.Counters),
                    ValidationType = ValidationErrorType.AttributeMatched,
                    Severity = ValidationErrorSeverity.Error,
                };
            }
            else if (instance.Counters.Count > 10)
            {
                yield return new ValidationError
                {
                    ErrorMessage =
                        LocalizationService.Current.GetString("/validations/counterCollectionBlock/countermaxitem"),
                    PropertyName = nameof(instance.Counters),
                    ValidationType = ValidationErrorType.AttributeMatched,
                    Severity = ValidationErrorSeverity.Error,
                };
            }
        }
    }
}