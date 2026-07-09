using EPiServer.Framework.Localization;
using EPiServer.Validation;
using Ericsson.Core.Helpers;
using Ericsson.Core.Models.Blocks;
using System.Collections.Generic;

namespace Ericsson.Core.Business.Validations
{
    /// <summary>
    /// Validation for hub hero block
    /// </summary>
    public class HubHeroSmallBlockValidation : IValidate<HubHeroSmallBlock>
    {
        public IEnumerable<ValidationError> Validate(HubHeroSmallBlock instance)
        {
            if (instance.BackgroundImage.IsNotNullOrEmpty())
            {
                if (string.IsNullOrWhiteSpace(instance.AltText))
                {
                    yield return new ValidationError
                    {
                        ErrorMessage = LocalizationService.Current.GetString("/validations/hubHeroBlock/altTextRequired"),
                        Severity = ValidationErrorSeverity.Error,
                        PropertyName = nameof(instance.BackgroundImage),
                        ValidationType = ValidationErrorType.AttributeMatched,
                    };
                }
           
            }

        }
    }
}