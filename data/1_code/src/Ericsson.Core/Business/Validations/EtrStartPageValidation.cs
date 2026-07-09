using System.Collections.Generic;
using System.Linq;
using EPiServer;
using EPiServer.Core;
using EPiServer.Framework.Localization;
using EPiServer.ServiceLocation;
using EPiServer.Validation;
using Ericsson.Core.Models.Pages;

namespace Ericsson.Core.Business.Validations;

/// <summary>
/// Validation for ETR start page
/// </summary>
public class EtrStartPageValidation : IValidate<EtrStartPage>
{
    public IEnumerable<ValidationError> Validate(EtrStartPage instance)
    {
        var result = new List<ValidationError>();
        if (instance == null)
        {
            return result;
        };

        if (string.IsNullOrEmpty(instance.Heading))
        {
            result.Add(new ValidationError
            {
                ErrorMessage = string.Format(LocalizationService.Current.GetString("/validations/required"), "Heading"),
                PropertyName = nameof(instance.Heading),
                ValidationType = ValidationErrorType.AttributeMatched,
                Severity = ValidationErrorSeverity.Error,
            });
        }

        if (instance.HeroContentArea is {Items: not null} && instance.HeroContentArea.Items.Any())
        {
            var contentLoader = ServiceLocator.Current.GetInstance<IContentLoader>();

            foreach (var item in instance.HeroContentArea.Items)
            {
                if (!contentLoader.TryGet(item.ContentLink, out IContent content)) continue;

                if (content is EtrReportPage or SectionStartPage or ArticlePage) continue;
                
                result.Add(new ValidationError
                {
                    ErrorMessage =
                        LocalizationService.Current.GetString(
                            "/validations/etrstartpage/incorrect_content_type"),
                    PropertyName = nameof(instance.HeroContentArea),
                    ValidationType = ValidationErrorType.AttributeMatched,
                    Severity = ValidationErrorSeverity.Error,
                });
                    
                break;
            }
        }

        if (string.IsNullOrEmpty(instance.Theme))
        {
            result.Add(new ValidationError
            {
                ErrorMessage = string.Format(LocalizationService.Current.GetString("/validations/required"), "Theme"),
                PropertyName = nameof(instance.Theme),
                ValidationType = ValidationErrorType.AttributeMatched,
                Severity = ValidationErrorSeverity.Error,
            });
        }

        if (!ContentReference.IsNullOrEmpty(instance.HeroImage) && string.IsNullOrEmpty(instance.HeroImageAltText))
        {
            result.Add(new ValidationError
            {
                ErrorMessage = string.Format(LocalizationService.Current.GetString("/validations/required"),
                    "Hero image alt text"),
                PropertyName = nameof(instance.HeroImageAltText),
                ValidationType = ValidationErrorType.AttributeMatched,
                Severity = ValidationErrorSeverity.Error,
            });
        }
        
        return result;
    }
}