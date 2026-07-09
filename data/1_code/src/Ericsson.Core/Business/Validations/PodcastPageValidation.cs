using EPiServer.Framework.Localization;
using EPiServer.Validation;
using Ericsson.Core.Models.Pages;
using System.Collections.Generic;

namespace Ericsson.Core.Business.Validations
{
    /// <summary>
    /// Validation for podcast page
    /// </summary>
    public class PodcastPageValidation : IValidate<PodcastPage>
    {
        public IEnumerable<ValidationError> Validate(PodcastPage instance)
        {
            if (string.IsNullOrWhiteSpace(instance.Heading))
            {
                yield return new ValidationError
                {
                    ErrorMessage = string.Format(LocalizationService.Current.GetString("/validations/mustbeentered"), "Heading text"),
                    Severity = ValidationErrorSeverity.Error,
                    PropertyName = nameof(instance.Heading),
                    ValidationType = ValidationErrorType.AttributeMatched
                };
            }

            if (instance.SeriesTag == null)
            {
                yield return new ValidationError
                {
                    ErrorMessage = string.Format(LocalizationService.Current.GetString("/validations/shouldnotbeempty"), "Series"),
                    Severity = ValidationErrorSeverity.Warning,
                    PropertyName = nameof(instance.SeriesTag),
                    ValidationType = ValidationErrorType.AttributeMatched
                };
            }

            if (instance.EpisodeNumber is < 1 or > 1000)
            {
                yield return new ValidationError
                {
                    ErrorMessage = LocalizationService.Current.GetString("/validations/podcastpage/musthavevalue"),
                    Severity = ValidationErrorSeverity.Error,
                    PropertyName = nameof(instance.EpisodeNumber),
                    ValidationType = ValidationErrorType.AttributeMatched
                };
            }

            
            if (string.IsNullOrWhiteSpace(instance.AudioId) && (instance.QBankMediaFile == null || string.IsNullOrWhiteSpace(instance.QBankKalturaId)))
            {
                yield return new ValidationError
                {
                    ErrorMessage = string.Format(LocalizationService.Current.GetString("/validations/musthaveavalue"), "Kaltura audio ID"),
                    Severity = ValidationErrorSeverity.Error,
                    PropertyName = nameof(instance.AudioId),
                    ValidationType = ValidationErrorType.AttributeMatched
                };
            }

            if (instance.ContributorTags == null || instance.ContributorTags.Count == 0)
            {
                yield return new ValidationError
                {
                    ErrorMessage = LocalizationService.Current.GetString("/validations/podcastpage/atleastone"),
                    Severity = ValidationErrorSeverity.Error,
                    PropertyName = nameof(instance.ContributorTags),
                    ValidationType = ValidationErrorType.AttributeMatched,
                };
            }
        }
    }
}