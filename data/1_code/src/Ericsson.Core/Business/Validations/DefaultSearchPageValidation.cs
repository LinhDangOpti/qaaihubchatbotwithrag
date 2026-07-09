using EPiServer.Framework.Localization;
using EPiServer.Validation;
using Ericsson.Core.Models.Pages;
using System.Collections.Generic;
using System.Linq;

namespace Ericsson.Core.Business.Validations
{
    /// <summary>
    /// Valdation for Default Search Page
    /// </summary>
    public class DefaultSearchPageValidation : IValidate<DefaultSearchPage>
    {
        private const string GstSearchProvider = "Ericsson.GstSearch.GstSearchProvider";

        public IEnumerable<ValidationError> Validate(DefaultSearchPage instance)
        {
            //Remove mandatory 'Scroll size' if 'EpiFindSearchProvider' was selected
            if (instance.SearchProvider != null && instance.SearchProvider == GstSearchProvider && !Enumerable.Range(5, 100).Contains(instance.ScrollSize))
            {
                yield return new ValidationError
                {
                    ErrorMessage = LocalizationService.Current.GetString("/validations/range/scrollsize"),
                    Severity = ValidationErrorSeverity.Error,
                    PropertyName = nameof(instance.ScrollSize),
                    ValidationType = ValidationErrorType.AttributeMatched
                };
            }
        }
    }
}