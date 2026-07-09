using EPiServer.Framework.Localization;
using EPiServer.Validation;
using Ericsson.Core.Models.Blocks;
using System.Collections.Generic;

namespace Ericsson.Core.Business.Validations
{
    /// <summary>
    /// Validation for Image Block
    /// </summary>
    public class ImageBlockValidation : IValidate<ImageBlock>
    {
        public IEnumerable<ValidationError> Validate(ImageBlock instance)
        {
            if (instance.ShowHotspots && instance.LightBoxEffectEnabled)
            {
                yield return new ValidationError
                {
                    ErrorMessage = string.Format(LocalizationService.Current.GetString("/validations/imageblock/hotspots_hides_lightbox")),
                    Severity = ValidationErrorSeverity.Error,
                    PropertyName = nameof(instance.LightBoxEffectEnabled),
                    ValidationType = ValidationErrorType.StorageValidation,
                    RelatedProperties = new[] { nameof(instance.ShowHotspots) },
                };
            }

        }
    }
}
