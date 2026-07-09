using EPiServer.Framework.Localization;
using EPiServer.Validation;
using Ericsson.Core.Helpers;
using Ericsson.Core.Models.Pages;
using System.Collections.Generic;
using System.Linq;

namespace Ericsson.Core.Business.Validations
{
    /// <summary>
    /// Validation for Generic List Page
    /// </summary>
    public class GenericListPageValidation : IValidate<GenericListPage>
    {
        public IEnumerable<ValidationError> Validate(GenericListPage instance)
        {
            //Validate mandatory to add at least one parameter ContentTypeTags or ContentInternalTags
            if (instance.ContentTypeTags == null && instance.ContentInternalTags == null)
            {
                yield return new ValidationError
                {
                    ErrorMessage = LocalizationService.Current.GetString("/validations/genericlistpage/invalidparameter"),
                    Severity = ValidationErrorSeverity.Error,
                    PropertyName = nameof(instance.ContentTypeTags),
                    ValidationType = ValidationErrorType.AttributeMatched
                };
            }

            //Error if ContentTypeTags haven't contain Podcast or Video tag when EnablePodcastRss is checked
            if (instance.ContentTypeTags == null && instance.EnablePodcastRss)
            {
                yield return new ValidationError
                {
                    ErrorMessage = LocalizationService.Current.GetString("/validations/genericlistpage/podcastselected"),
                    Severity = ValidationErrorSeverity.Error,
                    PropertyName = nameof(instance.ContentTypeTags),
                    ValidationType = ValidationErrorType.AttributeMatched
                };
            }
            else if (instance.ContentTypeTags != null && instance.EnablePodcastRss)
            {
                var listName = ViewModelHelpers.ConvertToListName(instance.ContentTypeTags).Distinct().ToList();

                if (!ValidContentType(listName))
                {
                    yield return new ValidationError
                    {
                        ErrorMessage = LocalizationService.Current.GetString("/validations/genericlistpage/podcastselected"),
                        Severity = ValidationErrorSeverity.Error,
                        PropertyName = nameof(instance.ContentTypeTags),
                        ValidationType = ValidationErrorType.AttributeMatched
                    };
                }
            }

            if (!instance.DisplayCategoryFilter && !instance.DisplayPublishDateFilter && !instance.DisplayLocationFilter)
            {
                yield return new ValidationError
                {
                    ErrorMessage = LocalizationService.Current.GetString("/validations/genericlistpage/at_least_one_filter_must_be_selected"),
                    Severity = ValidationErrorSeverity.Error,
                    PropertyName = nameof(instance.DisplayCategoryFilter),
                    RelatedProperties = new string[] { nameof(instance.DisplayPublishDateFilter), nameof(instance.DisplayLocationFilter) },
                    ValidationType = ValidationErrorType.PropertyValidation,
                };
            }
        }

        private static bool ValidContentType(List<string> listName)
        {
            if (listName == null || !listName.Any()) return false;
            return listName.Count <= 2 && listName.All(name => name.Equals(Global.ContentTypeName.Podcast) || name.Equals(Global.ContentTypeName.Video));
        }
    }
}