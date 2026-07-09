using EPiServer.Framework.Localization;
using EPiServer.Validation;
using Ericsson.Core.Models.Blocks;
using System.Collections.Generic;
using System.Linq;
using EPiServer.Core;

namespace Ericsson.Core.Business.Validations
{
    /// <summary>
    /// Validation for Expanding highlight block
    /// </summary>
    public class ExpandingHighlightBlockValidation : IValidate<ExpandingHighlightBlock>
    {
        public const int MaxItems = 4;
        public const int MinItems = 3;
        private readonly LocalizationService _localizationService;

        public ExpandingHighlightBlockValidation(LocalizationService localizationService)
        {
            _localizationService = localizationService;
        }

        public IEnumerable<ValidationError> Validate(ExpandingHighlightBlock instance)
        {
            var totalItems = instance.ExpandingHighlightItems?.Count ?? 0;
            if (totalItems is >= MinItems and <= MaxItems)
            {
                if (instance.ActiveIndex > totalItems)
                {
                    var propertyName = instance.Property[nameof(instance.ActiveIndex)].TranslateDisplayName();
                    yield return new ValidationError()
                    {
                        ErrorMessage = string.Format(_localizationService.GetString("/validations/range/inRange"),
                            propertyName, MinItems, MaxItems),
                        PropertyName = nameof(instance.ActiveIndex),
                        Severity = ValidationErrorSeverity.Error,
                    };
                }
            }
        }
    }
}