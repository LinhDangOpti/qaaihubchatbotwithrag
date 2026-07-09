using EPiServer;
using EPiServer.Core;
using EPiServer.Framework.Localization;
using EPiServer.ServiceLocation;
using EPiServer.Validation;
using Ericsson.Core.Models.Blocks;
using Qbank.Connector.Core.Utils.Models;
using Qbank.Connector.EpiCore.Extend.Models;
using System.Collections.Generic;

namespace Ericsson.Core.Business.Validations
{
    /// <summary>
    /// Validation for Teaser Editorial With Video Block
    /// </summary>
    public class TeaserEditorialWithVideoBlockValidation : IValidate<TeaserEditorialWithVideoBlock>
    {
        public IEnumerable<ValidationError> Validate(TeaserEditorialWithVideoBlock instance)
        {
            if (instance != null)
            {
                if (!string.IsNullOrWhiteSpace(instance.LinkTitle) && instance.Link == null)
                {
                    yield return new ValidationError
                    {
                        ErrorMessage = string.Format(LocalizationService.Current.GetString("/validations/shouldnotbeempty"), "Button link"),
                        Severity = ValidationErrorSeverity.Warning,
                        PropertyName = "Link",
                        ValidationType = ValidationErrorType.AttributeMatched
                    };
                }

                if (string.IsNullOrWhiteSpace(instance.LinkTitle) && instance.Link != null && instance.ShowTeaserAsButton)
                {
                    yield return new ValidationError
                    {
                        ErrorMessage = string.Format(LocalizationService.Current.GetString("/validations/shouldnotbeempty"), "Button text"),
                        Severity = ValidationErrorSeverity.Warning,
                        PropertyName = "LinkTitle",
                        ValidationType = ValidationErrorType.AttributeMatched
                    };
                }

                if (!ContentReference.IsNullOrEmpty(instance.ThumbnailImage))
                {
                    if (string.IsNullOrWhiteSpace(instance.AltText))
                    {
                        yield return new ValidationError
                        {
                            ErrorMessage = LocalizationService.Current.GetString("/validations/alttext/required"),
                            Severity = ValidationErrorSeverity.Error,
                            PropertyName = nameof(instance.AltText),
                            ValidationType = ValidationErrorType.AttributeMatched
                        };
                    }

                    IContentLoader contentLoader = ServiceLocator.Current.GetInstance<IContentLoader>();
                    var media = contentLoader.Get<QBankMedia>(instance.ThumbnailImage);
                    if (media != null && media.MediaType != MediaType.Image)
                    {
                        yield return new ValidationError
                        {
                            ErrorMessage = LocalizationService.Current.GetString("/validations/teasereditorialwithvideoblock/wrong_media_type"),
                            Severity = ValidationErrorSeverity.Warning,
                            PropertyName = nameof(instance.ThumbnailImage),
                            ValidationType = ValidationErrorType.AttributeMatched,
                        };
                    }
                }

                if (!ContentReference.IsNullOrEmpty(instance.QBankMediaFile))
                {
                    IContentLoader contentLoader = ServiceLocator.Current.GetInstance<IContentLoader>();
                    var media = contentLoader.Get<QBankMedia>(instance.QBankMediaFile);
                    if (media != null
                        && media.MediaType != MediaType.Video
                        && !media.MimeType.StartsWith("audio/", System.StringComparison.OrdinalIgnoreCase))
                    {
                        yield return new ValidationError
                        {
                            ErrorMessage = LocalizationService.Current.GetString("/validations/teasereditorialwithvideoblock/wrong_media_type"),
                            Severity = ValidationErrorSeverity.Warning,
                            PropertyName = nameof(instance.QBankMediaFile),
                            ValidationType = ValidationErrorType.AttributeMatched,
                        };
                    }

                    if (!string.IsNullOrWhiteSpace(instance.Video))
                    {
                        yield return new ValidationError
                        {
                            ErrorMessage = LocalizationService.Current.GetString("/validations/teasereditorialwithvideoblock/video_audio_connector_conflicts"),
                            Severity = ValidationErrorSeverity.Warning,
                            PropertyName = nameof(instance.QBankMediaFile),
                            RelatedProperties = new[] { nameof(instance.Video) },
                            ValidationType = ValidationErrorType.AttributeMatched,
                        };
                    }
                }
            }
        }
    }
}