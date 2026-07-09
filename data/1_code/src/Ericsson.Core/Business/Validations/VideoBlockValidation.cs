using EPiServer;
using EPiServer.Core;
using EPiServer.Framework.Localization;
using EPiServer.ServiceLocation;
using EPiServer.Validation;
using Ericsson.Core.Helpers;
using Ericsson.Core.Models.Blocks;
using Qbank.Connector.Core.Utils.Models;
using Qbank.Connector.EpiCore.Extend.Models;
using System.Collections.Generic;

namespace Ericsson.Core.Business.Validations
{
    /// <summary>
    /// Validation for Video Block
    /// </summary>
    public class VideoBlockValidation : IValidate<VideoBlock>
    {
        public IEnumerable<ValidationError> Validate(VideoBlock instance)
        {
            var emptyVideo = true;

            if (instance != null && string.IsNullOrWhiteSpace(instance.VideoEntry))
            {
                if (string.IsNullOrEmpty(instance.QBankKalturaId))
                {
                    if (!ContentReference.IsNullOrEmpty(instance.QBankMediaFile))
                    {
                        var contentLoader = ServiceLocator.Current.GetInstance<IContentLoader>();
                        if (contentLoader.TryGet<QBankMedia>(instance.QBankMediaFile, out var qbankMedia))
                        {
                            var qbankKalturaId = MediaHelpers.GetQBankKalturaId(qbankMedia);
                            if (!string.IsNullOrWhiteSpace(qbankKalturaId))
                            {
                                emptyVideo = false;
                            }
                        }
                    }

                    if (emptyVideo && !(instance is KalturaVideoBlock))
                    {
                        yield return new ValidationError
                        {
                            ErrorMessage = LocalizationService.Current.GetString("/validations/videoblock/emptyvideoentry"),
                            Severity = ValidationErrorSeverity.Warning,
                            PropertyName = nameof(instance.VideoEntry),
                            ValidationType = ValidationErrorType.AttributeMatched
                        };
                    }
                }
            }

            if (instance != null && !ContentReference.IsNullOrEmpty(instance.ThumbnailImage) && string.IsNullOrWhiteSpace(instance.AltText))
            {
                yield return new ValidationError
                {
                    ErrorMessage = LocalizationService.Current.GetString("/validations/alttext/required"),
                    Severity = ValidationErrorSeverity.Error,
                    PropertyName = nameof(instance.AltText),
                    ValidationType = ValidationErrorType.AttributeMatched
                };
            }

            if (instance != null && !string.IsNullOrWhiteSpace(instance.VideoEntry) && !ContentReference.IsNullOrEmpty(instance.QBankMediaFile))
            {
                var contentLoader = ServiceLocator.Current.GetInstance<IContentLoader>();
                if (contentLoader.TryGet<QBankMedia>(instance.QBankMediaFile, out var qbankMedia))
                {
                    var qbankKalturaId = MediaHelpers.GetQBankKalturaId(qbankMedia);
                    if (!string.IsNullOrWhiteSpace(qbankKalturaId))
                    {
                        yield return new ValidationError
                        {
                            ErrorMessage = string.Format(LocalizationService.Current.GetString("/validations/videoblock/conflictvideo")),
                            Severity = ValidationErrorSeverity.Warning,
                            PropertyName = nameof(instance.QBankMediaFile),
                            ValidationType = ValidationErrorType.AttributeMatched
                        };
                    }
                }
            }

            if (instance != null && !ContentReference.IsNullOrEmpty(instance.ThumbnailImage))
            {
                IContentLoader contentLoader = ServiceLocator.Current.GetInstance<IContentLoader>();
                var media = contentLoader.Get<QBankMedia>(instance.ThumbnailImage);
                if (media != null && media.MediaType != MediaType.Image)
                {
                    yield return new ValidationError
                    {
                        ErrorMessage = LocalizationService.Current.GetString("/validations/videoblock/wrongmainimage"),
                        Severity = ValidationErrorSeverity.Warning,
                        PropertyName = nameof(instance.ThumbnailImage),
                        ValidationType = ValidationErrorType.AttributeMatched,
                    };
                }
            }

            if (instance != null && instance.IsAudio && string.IsNullOrWhiteSpace(instance.VideoCaption))
            {
                yield return new ValidationError
                {
                    ErrorMessage = LocalizationService.Current.GetString("/validations/videoblock/mandatoryCaption"),
                    Severity = ValidationErrorSeverity.Error,
                    PropertyName = nameof(instance.VideoCaption),
                    ValidationType = ValidationErrorType.AttributeMatched,
                };
            }

        }
    }
}