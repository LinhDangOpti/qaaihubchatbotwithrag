using EPiServer.Framework.Localization;
using EPiServer.Validation;
using Ericsson.Core.Models.Pages;
using System;
using System.Collections.Generic;

namespace Ericsson.Core.Business.Validations
{
    /// <summary>
    /// Validation for Session Page
    /// </summary>
    public class SessionPageValidation : IValidate<SessionPage>
    {
        public IEnumerable<ValidationError> Validate(SessionPage instance)
        {
            if (!TryValidateDate(instance.StartDateTimeString, nameof(instance.StartDateTime), out var validationError,
                    out var startDate))
            {
                yield return validationError;
            }

            if (!TryValidateDate(instance.EndDateTimeString, nameof(instance.EndDateTime), out validationError,
                    out var endDate))
            {
                yield return validationError;
            }
            else
            {
                if (!(startDate >= endDate))
                {
                    yield break;
                }
                var format = LocalizationService.Current.GetString("/validations/dateTime/mustBeGreaterThan");
                yield return new ValidationError
                {
                    ErrorMessage = string.Format(format, nameof(instance.EndDateTime), nameof(instance.StartDateTime)),
                    Severity = ValidationErrorSeverity.Warning,
                    PropertyName = nameof(instance.EndDateTime),
                    ValidationType = ValidationErrorType.AttributeMatched
                };
            }
        }

        bool TryValidateDate(string dateStr, string propName, out ValidationError error, out DateTime? date)
        {
            error = null;
            date = null;
            if (!string.IsNullOrWhiteSpace(dateStr) && DateTime.TryParse(dateStr, out var parseDate))
            {
                return true;
            }

            var format = LocalizationService.Current.GetString("/validations/dateTime/invalidDateTimeFormat");
            error = new ValidationError
            {
                PropertyName = propName,
                ErrorMessage = string.Format(format, propName),
                Severity = ValidationErrorSeverity.Error,
                ValidationType = ValidationErrorType.AttributeMatched
            };

            return false;
        }
    }
}