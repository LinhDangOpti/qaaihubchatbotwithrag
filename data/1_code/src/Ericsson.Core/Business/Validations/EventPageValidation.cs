using EPiServer.Framework.Localization;
using EPiServer.Validation;
using Ericsson.Core.Models.Pages;
using System;
using System.Collections.Generic;

namespace Ericsson.Core.Business.Validations
{
    /// <summary>
    /// Validation for Event Page
    /// </summary>
    public class EventPageValidation : IValidate<EventPage>
    {
        public IEnumerable<ValidationError> Validate(EventPage instance)
        {
            var eventStartTime = new DateTime();
            var eventEndTime = new DateTime();

            //Validate date time format
            if (!string.IsNullOrWhiteSpace(instance.EventStartTime) && !DateTime.TryParse(instance.EventStartTime, out eventStartTime))
            {
                yield return new ValidationError
                {
                    ErrorMessage = LocalizationService.Current.GetString("/validations/eventpage/invalidstarttimeformat"),
                    Severity = ValidationErrorSeverity.Error,
                    PropertyName = "EventStartTime",
                    ValidationType = ValidationErrorType.AttributeMatched
                };
            }

            //Validate date time format
            if (!string.IsNullOrWhiteSpace(instance.EventEndTime) && !DateTime.TryParse(instance.EventEndTime, out eventEndTime))
            {
                yield return new ValidationError
                {
                    ErrorMessage = LocalizationService.Current.GetString("/validations/eventpage/invalidendtimeformat"),
                    Severity = ValidationErrorSeverity.Error,
                    PropertyName = "EventEndTime",
                    ValidationType = ValidationErrorType.AttributeMatched
                };
            }

            //Event end time must be greater than start time
            if (eventEndTime != DateTime.MinValue && eventStartTime != DateTime.MinValue && eventEndTime < eventStartTime)
            {
                yield return new ValidationError
                {
                    ErrorMessage = LocalizationService.Current.GetString("/validations/eventpage/invalidendtime"),
                    Severity = ValidationErrorSeverity.Warning,
                    PropertyName = "EventEndTime",
                    ValidationType = ValidationErrorType.AttributeMatched
                };
            }

            //Show warning message when trying to publish 'Button link' without 'Button text' and vice versa.
            if (string.IsNullOrWhiteSpace(instance.RegisterButtonText) && instance.RegisterLink != null && !instance.RegisterLink.IsEmpty())
            {
                yield return new ValidationError
                {
                    ErrorMessage = LocalizationService.Current.GetString("/validations/eventpage/buttontextshouldnotbeempty"),
                    Severity = ValidationErrorSeverity.Warning,
                    PropertyName = "RegisterButtonText",
                    ValidationType = ValidationErrorType.AttributeMatched
                };
            }

            //Show warning message when trying to publish 'Button link' without 'Button text' and vice versa.
            if (!string.IsNullOrWhiteSpace(instance.RegisterButtonText) && instance.RegisterLink == null)
            {
                yield return new ValidationError
                {
                    ErrorMessage = LocalizationService.Current.GetString("/validations/eventpage/buttonlinkshouldnotbeempty"),
                    Severity = ValidationErrorSeverity.Warning,
                    PropertyName = "RegisterLink",
                    ValidationType = ValidationErrorType.AttributeMatched
                };
            }
        }
    }
}