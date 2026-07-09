#nullable enable
using EPiServer;
using EPiServer.Core;
using EPiServer.ServiceLocation;
using EPiServer.Validation;
using Ericsson.Core.Models.Blocks;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Reflection;
using EPiBootstrapArea;
using EPiServer.Framework.Localization;
using EPiServer.Web;
using Ericsson.Core.Business.Attributes;
using Ericsson.Core.Helpers;
using Ericsson.Core.Models.Pages;
using static Ericsson.Core.Global;

namespace Ericsson.Core.Business.Validations
{
    /// <summary>
    /// Validation for all content areas in all content.
    /// </summary>
    public class ContentAreaValidation : IValidate<IContent>
    {
        public IEnumerable<ValidationError> Validate(IContent? instance)
        {
            if (instance == null)
            {
                yield break;
            }

            var instanceType = instance.GetOriginalType();
            var contentAreas = instance.Property.Where(p => p.Value != null && p.PropertyValueType == typeof(ContentArea));
            var contentLoader = ServiceLocator.Current.GetInstance<IContentLoader>();
            foreach (var property in contentAreas)
            {
                //HeroContentArea in EtrStartPage has it own validation message.
                //So we ignore it from validation logic below to avoid duplication error messages 
                if (property.Value is not ContentArea contentArea ||
                    (instance is EtrStartPage && property.Name == nameof(EtrStartPage.HeroContentArea)))
                    continue;

                var areaItemRefs = contentArea.Items?
                    .Where(x => !ContentReference.IsNullOrEmpty(x.ContentLink))
                    .Select(x => x.ContentLink)
                    .Distinct().ToList();
                
                if (areaItemRefs == null || !areaItemRefs.Any())
                {
                    break;
                }

                var contentAreaItemContents = contentLoader.GetItems(areaItemRefs, CultureInfo.InvariantCulture);
                
                foreach (var contentAreaItemContent in contentAreaItemContents)
                {
                    if (contentAreaItemContent is not SiteBlockData blockData)
                    {
                        continue;
                    }

                    var availabilityValidationError = ValidateBlockAvailability(blockData, instanceType, property.Name);
                    
                    if (availabilityValidationError != null)
                    {
                        yield return availabilityValidationError;
                    }
                    
                    var displayOptionValidationError = ValidateBlockDisplayOption(blockData, contentArea);

                    if (displayOptionValidationError != null)
                    {
                        yield return displayOptionValidationError;
                    }
                }
            }
        }

        /// <summary>
        /// Validate if the block's display option is allowed based on ConditionalDisplayOptionAttribute
        /// </summary>
        /// <param name="blockData">Current block data</param>
        /// <param name="contentArea">Current content area</param>
        /// <returns></returns>
        private ValidationError? ValidateBlockDisplayOption(SiteBlockData blockData, ContentArea contentArea)
        {
            var originalBlockType = blockData.GetOriginalType();

            var conditionalDisplayOptionAttributes = originalBlockType
                .GetCustomAttributes<ConditionalDisplayOptionAttribute>()
                .ToList();

            if (!conditionalDisplayOptionAttributes.Any()) return null;
            
            var contentAreaItem =
                contentArea.Items.FirstOrDefault(i => i.ContentLink.ID == ((IContent)blockData).ContentLink.ID);
                
            foreach (var attribute in conditionalDisplayOptionAttributes)
            {
                //get value of attribute in blockData
                var property = originalBlockType.GetProperty(attribute.PropertyName);
                    
                if (property == null)
                {
                    continue;
                }

                var propertyValue = property.GetValue(blockData);

                if (propertyValue == null || propertyValue.ToString() != attribute.ComparedValue.ToString())
                    continue;
                    
                var displayOption = contentAreaItem.LoadDisplayOption();

                //try to get default display option if none is set
                if (displayOption == null)
                {
                    var defaultDisplayOptionsAttr = originalBlockType.GetCustomAttribute<DefaultDisplayOptionAttribute>();

                    if (defaultDisplayOptionsAttr != null)
                    {
                        displayOption = new DisplayOption
                        {
                            Tag = defaultDisplayOptionsAttr.DisplayOption,
                        };
                    }
                }
                
                if (displayOption != null &&
                    !attribute.ValidDisplayOptions.Contains(displayOption.Tag,
                        StringComparer.OrdinalIgnoreCase))
                {
                    var errorMessage = string.Format(LocalizationService.Current.GetString(attribute.ErrorMessage),
                        attribute.ComparedValue, string.Join(", ", StringHelpers.GetDisplayModeFriendlyNamesByTags(attribute.ValidDisplayOptions)));
                            
                    return new ValidationError
                    {
                        ErrorMessage = errorMessage,
                        ValidationType = ValidationErrorType.AttributeMatched,
                        Severity = ValidationErrorSeverity.Error,
                        PropertyName = attribute.PropertyName
                    };
                }
            }

            return null;
        }
        
        /// <summary>
        /// Validate if the block is allowed in the content area based on EricAvailableForAttribute
        /// </summary>
        /// <param name="blockData">Current block</param>
        /// <param name="instanceType">Allowed content type</param>
        /// <param name="propertyName">Allowed property</param>
        /// <returns></returns>
        private ValidationError? ValidateBlockAvailability(SiteBlockData blockData, Type instanceType, string propertyName)
        {
            var originalBlockType = blockData.GetOriginalType();

            var attributes = originalBlockType
                .GetCustomAttributes<AvailableForContentAreaAttribute>()
                .ToList();

            if (attributes.Count != 0 &&
                attributes.All(availableForAttribute =>
                    availableForAttribute.ContentType != instanceType ||
                    availableForAttribute.PropertyNames.Any() &&
                    !availableForAttribute.PropertyNames.Contains(propertyName)))
            {
                var errorMessage = CreateErrorMessage(originalBlockType, propertyName, attributes);

                return new ValidationError
                {
                    ErrorMessage = errorMessage,
                    ValidationType = ValidationErrorType.AttributeMatched,
                    Severity = ValidationErrorSeverity.Error,
                    PropertyName = "CommonPropertyName"
                };
            }

            return null;
        }
        
        private string CreateErrorMessage(Type originalBlockType, string propertyName,
            List<AvailableForContentAreaAttribute> attributes)
        {
            if (originalBlockType == typeof(FreeTextBlock) 
                || originalBlockType == typeof(SmallCarouselBlock) 
                || originalBlockType == typeof(CurtainBlock)
                || originalBlockType == typeof(FadingTextBlock)
                || originalBlockType == typeof(ExpandingHighlightBlock))
            {
                var allowedContentTypes = attributes.Select(x => x.ContentType).Distinct();
                return ValidationMessageHelper.BlockTypeIsOnlyAllowed(originalBlockType, allowedContentTypes);
            }
            

            return ValidationMessageHelper.BlockTypeIsNotAllowed(originalBlockType, propertyName);
        }
    }
}