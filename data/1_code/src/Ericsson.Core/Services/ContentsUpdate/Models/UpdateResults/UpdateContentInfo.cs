using System.Collections.Generic;
using EPiServer.Core;
using EPiServer.Validation;
using Ericsson.Core.Services.ContentsUpdate.Models.Bases;

namespace Ericsson.Core.Services.ContentsUpdate.Models.UpdateResults;

public class UpdateContentInfo
{
    public ContentReference ContentLink { get; set; }

    public List<UpdatePropInfo> Properties { get; set; }

    public List<UpdatePropertyListInfo> CustomProperties { get; set; }

    public string Message { get; set; }

    public UpdateStatus Status { get; set; }

    public List<ValidationErrorExtend> ValidationErrors { get; set; } = new();
}

public class ValidationErrorExtend : ValidationError
{
    public int TypeId { get; set; }

    public int ContentTypeId { get; set; }
    
    public bool IsSkipped { get; set; }

    public string ContentTypeName { get; set; }

    public string Id => $"{ContentTypeName ?? "No Name"}({ContentTypeId}).{PropertyName}.{ErrorMessage}";

    public ValidationErrorExtend()
    {
        
    }
    public ValidationErrorExtend(ValidationError validationError)
    {
        Severity = validationError.Severity;
        ErrorMessage = validationError.ErrorMessage;
        ValidationType = validationError.ValidationType;
        PropertyName = validationError.PropertyName;
    }
}