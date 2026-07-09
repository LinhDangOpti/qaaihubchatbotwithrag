using EPiServer.Core;
using EPiServer.Framework.Localization;
using EPiServer.Validation;
using Ericsson.Core.Models.Blocks;
using System.Collections.Generic;
using System.Linq;

namespace Ericsson.Core.Business.Validations
{
    public class GenericSearchBlockValidation : IValidate<GenericSearchBlock>
    {
        public IEnumerable<ValidationError> Validate(GenericSearchBlock instance)
        {
            if (ContentReference.IsNullOrEmpty(instance.SearchRoot)
                && instance.ContentTypeTags?.Any() != true
                && instance.InternalTags?.Any() != true
                && instance.MarketTags?.Any() != true
                && instance.CategoryTags?.Any() != true
                )
            {
                yield return new ValidationError()
                {
                    ErrorMessage = LocalizationService.Current.GetString("/validations/genericsearchblock/invalidfiltersetting"),
                    Severity = ValidationErrorSeverity.Error,
                    ValidationType = ValidationErrorType.StorageValidation,
                };
            }
        }
    }
}
