using EPiServer;
using EPiServer.Core;
using EPiServer.Framework.Localization;
using EPiServer.ServiceLocation;
using EPiServer.Validation;
using Ericsson.Core.Helpers;
using Ericsson.Core.Models.Pages;
using Qbank.Connector.Core.Utils.Models;
using Qbank.Connector.EpiCore.Extend.Models;
using System.Collections.Generic;

namespace Ericsson.Core.Business.Validations
{
    /// <summary>
    /// Validation for Video Page
    /// </summary>
    public class VideoPageValidation : IValidate<VideoPage>
    {
        public IEnumerable<ValidationError> Validate(VideoPage instance)
        {
            if (instance != null && !string.IsNullOrWhiteSpace(instance.VideoId) && !ContentReference.IsNullOrEmpty(instance.QBankMediaFile))
            {
                var contentLoader = ServiceLocator.Current.GetInstance<IContentLoader>();
                if (contentLoader.TryGet<QBankMedia>(instance.QBankMediaFile, out var qbankMedia))
                {
                    var qbankKalturaId = MediaHelpers.GetQBankKalturaId(qbankMedia);
                    if (!string.IsNullOrWhiteSpace(qbankKalturaId))
                    {
                        yield return new ValidationError
                        {
                            ErrorMessage = string.Format(LocalizationService.Current.GetString("/validations/videopage/conflictvideo")),
                            Severity = ValidationErrorSeverity.Warning,
                            PropertyName = nameof(instance.QBankMediaFile),
                            ValidationType = ValidationErrorType.AttributeMatched
                        };
                    }
                }
            }

            if (instance != null && !ContentReference.IsNullOrEmpty(instance.MainImage))
            {
                var contentLoader = ServiceLocator.Current.GetInstance<IContentLoader>();
                if(contentLoader.TryGet<QBankMedia>(instance.MainImage, out var media))
                {
                    if (media != null && media.MediaType != MediaType.Image)
                    {
                        yield return new ValidationError
                        {
                            ErrorMessage = LocalizationService.Current.GetString("/validations/videopage/wrongmainimage"),
                            Severity = ValidationErrorSeverity.Warning,
                            PropertyName = nameof(instance.MainImage),
                            ValidationType = ValidationErrorType.AttributeMatched,
                        };
                    }
                }
                
            }

        }
    }
}