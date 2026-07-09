using EPiServer.Framework.Localization;
using EPiServer.Validation;
using Ericsson.Core.Helpers;
using Ericsson.Core.Models.Pages;
using System.Collections.Generic;

namespace Ericsson.Core.Business.Validations
{
    /// <summary>
    /// Validation for Menu Item Page
    /// </summary>
    public class MenuItemPageValidation : IValidate<MenuItemPage>
    {
        public IEnumerable<ValidationError> Validate(MenuItemPage instance)
        {
            if (instance.TargetLink != null && !MenuHelpers.CheckInternalLink(instance.TargetLink))
            {
                yield return new ValidationError
                {
                    ErrorMessage = LocalizationService.Current.GetString("/validations/menuitempage/invalidpage"),
                    PropertyName = nameof(instance.TargetLink),
                    Severity = ValidationErrorSeverity.Error,
                    ValidationType = ValidationErrorType.AttributeMatched
                };
            }
        }
    }
}