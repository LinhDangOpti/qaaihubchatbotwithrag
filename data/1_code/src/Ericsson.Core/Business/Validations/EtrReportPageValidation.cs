using System;
using System.Collections.Generic;
using System.Linq;
using EPiServer;
using EPiServer.Core;
using EPiServer.Core.Html.StringParsing;
using EPiServer.Framework.Localization;
using EPiServer.Globalization;
using EPiServer.Validation;
using Ericsson.Core.Factories;
using Ericsson.Core.Models.Blocks;
using Ericsson.Core.Models.Pages;
using Ericsson.Core.Services.Interfaces.References;

namespace Ericsson.Core.Business.Validations;

/// <summary>
/// Validation for ETR article page
/// </summary>
public class EtrReportPageValidation : IValidate<EtrReportPage>
{
    private readonly IReferenceValidationService _referenceValidationService;
    private readonly IContentRepository _contentRepository;
    private readonly IContentLoader _contentLoader;


    private Dictionary<string, string> _imageAndAltTextProperties = new()
    {
        {
            "CtoImage", "CtoImageAltText"
        },
        {
            "HeroImage", "HeroImageAltText"
        },
        {
            "ListImage", "ListImageAltText"
        }
    };

    public EtrReportPageValidation(IReferenceValidationService referenceValidationService, IContentRepository contentRepository, IContentLoader contentLoader)
    {
        _referenceValidationService = referenceValidationService;
        _contentRepository = contentRepository;
        _contentLoader = contentLoader;
    }

    public IEnumerable<ValidationError> Validate(EtrReportPage instance)
    {
        var validationErrors = new List<ValidationError>();
        if (instance != null)
        {
            if (instance.CtoModalText?.Length > 450)
            {
                validationErrors.Add(new ValidationError
                {
                    ErrorMessage =
                        LocalizationService.Current.GetString("/validations/etrreportpage/maximumCtoModalTextLength"),
                    PropertyName = nameof(instance.CtoModalText),
                    ValidationType = ValidationErrorType.AttributeMatched,
                    Severity = ValidationErrorSeverity.Error,
                });
            }

            //Validation for image alt text
            var altTextImageValidations = ValidateAltTextProperties(instance);
            if (altTextImageValidations.Any())
            {
                validationErrors.AddRange(altTextImageValidations);
            }

            // Validation for authors
            if (instance.Authors != null && instance.Authors.Any())
            {
                for (int i = 0; i < instance.Authors.Count; i++)
                {
                    var author = instance.Authors[i];
                    if (author.Image == null || author.Image.ID == 0) continue;
                    if (string.IsNullOrEmpty(author.AltText))
                    {
                        validationErrors.Add(new ValidationError
                        {
                            ErrorMessage =
                                string.Format(
                                    LocalizationService.Current.GetString(
                                        "/validations/etrreportpage/authoralttextnotfound"), i + 1),
                            PropertyName = nameof(instance.Authors),
                            Severity = ValidationErrorSeverity.Error,
                            ValidationType = ValidationErrorType.AttributeMatched
                        });
                    }
                    else if (author.AltText.Length > 125)
                    {
                        validationErrors.Add(new ValidationError
                        {
                            ErrorMessage =
                                string.Format(
                                    LocalizationService.Current.GetString(
                                        "/validations/etrreportpage/authoralttextmaximumlength"), i + 1),
                            PropertyName = nameof(instance.Authors),
                            Severity = ValidationErrorSeverity.Error,
                            ValidationType = ValidationErrorType.AttributeMatched
                        });
                    }
                }
            }

            //Validate reference url
            var refValidationErrors =
                _referenceValidationService.ValidateReference(instance.References, nameof(instance.References));
            if (refValidationErrors.Any())
            {
                validationErrors.AddRange(refValidationErrors);
            }
        }

        if (instance?.MainBody != null)
        {
            var contentLinksInBody = instance.MainBody.Fragments?
                .OfType<ContentFragment>()
                .Select(f => f.ContentLink)
                .Where(link => _contentLoader.TryGet<IContent>(link, out _))// Get only ContentLinks existed
                .ToList();

            if (contentLinksInBody?.Any() == true)
            {
                var fallbackMasterLoader = new LoaderOptions()
                {
                    LanguageLoaderOption.FallbackWithMaster(ContentLanguage.PreferredCulture)
                };
                var items = _contentRepository.GetItems(contentLinksInBody, fallbackMasterLoader);

                var containerBlocks = items.OfType<ContainerBlock>()
                    .Where(b => b.Layout != ContainerBlockLayoutValue.One_One).ToList();
                validationErrors.AddRange(containerBlocks.Select(_ => new ValidationError
                {
                    ErrorMessage = LocalizationService.Current.GetString("/validations/etrreportpage/containerBlockInvalidWidth"),
                    PropertyName = nameof(instance.MainBody),
                    Severity = ValidationErrorSeverity.Warning,
                    ValidationType = ValidationErrorType.AttributeMatched
                }));

            }
        }

        return validationErrors;
    }

    private List<ValidationError> ValidateAltTextProperties(EtrReportPage instance)
    {
        var result = new List<ValidationError>();
        var listImageProperty = _imageAndAltTextProperties.Keys.ToList();
        //Get List image property has value
        var listImagePropertyHasValue = instance.Property.Where(p => listImageProperty.Contains(p.Name) && p.Value != null).ToList();

        //Alt text Validation
        if (listImagePropertyHasValue.Any())
        {
            foreach (var imageProperty in listImagePropertyHasValue)
            {
                //Get alt text property
                var altTextProperty =
                    instance.Property.FirstOrDefault(p =>
                        p.Name.Equals(_imageAndAltTextProperties[imageProperty.Name], StringComparison.Ordinal));

                //Validate the alt text property
                if (altTextProperty == null) continue;
                if (string.IsNullOrWhiteSpace(altTextProperty.Value?.ToString()))
                {
                    result.Add(new ValidationError()
                    {
                        ErrorMessage = string.Format(
                            LocalizationService.Current.GetString("/validations/etrreportpage/alttextnotfound"),
                            altTextProperty.TranslateDisplayName()),
                        PropertyName = altTextProperty.TranslateDisplayName(),
                        Severity = ValidationErrorSeverity.Error,
                        ValidationType = ValidationErrorType.AttributeMatched
                    });
                }
                else if (altTextProperty.Value is string { Length: > 125 })
                {
                    result.Add(new ValidationError()
                    {
                        ErrorMessage = string.Format(
                            LocalizationService.Current.GetString("/validations/etrreportpage/alttextmaximumlength"),
                            altTextProperty.TranslateDisplayName()),
                        PropertyName = altTextProperty.TranslateDisplayName(),
                        Severity = ValidationErrorSeverity.Error,
                        ValidationType = ValidationErrorType.AttributeMatched
                    });
                }
            }
        }

        return result;
    }
}