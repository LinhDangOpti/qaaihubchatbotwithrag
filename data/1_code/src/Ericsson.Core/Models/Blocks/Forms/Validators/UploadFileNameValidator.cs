using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using EPiServer.Forms.Core.Models;
using EPiServer.Forms.Core.Validation;
using EPiServer.Forms.Implementation.Elements;
using EPiServer.Forms.Implementation.Validation;
using EPiServer.Framework.Localization;
using EPiServer.ServiceLocation;
using Microsoft.AspNetCore.Http;

namespace Ericsson.Core.Models.Blocks.Forms.Validators;

/// <summary>
/// Only allow a-z | 0-9 | _ (underscore) | - (hyphen) | (whitespace) in upload file name
/// </summary>
public class UploadFileNameValidator : InternalElementValidatorBase
{
    private LocalizationService LocalizationService => ServiceLocator.Current.GetInstance<LocalizationService>();
    private readonly Regex _fileUploadNameValidationRegex = new Regex("^[a-zA-Z0-9-_. ]+$");
    public override bool? Validate(IElementValidatable targetElement)
    {
        if (!(targetElement is FileUploadElementBlock))
            return true;

        var submittedValue = targetElement.GetSubmittedValue() as IEnumerable<IFormFile>;
        
        if (submittedValue == null || !submittedValue.Any())
            return true;
        
        return submittedValue.All(file => _fileUploadNameValidationRegex.IsMatch(Path.GetFileNameWithoutExtension(file.FileName)));
    }

    public override bool AvailableInEditView => false;

    public override IValidationModel BuildValidationModel(IElementValidatable targetElement)
    {
        var model = base.BuildValidationModel(targetElement);

        if (model != null)
        {
            model.Message = LocalizationService.GetString("/episerver/forms/validators/invalid_upload_file_name");
        }

        return model;
    }
}