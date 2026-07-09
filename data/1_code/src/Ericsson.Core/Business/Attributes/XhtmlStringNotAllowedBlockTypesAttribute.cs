using System;
using System.Collections.Generic;
using System.Linq;
using EPiServer;
using EPiServer.Core;
using EPiServer.Core.Html.StringParsing;
using EPiServer.Find.Cms;
using EPiServer.Framework.Localization;
using EPiServer.ServiceLocation;
using EPiServer.Validation;
using Ericsson.Core.Models.Blocks;
using Ericsson.Core.Models.Pages.Abstractions;

namespace Ericsson.Core.Business.Attributes;

/// <summary>
/// This attribute used to verify which block is not allowed
/// inside tinyMce (XhtmlString) prop of specific page or block types
/// </summary>
[AttributeUsage(AttributeTargets.Property)]
public class XhtmlStringNotAllowedBlockTypesAttribute : Attribute
{
    protected Type[] NotAllowedTypes;

    public XhtmlStringNotAllowedBlockTypesAttribute(params Type[] notAllowedTypes)
    {
        NotAllowedTypes = notAllowedTypes;
    }

    public IEnumerable<ValidationError> Validate(string propertyName, IContent content)
    {
        if (NotAllowedTypes.Any())
        {
            var contentProperty = content?.Property[propertyName];

            if (contentProperty?.Value is XhtmlString richTextProperty)
            {
                string pathToErrorMsg;
                var contentName = "";
                var isPageType = content.GetOriginalType().BaseType == typeof(PublicContentPage)
                                 || content.GetOriginalType().BaseType == typeof(AuthorRelatedPage)
                                 || content.GetOriginalType().BaseType == typeof(ListablePage);
                if (isPageType)
                {
                    pathToErrorMsg = "/validations/tinymce/blocknotallowedinxhtmlstring/pagetype";
                }
                else
                {
                    pathToErrorMsg = "/validations/tinymce/blocknotallowedinxhtmlstring/blocktype";
                    contentName = content.ContentTypeName();
                }

                foreach (var fragment in richTextProperty.Fragments.Where(x => x is ContentFragment)
                    .Cast<ContentFragment>())
                {
                    ServiceLocator.Current.GetInstance<IContentRepository>()
                            .TryGet(fragment.ContentLink, out IContent contentFragment);

                    if(contentFragment == null)
                        continue;
                    
                    if (!NotAllowedTypes.Any(notAllowedType => notAllowedType.IsInstanceOfType(contentFragment)))
                        continue;
                    
                    string errorMessage;

                    if (contentFragment.GetOriginalType() == typeof(FreeTextBlock))
                    {
                        errorMessage = LocalizationService.Current.GetString("/validations/shared/must_freetextblock");
                    }
                    else if(contentFragment.GetOriginalType() == typeof(MenuFeaturedItemBlock))
                    {
                        errorMessage = LocalizationService.Current.GetString("/validations/shared/must_menufeatureditemblock");
                    }
                    else
                    {
                        errorMessage = isPageType 
                            ? string.Format(LocalizationService.Current.GetString(pathToErrorMsg), contentFragment.Name) 
                            : string.Format(LocalizationService.Current.GetString(pathToErrorMsg), contentFragment.ContentTypeName(), contentName);
                    }

                    yield return new ValidationError()
                    {
                        ErrorMessage = errorMessage,
                        Severity = ValidationErrorSeverity.Error,
                        ValidationType = ValidationErrorType.AttributeMatched,
                        PropertyName = "CommonPropertyName"
                    };
                }
            }
        }
    }
}