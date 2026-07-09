using EPiServer.Framework.Localization;
using EPiServer.Validation;
using Ericsson.Core.Models.Pages;
using System.Collections.Generic;
using System.Linq;
using Ericsson.Core.Services.Interfaces.References;

namespace Ericsson.Core.Business.Validations
{
    /// <summary>
    /// Validation for section start page
    /// </summary>
    public class SectionStartPageValidation : IValidate<SectionStartPage>
    {
        private readonly IReferenceValidationService _referenceValidationService;

        public SectionStartPageValidation(IReferenceValidationService referenceValidationService)
        {
            _referenceValidationService = referenceValidationService;
        }

        public IEnumerable<ValidationError> Validate(SectionStartPage instance)
        {
            var validationErrors = new List<ValidationError>();
            if (instance == null) return validationErrors;
            if (!instance.ShowLeftMenu && instance.ShowLeftMenuOnlyOneParentPage)
            {
                validationErrors.Add(new ValidationError
                {
                    ErrorMessage =
                        LocalizationService.Current.GetString(
                            "/validations/publiccontentpage/showleftmenuonlyoneparentpage"),
                    PropertyName = nameof(instance.ShowLeftMenuOnlyOneParentPage),
                    Severity = ValidationErrorSeverity.Warning,
                    ValidationType = ValidationErrorType.StorageValidation
                });
            }

            //Validate reference url
            var refValidationErrors =
                _referenceValidationService.ValidateReference(instance.References, nameof(instance.References));
            if (refValidationErrors.Any())
            {
                validationErrors.AddRange(refValidationErrors);
            }

            return validationErrors;
        }
    }
}