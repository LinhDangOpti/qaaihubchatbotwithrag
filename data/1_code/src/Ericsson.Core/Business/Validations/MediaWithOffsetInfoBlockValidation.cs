using System.Collections.Generic;
using EPiServer;
using EPiServer.Core;
using EPiServer.Framework.Localization;
using EPiServer.Validation;
using Ericsson.Core.Helpers;
using Ericsson.Core.Models.Blocks;
using Qbank.Connector.EpiCore.Extend.Models;

namespace Ericsson.Core.Business.Validations;

public class MediaWithOffsetInfoBlockValidation : IValidate<MediaWithOffsetInfoBlock>
{
    private readonly IContentLoader _contentLoader;

    public MediaWithOffsetInfoBlockValidation(IContentLoader contentLoader)
    {
        _contentLoader = contentLoader;
    }

    public IEnumerable<ValidationError> Validate(MediaWithOffsetInfoBlock instance)
    {
        if (instance == null) yield break;
        
        if (string.IsNullOrWhiteSpace(instance.VideoEntry) && 
            string.IsNullOrEmpty(instance.QBankKalturaId))
        {
            var emptyVideo = !ContentReference.IsNullOrEmpty(instance.QBankMediaFile) &&
                             _contentLoader.TryGet<QBankMedia>(instance.QBankMediaFile, out var qbankMedia) &&
                             !string.IsNullOrWhiteSpace(MediaHelpers.GetQBankKalturaId(qbankMedia));

            if (emptyVideo)
            {
                yield return new ValidationError
                {
                    ErrorMessage =
                        LocalizationService.Current.GetString("/validations/videoblock/emptyvideoentry"),
                    Severity = ValidationErrorSeverity.Warning,
                    PropertyName = nameof(instance.VideoEntry),
                    ValidationType = ValidationErrorType.AttributeMatched
                };
            }
        }

        if (!ContentReference.IsNullOrEmpty(instance.BackgroundImage) &&
            string.IsNullOrWhiteSpace(instance.BackgroundImageAltText))
        {
            yield return new ValidationError
            {
                ErrorMessage = Global.ValidationMessageHelper.PropertyRequired("Background alt text"),
                Severity = ValidationErrorSeverity.Error,
                PropertyName = nameof(instance.BackgroundImageAltText),
                ValidationType = ValidationErrorType.AttributeMatched
            };
        }

        if (!string.IsNullOrWhiteSpace(instance.VideoEntry) &&
            !ContentReference.IsNullOrEmpty(instance.QBankMediaFile))
        {
            if (_contentLoader.TryGet<QBankMedia>(instance.QBankMediaFile, out var qbankMedia))
            {
                var qbankKalturaId = MediaHelpers.GetQBankKalturaId(qbankMedia);
                if (!string.IsNullOrWhiteSpace(qbankKalturaId))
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

        if (string.IsNullOrEmpty(instance.Heading))
        {
            yield return new ValidationError
            {
                ErrorMessage = Global.ValidationMessageHelper.PropertyRequired("Heading"),
                Severity = ValidationErrorSeverity.Error,
                PropertyName = nameof(instance.Heading),
                ValidationType = ValidationErrorType.AttributeMatched
            };
        }
        
        if (string.IsNullOrEmpty(instance.SubHeading))
        {
            yield return new ValidationError
            {
                ErrorMessage = Global.ValidationMessageHelper.PropertyRequired("Sub heading"),
                Severity = ValidationErrorSeverity.Error,
                PropertyName = nameof(instance.SubHeading),
                ValidationType = ValidationErrorType.AttributeMatched
            };
        }
        
        if (string.IsNullOrEmpty(instance.Text))
        {
            yield return new ValidationError
            {
                ErrorMessage = Global.ValidationMessageHelper.PropertyRequired("Text"),
                Severity = ValidationErrorSeverity.Error,
                PropertyName = nameof(instance.Text),
                ValidationType = ValidationErrorType.AttributeMatched
            };
        }
        
        if (!ContentReference.IsNullOrEmpty(instance.TextBoxBackgroundImage) &&
            string.IsNullOrWhiteSpace(instance.TextBoxBackgroundImageAltText))
        {
            yield return new ValidationError
            {
                ErrorMessage = Global.ValidationMessageHelper.PropertyRequired("Text box background image alt text"),
                Severity = ValidationErrorSeverity.Error,
                PropertyName = nameof(instance.TextBoxBackgroundImageAltText),
                ValidationType = ValidationErrorType.AttributeMatched
            };
        }

        if (instance.ButtonLink != null && string.IsNullOrEmpty(instance.ButtonText))
        {
            yield return new ValidationError
            {
                ErrorMessage = Global.ValidationMessageHelper.PropertyRequired("Button text"),
                Severity = ValidationErrorSeverity.Error,
                PropertyName = nameof(instance.ButtonText),
                ValidationType = ValidationErrorType.AttributeMatched
            };
        }
    }
}