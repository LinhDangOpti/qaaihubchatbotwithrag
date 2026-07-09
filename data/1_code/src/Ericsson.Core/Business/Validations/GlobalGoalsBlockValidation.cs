using EPiServer.Find.Helpers;
using EPiServer.Framework.Localization;
using EPiServer.Validation;
using Ericsson.Core.Models.Blocks;
using System.Collections.Generic;
using System.Linq;

namespace Ericsson.Core.Business.Validations
{
    /// <summary>
    /// Validation for Global Goals Block
    /// </summary>
    public class GlobalGoalsBlockValidation : IValidate<GlobalGoalsBlock>
    {
        public IEnumerable<ValidationError> Validate(GlobalGoalsBlock instance)
        {
            if (instance != null)
            {
                //Goal should not be empty
                if (instance.Goals == null || !instance.Goals.Any())
                {
                    yield return new ValidationError
                    {
                        ErrorMessage = string.Format(LocalizationService.Current.GetString("/validations/globalgoalsblock/required"), "Goals"),
                        Severity = ValidationErrorSeverity.Error,
                        PropertyName = nameof(instance.Goals),
                        ValidationType = ValidationErrorType.AttributeMatched
                    };
                }

                if (instance.Goals != null && instance.Goals.Any())
                {
                    var distinctItems = instance.Goals.DistinctByImpl(i => i.Type);

                    //Can't add duplicated items
                    if (distinctItems.Count() != instance.Goals.Count)
                    {
                        yield return new ValidationError
                        {
                            ErrorMessage = LocalizationService.Current.GetString("/validations/globalgoalsblock/uniquegoal"),
                            Severity = ValidationErrorSeverity.Error,
                            PropertyName = nameof(instance.Goals),
                            ValidationType = ValidationErrorType.AttributeMatched
                        };
                    }

                    //Maximum is 5 items
                    if (instance.Goals.Count > 5)
                    {
                        yield return new ValidationError
                        {
                            ErrorMessage = LocalizationService.Current.GetString("/validations/globalgoalsblock/required"),
                            Severity = ValidationErrorSeverity.Error,
                            PropertyName = nameof(instance.Goals),
                            ValidationType = ValidationErrorType.AttributeMatched
                        };
                    }
                }
            }
        }
    }
}