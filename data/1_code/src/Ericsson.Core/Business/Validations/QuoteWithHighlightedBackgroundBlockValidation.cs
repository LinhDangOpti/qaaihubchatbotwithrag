using System.Collections.Generic;
using EPiServer;
using EPiServer.Core;
using EPiServer.Framework.Localization;
using EPiServer.Validation;
using Ericsson.Core.Helpers;
using Ericsson.Core.Models.Blocks;
using Qbank.Connector.EpiCore.Extend.Models;

namespace Ericsson.Core.Business.Validations;

public class QuoteWithHighlightedBackgroundBlockValidation : IValidate<QuoteWithHighlightedBackgroundBlock>
{
    private readonly IContentLoader _contentLoader;

    public QuoteWithHighlightedBackgroundBlockValidation(IContentLoader contentLoader)
    {
        _contentLoader = contentLoader;
    }

    public IEnumerable<ValidationError> Validate(QuoteWithHighlightedBackgroundBlock instance)
    {
        if (string.IsNullOrEmpty(instance.QuoteText))
        {
            yield return new ValidationError
            {
                ErrorMessage = Global.ValidationMessageHelper.PropertyRequired("Quote text"),
                Severity = ValidationErrorSeverity.Error,
                PropertyName = nameof(instance.QuoteText),
                ValidationType = ValidationErrorType.AttributeMatched
            };
        }
        
        if (string.IsNullOrEmpty(instance.AuthorName))
        {
            yield return new ValidationError
            {
                ErrorMessage = Global.ValidationMessageHelper.PropertyRequired("Author name"),
                Severity = ValidationErrorSeverity.Error,
                PropertyName = nameof(instance.AuthorName),
                ValidationType = ValidationErrorType.AttributeMatched
            };
        }
        
        if (!ContentReference.IsNullOrEmpty(instance.AuthorImage) && 
            string.IsNullOrEmpty(instance.AuthorImageAltText))
        {
            yield return new ValidationError
            {
                ErrorMessage = Global.ValidationMessageHelper.PropertyRequired("Author image alt text"),
                Severity = ValidationErrorSeverity.Error,
                PropertyName = nameof(instance.AuthorImageAltText),
                ValidationType = ValidationErrorType.AttributeMatched
            };
        }
        
        if (ContentReference.IsNullOrEmpty(instance.BackgroundImage) && 
            ContentReference.IsNullOrEmpty(instance.QBankMediaFile) && 
            string.IsNullOrEmpty(instance.VideoEntry))
        {
            yield return new ValidationError
            {
                ErrorMessage = Global.ValidationMessageHelper.PropertyRequired("Background image / video"),
                Severity = ValidationErrorSeverity.Error,
                PropertyName = nameof(instance.BackgroundImage),
                ValidationType = ValidationErrorType.AttributeMatched
            };
        }
        
        
        // Show warning if both video entry and QBank Kaltura ID are set
        if (!string.IsNullOrEmpty(instance.VideoEntry) &&
            !ContentReference.IsNullOrEmpty(instance.QBankMediaFile))
        {
            if (!_contentLoader.TryGet<QBankMedia>(instance.QBankMediaFile, out var qbankMedia)) yield break;
            
            var kalturaId = MediaHelpers.GetQBankKalturaId(qbankMedia);
                
            if (!string.IsNullOrWhiteSpace(kalturaId))
            {
                yield return new ValidationError
                {
                    ErrorMessage =
                        string.Format(
                            LocalizationService.Current.GetString("/validations/videoblock/conflictvideo")),
                    Severity = ValidationErrorSeverity.Warning,
                    PropertyName = nameof(instance.QBankMediaFile),
                    ValidationType = ValidationErrorType.AttributeMatched
                };
            }
        }
    }
}