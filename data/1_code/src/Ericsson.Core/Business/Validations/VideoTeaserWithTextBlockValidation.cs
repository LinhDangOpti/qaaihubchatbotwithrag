using EPiServer;
using EPiServer.Core;
using EPiServer.Framework.Localization;
using EPiServer.Validation;
using Qbank.Connector.EpiCore.Extend.Models;
using System.Collections.Generic;
using Ericsson.Core.Helpers;
using Ericsson.Core.Models.Blocks;
using Qbank.Connector.Core.Utils.Models;

namespace Ericsson.Core.Business.Validations;

/// <summary>
/// Validation for VideoTeaserWithTextBlock
/// </summary>
public class VideoTeaserWithTextBlockValidation : IValidate<VideoTeaserWithTextBlock>
{
    private readonly IContentLoader _contentLoader;

    public VideoTeaserWithTextBlockValidation(IContentLoader contentLoader)
    {
        _contentLoader = contentLoader;
    }

    public IEnumerable<ValidationError> Validate(VideoTeaserWithTextBlock instance)
    {
        if (instance == null) yield break;

        var hasVideo =
            !string.IsNullOrWhiteSpace(instance.VideoEntry) ||
            !string.IsNullOrEmpty(instance.QBankKalturaId);

        if (!hasVideo && !ContentReference.IsNullOrEmpty(instance.QBankMediaFile))
        {
            if (_contentLoader.TryGet<QBankMedia>(instance.QBankMediaFile, out var media))
            {
                hasVideo = !string.IsNullOrWhiteSpace(media.GetQBankKalturaId());
            }
        }

        if (!hasVideo)
        {
            yield return new ValidationError
            {
                ErrorMessage = LocalizationService.Current.GetString(
                    "/validations/VideoTeaserWithTextBlock/emptyvideoentry"),
                Severity = ValidationErrorSeverity.Error,
                PropertyName = nameof(instance.VideoEntry),
                ValidationType = ValidationErrorType.AttributeMatched
            };
        }

        if (!ContentReference.IsNullOrEmpty(instance.BackgroundImage) &&
            string.IsNullOrWhiteSpace(instance.BackgroundImageAltText))
        {
            yield return new ValidationError
            {
                ErrorMessage = LocalizationService.Current.GetString("/validations/alttext/required"),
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
                var qbankKalturaId = qbankMedia.GetQBankKalturaId();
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

        if (!ContentReference.IsNullOrEmpty(instance.BackgroundImage))
        {
            var media = _contentLoader.Get<QBankMedia>(instance.BackgroundImage);
            if (media != null && media.MediaType != MediaType.Image)
            {
                yield return new ValidationError
                {
                    ErrorMessage = LocalizationService.Current.GetString("/validations/videoblock/wrongmainimage"),
                    Severity = ValidationErrorSeverity.Warning,
                    PropertyName = nameof(instance.BackgroundImage),
                    ValidationType = ValidationErrorType.AttributeMatched,
                };
            }
        }
    }
}