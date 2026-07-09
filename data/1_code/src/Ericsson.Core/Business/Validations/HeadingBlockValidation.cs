using EPiServer.Framework.Localization;
using EPiServer.Validation;
using Ericsson.Core.Models.Blocks;
using System.Collections.Generic;
namespace Ericsson.Core.Business.Validations
{
    /// <summary>
    /// Validation for Heading block
    /// </summary>
    public class HeadingBlockValidation : IValidate<HeadingBlock>
    {
        public IEnumerable<ValidationError> Validate(HeadingBlock instance)
        {
            if (instance.ShowInToC && (instance.HeadingSize != Global.HeadingSize.H2))
            {
                yield return new ValidationError
                {
                    ErrorMessage = LocalizationService.Current.GetString("/validations/headingblock/invalid_heading_size_in_toc"),
                    PropertyName = nameof(instance.ShowInToC),
                    ValidationType = ValidationErrorType.StorageValidation,
                    Severity = ValidationErrorSeverity.Error,
                    RelatedProperties = new[] { nameof(instance.Heading) },
                };
            }
        }
    }
}