using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using EPiServer.Framework.Localization;
using EPiServer.ServiceLocation;
using EPiServer.Validation;
using EPiServer.Web;
using Ericsson.Core.Models.Properties.PropertyLists.EtrReportPage;
using Ericsson.Core.Services.Interfaces.References;

namespace Ericsson.Core.Services.Implementations.References;

/// <summary>
/// Validation service for list of reference use in ETR article page and Section Start Page
/// </summary>
[ServiceConfiguration(ServiceType = typeof(IReferenceValidationService), Lifecycle = ServiceInstanceScope.Singleton)]
public class ReferenceValidationService : IReferenceValidationService
{
    /// <summary>
    /// Validate the url link in reference list
    /// </summary>
    /// <param name="references">List reference that need to validate</param>
    /// <param name="propertyName">Name of reference property to use in error</param>
    /// <returns>List errors</returns>
    public IList<ValidationError> ValidateReference(IList<Reference> references, string propertyName)
    {
        var result = new List<ValidationError>();
        if (references?.Any() != true) return result;
        for (var i = 0; i < references.Count; i++)
        {
            var reference = references[i];
            if (reference.ReferenceLink == null) continue;
            var isValidated = PermanentLinkUtility.GetGuid(reference.ReferenceLink.OriginalString) != Guid.Empty // internal link and media
                              || (Uri.TryCreate(reference.ReferenceLink.OriginalString, UriKind.Absolute,
                                      out var uriResult) // external link
                                  && (uriResult.Scheme == Uri.UriSchemeHttp || uriResult.Scheme == Uri.UriSchemeHttps))
                              || Regex.IsMatch(reference.ReferenceLink.OriginalString!,
                                  "^mailto:[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\\.[a-zA-Z]{2,}$"); // email
            if (isValidated) continue;

            result.Add(new ValidationError
            {
                ErrorMessage = string.Format(
                    LocalizationService.Current.GetString(
                        "/validations/sectionstartpage/invalidreference"), i + 1),
                PropertyName = propertyName,
                ValidationType = ValidationErrorType.AttributeMatched,
                Severity = ValidationErrorSeverity.Error,
            });
        }

        return result;
    }
}