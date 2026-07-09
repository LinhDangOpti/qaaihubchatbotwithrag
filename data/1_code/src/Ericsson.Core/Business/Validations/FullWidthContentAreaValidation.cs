using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using EPiServer;
using EPiServer.Core;
using EPiServer.Find.Cms;
using EPiServer.Framework.Localization;
using EPiServer.ServiceLocation;
using EPiServer.Validation;
using Ericsson.Core.Models.Blocks;
using Ericsson.Core.Models.Blocks.Quote;
using Ericsson.Core.Models.Interfaces;
using Ericsson.Core.Models.Properties.ContentAreaWidth;

namespace Ericsson.Core.Business.Validations;

/// <summary>
/// Only allowed full width blocks in full width content area
/// </summary>
public class FullWidthContentAreaValidation : IValidate<IHasFullWidthContentArea>
{
    public IEnumerable<ValidationError> Validate(IHasFullWidthContentArea instance)
    {
        var validationErrors = new List<ValidationError>();
        var contentLoader = ServiceLocator.Current.GetInstance<IContentLoader>();

        var contentData = (ContentData) instance;
        
        //Validate full width content areas
        var fullWidthSelections = contentData.Property.Where(
                property => Regex.IsMatch(property.Name, "ContentArea\\d{1,}Width", RegexOptions.Compiled)
                            && property.PropertyValueType == typeof(string)
                            && (string)property.Value == ContentAreaWidthConstant.FullValue)
            .ToList();
        
        if (fullWidthSelections.Any())
        {
            foreach (var selection in fullWidthSelections)
            {
                //Get the content area which have full width
                var propertyName =
                    selection.Name.Substring(0, selection.Name.IndexOf("Width", StringComparison.Ordinal));

                var property = contentData.Property.FirstOrDefault(x => x.Name == propertyName
                                                                        && x.PropertyValueType == typeof(ContentArea));

                if (property is { IsNull: false })
                {
                    var errorMessages = ValidateFullWidthContentArea(property, contentLoader);
                    if (errorMessages.Any())
                    {
                        int index = 0;
                        foreach (var errorMessage in errorMessages)
                        {
                            index++;
                            validationErrors.Add(new ValidationError
                            {
                                ErrorMessage = errorMessage,    
                                // Add index to prevent cms miss some errors by its RemoveDuplicatedError method
                                PropertyName = $"{propertyName}.{index}", 
                                ValidationType = ValidationErrorType.AttributeMatched,
                                Severity = ValidationErrorSeverity.Error,
                            });
                        }
                    }
                }
            }
        }
       
        
        // Validate narrow width content area
        //Get all narrow width content area selection
            var narrowWidthSelections = contentData.Property.Where(
                property => Regex.IsMatch(property.Name, "ContentArea\\d{1,}Width", RegexOptions.Compiled) 
                            && property.PropertyValueType == typeof(string) 
                            && (string) property.Value == ContentAreaWidthConstant.NarrowValue)
                .ToList();
            
            if (narrowWidthSelections.Any())
            {
                foreach (var selection in narrowWidthSelections)
                {
                    //Get the content area which have narrow width
                    var propertyName =
                        selection.Name.Substring(0, selection.Name.IndexOf("Width", StringComparison.Ordinal));
                    var property = contentData.Property.FirstOrDefault(x => x.Name == propertyName
                                                                            && x.PropertyValueType == typeof(ContentArea));
                    //If the content area has any item, validate all of them
                    if (property is {IsNull: false})
                    {
                        var errorMessages = ValidateNarrowContentArea(property);
                        if (errorMessages.Any())
                        {
                            int index = 0;
                            foreach (var errorMessage in errorMessages)
                            {
                                index++;
                                validationErrors.Add(new ValidationError
                                {
                                    ErrorMessage = errorMessage,
                                    // Add index to prevent cms miss some errors by its RemoveDuplicatedError method
                                    PropertyName = $"{propertyName}.{index}",
                                    ValidationType = ValidationErrorType.AttributeMatched,
                                    Severity = ValidationErrorSeverity.Error,
                                });
                            }
                        }
                    }
                }
            }
            
        return validationErrors;
    }
    
    /// <summary>
    /// Only full width blocks are allowed in full width content area
    /// </summary>
    /// <param name="propertyData"></param>
    /// <param name="contentLoader"></param>
    /// <returns></returns>
    private IEnumerable<string> ValidateFullWidthContentArea(PropertyData propertyData, IContentLoader contentLoader)
    {
        var result = new List<string>();

        if (propertyData.Value is not ContentArea contentArea) return result;

        for (int i = 0; i < contentArea.Count; i++)
        {
            var item = contentArea.Items[i];
        
            var content = contentLoader.Get<IContent>(item.ContentLink);
            
            if(content is not IFullWidthBlock)
            {
                result.Add(string.Format(
                    LocalizationService.Current.GetString(
                        "/validations/startpage/invalidcontentarea"),
                    content.ContentTypeName(), $"{propertyData.TranslateDisplayName()} {propertyData.Name.Replace("ContentArea", "")}"));
            }
        }
        
        return result.Distinct();
    }
    
    /// <summary>
    /// Prevent editors add full width block to narrow content area
    /// </summary>
    /// <param name="propertyData"></param>
    /// <param name="contentLoader"></param>
    /// <returns></returns>
    private IEnumerable<string> ValidateNarrowContentArea(PropertyData propertyData)
    {
        var result = new List<string>();
        if (propertyData.Value is ContentArea contentArea)
        {
            var contentAreaItems = contentArea.Items();
                
            foreach (var item in contentAreaItems)
            {
                if (item is IFullWidthBlock)
                {
                    result.Add(string.Format(
                        LocalizationService.Current.GetString(
                            "/validations/articlepage/invalidcontentarea"),
                        item.ContentTypeName(),  $"{propertyData.TranslateDisplayName()} {propertyData.Name.Replace("ContentArea", "")}"));
                }
            }
        }
        return result.Distinct();
    }
}