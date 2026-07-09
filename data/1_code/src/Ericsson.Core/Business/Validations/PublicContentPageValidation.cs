using EPiServer.Framework.Localization;
using EPiServer.Validation;
using Ericsson.Core.Models.Pages;
using Ericsson.Core.Models.Pages.Abstractions;
using System.Collections.Generic;
using System.Linq;
using Ericsson.Core.Helpers;
using Ericsson.Core.Models.Blocks;

namespace Ericsson.Core.Business.Validations
{
    /// <summary>
    /// Validation for each public content page
    /// </summary>
    public class PublicContentPageValidation : IValidate<PublicContentPage>
    {
        public IEnumerable<ValidationError> Validate(PublicContentPage instance)
        {
            //'Visible to market' is required.
            if ((instance.MarketVisible == null ||
                 !instance.MarketVisible.Any()) &&
                instance is not BlogStartPage &&
                instance is not ContributorPage &&
                instance is not ProductStartPage &&
                instance is not DefaultSearchPage &&
                instance is not EventMainPage &&
                instance is not LatestNewsPage &&
                instance is not StartPage)
            {
                yield return new ValidationError
                {
                    ErrorMessage = LocalizationService.Current.GetString("/validations/publiccontentpage/requiredmarketvisible"),
                    Severity = ValidationErrorSeverity.Error,
                    PropertyName = nameof(instance.MarketVisible),
                    ValidationType = ValidationErrorType.AttributeMatched
                };
            }

            if (string.IsNullOrWhiteSpace(instance.MetaTitle) ||
                string.IsNullOrWhiteSpace(instance.MetaDescription) ||
                instance.ShareImage != null && string.IsNullOrWhiteSpace(instance.ShareImageAlt))

            {
                if (instance is not ContributorPage &&
                    instance is not MarketingLandingPage &&
                    instance is not MiniContentJourneyPage)
                {
                    yield return new ValidationError
                    {
                        ErrorMessage = LocalizationService.Current.GetString("/validations/publiccontentpage/metadatarequired"),
                        PropertyName = nameof(instance.MetaKeywords),
                        Severity = ValidationErrorSeverity.Warning,
                        ValidationType = ValidationErrorType.StorageValidation
                    };
                }
            }

            if (string.IsNullOrWhiteSpace(instance.ContentOwnerEmail) &&
                instance is not CompanyPage &&
                instance is not MarketplaceProductPage &&
                instance is not PressReleasePage &&
                instance is not ProductPage)
            {
                yield return new ValidationError
                {
                    ErrorMessage = LocalizationService.Current.GetString("/validations/publiccontentpage/missing_content_owner_email"),
                    PropertyName = nameof(instance.ContentOwnerEmail),
                    Severity = ValidationErrorSeverity.Error,
                    ValidationType = ValidationErrorType.StorageValidation,
                };
            }

            if (instance.GetBlocks<MicrodataFaqBlock>().Count > 1)
            {
                yield return new ValidationError
                {
                    ErrorMessage = LocalizationService.Current.GetString("/validations/publiccontentpage/has_multiple_microdata_faq_block"),
                    Severity = ValidationErrorSeverity.Error,
                    ValidationType = ValidationErrorType.PropertyValidation,
                };
            }
        }
    }
}