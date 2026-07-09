using System.Collections.Generic;
using System.Linq;
using EPiServer.Core;
using EPiServer.Framework.Localization;
using EPiServer.Validation;
using Ericsson.Core.Models.Blocks;

namespace Ericsson.Core.Business.Validations;

/// <summary>
/// Validation for Microdata Faq block
/// </summary>
public class MicrodataFaqBlockValidation : IValidate<MicrodataFaqBlock>
{
    public IEnumerable<ValidationError> Validate(MicrodataFaqBlock instance)
    {
        if (instance.FaqItems == null || !instance.FaqItems.Any())
        {
            yield return new ValidationError
            {
                ErrorMessage = string.Format(LocalizationService.Current.GetString("/validations/microdatafaqblock/cannotbeempty")),
                Severity = ValidationErrorSeverity.Error,
                PropertyName = nameof(instance.FaqItems),
                ValidationType = ValidationErrorType.StorageValidation,
            };
        }

        if (instance.FaqItems != null && instance.FaqItems.Any())
        {
            if (instance.FaqItems.Count > 5)
            {
                yield return new ValidationError
                {
                    ErrorMessage = string.Format(LocalizationService.Current.GetString("/validations/microdatafaqblock/exceedmaximumitem")),
                    Severity = ValidationErrorSeverity.Error,
                    PropertyName = nameof(instance.FaqItems),
                    ValidationType = ValidationErrorType.StorageValidation,
                };
            }

            List<int> errorItemIndex = new List<int>();

            for (int i = 0; i < instance.FaqItems.Count; i++)
            {
                //Alt text is required if image exist
                if (!ContentReference.IsNullOrEmpty(instance.FaqItems[i].MainImage) && string.IsNullOrEmpty(instance.FaqItems[i].AltText))
                {
                    errorItemIndex.Add(i+1);
                }
            }

            if (errorItemIndex.Any())
            {
                yield return new ValidationError
                {
                    ErrorMessage = $"Item {string.Join(",", errorItemIndex)}: {string.Format(LocalizationService.Current.GetString("/validations/alttext/required"))}",
                    Severity = ValidationErrorSeverity.Error,
                    PropertyName = nameof(instance.FaqItems),
                    ValidationType = ValidationErrorType.PropertyValidation,
                };
            }
        }
    }
}