using System;
using System.Collections.Generic;
using EPiServer.Forms.Core.Options;
using EPiServer.Forms.Core.Validation;
using EPiServer.Forms.EditView.Internal;
using EPiServer.Forms.Implementation.Elements;
using EPiServer.Forms.Implementation.Validation;
using EPiServer.Framework.Localization;
using EPiServer.ServiceLocation;
using Ericsson.Core.Models.Blocks.Forms.Validators;
using Ericsson.Core.Services.Interfaces.Configuration;

namespace Ericsson.Core.Business.EPiForms;

/// <summary>
/// Previously, we implement custom validation for form submission data on serverside. It's not clear enough to user.
/// The error message showed at the top of the form. Business expects the error message should look like the other,
/// meaning that it closes to the input field.  
/// </summary>
[ServiceConfiguration(typeof(IValidationService), Lifecycle = ServiceInstanceScope.Singleton)]
public class EpiFormCustomValidationService : ValidationService
{
    Injected<FormsConfigOptions> _formConfig;
    Injected<ISettingRepository> _settingRepository;
    protected Dictionary<Type,List<Type>> AdditionalValidators { get; } = new();
    
    //Add a custom validator to the existing form element
    public void AddAdditionalValidator(Type elementType,Type validatorType)
    {
        if (!AdditionalValidators.ContainsKey(elementType)) 
            AdditionalValidators.Add(elementType, []);
        
        AdditionalValidators[elementType].Add(validatorType);
    }

    /// <summary>
    /// Set UploadFileNameValidator as a default validator for FileUploadElementBlock
    /// </summary>
    /// <param name="elementValidatable"></param>
    /// <returns></returns>
    public override IEnumerable<IElementValidator> GetElementValidators(IElementValidatable elementValidatable)
    {            
        if (elementValidatable is FileUploadElementBlock)
        {
            var uploadFileNameValidator = typeof(UploadFileNameValidator).FullName;
            var currentValidators = elementValidatable.Validators;
            
            var newValidators = string.Concat(currentValidators, EPiServer.Forms.Constants.RecordSeparator, uploadFileNameValidator);
            
            return CreateValidatorListFromRawString(newValidators);
        }

        return base.GetElementValidators(elementValidatable);
    }

    /// <summary>
    /// Custom validation messsage for AllowedExtensionsValidator
    /// </summary>
    /// <param name="targetType"></param>
    /// <param name="messageName"></param>
    /// <returns></returns>
    public override string GetValidatorMessage(Type targetType, string messageName = "")
    {
        if (targetType == typeof(AllowedExtensionsValidator))
        {
            var blackList = $"{_formConfig.Service.DefaultUploadExtensionBlackList}";

            var message = LocalizationService.Current.GetString("/episerver/forms/validators/episerver.forms.implementation.validation.allowedextensionsvalidator/message");
        
            return string.Format(message, blackList);
        }
        
        return base.GetValidatorMessage(targetType, messageName);
    }
}