using System.Collections.Generic;
using EPiServer.Validation;
using Ericsson.Core.Models.Properties.PropertyLists.EtrReportPage;

namespace Ericsson.Core.Services.Interfaces.References;

public interface IReferenceValidationService
{
    IList<ValidationError> ValidateReference(IList<Reference> references, string propertyName);
}