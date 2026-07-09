using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using EPiServer;
using EPiServer.Core;
using EPiServer.Framework.Localization;
using EPiServer.ServiceLocation;
using EPiServer.Validation;
using Ericsson.Core.Models.Blocks;
using Ericsson.Core.Models.Pages;
using Ericsson.Core.Models.Pages.Abstractions;
using Ericsson.Core.Services.Interfaces.Configuration;
using Ericsson.Core.Services.Interfaces.Logging;
using ValidationError = EPiServer.Validation.ValidationError;

namespace Ericsson.Core.Business.Attributes
{
    /// <summary>
    /// Prevent editor adding wrong tag to tag container
    /// </summary>
    [AttributeUsage(AttributeTargets.Property | AttributeTargets.Field)]
    public class TagRestrictionAttribute : ValidationAttribute
    {
        private readonly ISettingRepository _settingRepository =
            ServiceLocator.Current.GetInstance<ISettingRepository>();

        private readonly IContentRepository _contentRepository =
            ServiceLocator.Current.GetInstance<IContentRepository>();

        private readonly IWebsiteLogger _websiteLogger = ServiceLocator.Current.GetInstance<IWebsiteLogger>();

        public bool IsContentTypeTagAllowed { get; set; }
        public bool IsCategoryTagAllowed { get; set; }
        public bool IsInternalTagAllowed { get; set; }

        public IEnumerable<ValidationError> ValidateTrashedTags(string propertyName, object propertyValue)
        {
            var validationErrors = new List<ValidationError>();
            var trashedTagsList = new List<bool>();
            if (propertyValue is IList<ContentReference> contentReferences)
            {
                foreach (var reference in contentReferences.Where(c => !ContentReference.IsNullOrEmpty(c)))
                {
                    var tagPage = _contentRepository.Get<TagPage>(reference);
                    trashedTagsList.Add(tagPage.IsDeleted);
                }
            }

            if (propertyValue is PageReference pageRef && !ContentReference.IsNullOrEmpty(pageRef))
            {
                var tagPage = _contentRepository.Get<TagPage>(pageRef);
                trashedTagsList.Add(tagPage.IsDeleted);
            }

            if (trashedTagsList.Where(t => t).ToList().Any())
            {
                var error = new ValidationError
                {
                    ErrorMessage =
                        string.Format(LocalizationService.Current.GetString("/validations/tagrestriction/trashed_tag")),
                    PropertyName = propertyName,
                    Severity = ValidationErrorSeverity.Error,
                    ValidationType = ValidationErrorType.AttributeMatched
                };
                validationErrors.Add(error);
                return validationErrors;
            }

            return validationErrors;
        }

        protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        {
            try
            {
                IList<KeyValuePair<string, bool>> results = new List<KeyValuePair<string, bool>>();

                bool isValidData;

                if (value is IList<ContentReference> contentReferences)
                {
                    foreach (var reference in contentReferences.Where(c => !ContentReference.IsNullOrEmpty(c)))
                    {
                        var tagPage = _contentRepository.Get<TagPage>(reference);
                        // if tag is trashed throw another error message
                        if (tagPage.IsDeleted)
                        {
                            results.Add(new KeyValuePair<string, bool>(tagPage.Name, true));
                            continue;
                        }

                        var parent = _contentRepository.GetAncestors(reference).FirstOrDefault();
                        isValidData = ValidateInvalidTags(parent, validationContext.ObjectInstance);
                        results.Add(new KeyValuePair<string, bool>(tagPage.Name, isValidData));
                    }
                }

                if (value is PageReference pageRef && !ContentReference.IsNullOrEmpty(pageRef))
                {
                    var tagPage = _contentRepository.Get<TagPage>(pageRef);
                    // if tag is trashed throw another error message
                    if (tagPage.IsDeleted)
                    {
                        results.Add(new KeyValuePair<string, bool>(tagPage.Name, true));
                    }
                    else
                    {
                        var ancestors = _contentRepository.GetAncestors(pageRef);
                        var parent = ancestors.FirstOrDefault();
                        isValidData = ValidateInvalidTags(parent, validationContext.ObjectInstance);
                        results.Add(new KeyValuePair<string, bool>(tagPage.Name, isValidData));
                    }
                }

                if (results.Any())
                {
                    var invalidTagPages = (from result in results where !result.Value select result.Key).ToList();

                    if (invalidTagPages.Any())
                    {
                        return new ValidationResult(GenerateValidationMessage(invalidTagPages, validationContext),
                            new[] { validationContext.MemberName });
                    }
                }

                return null;
            }
            catch (Exception e)
            {
                _websiteLogger.Error(e, "Validate tag error");
                return new ValidationResult($"Validate Tag got error: {e.Message}");
            }
        }

        /// <summary>
        /// Validate if dragged tags belongs to correct tag type.
        /// Eg: Content Type tag field only accepts tag page belongs to Content type folder
        /// </summary>
        /// <param name="tagContainer"></param>
        /// <param name="instance"></param>
        /// <returns></returns>
        private bool ValidateInvalidTags(IContent tagContainer, object instance)
        {
            SiteSettingsPage siteSettings = null;

            switch (instance)
            {
                case PublicContentPage page:
                {
                    var nodeRef = ContentReference.IsNullOrEmpty(page.ContentLink) ? page.ParentLink : page.ContentLink;
                    siteSettings = _settingRepository.GetSiteSettingsForContent(nodeRef);
                    break;
                }
                case SiteBlockData:
                    siteSettings = _settingRepository.GetGlobalSiteSettings();
                    break;
                case SiteSettingsPage settingsPage:
                    siteSettings = settingsPage;
                    break;
            }

            if (siteSettings == null)
                return true;

            // Get tag container from site settings
            var contentTypeTagContainer = siteSettings.ContentTypeContainer;
            var categoryTagContainer = siteSettings.CategoryTagContainer;
            var internalTagContainer = siteSettings.InternalTagContainer;

            // Because tag container pages are setup in site settings so we check the tag page's parent with these tag container pages
            if (IsContentTypeTagAllowed && !ContentReference.IsNullOrEmpty(contentTypeTagContainer) &&
                !tagContainer.ContentLink.CompareToIgnoreWorkID(contentTypeTagContainer))
            {
                return false;
            }

            if (IsCategoryTagAllowed && !ContentReference.IsNullOrEmpty(categoryTagContainer) &&
                !tagContainer.ContentLink.CompareToIgnoreWorkID(categoryTagContainer))
            {
                return false;
            }

            if (IsInternalTagAllowed && !ContentReference.IsNullOrEmpty(internalTagContainer) &&
                !tagContainer.ContentLink.CompareToIgnoreWorkID(internalTagContainer))
            {
                return false;
            }

            return true;
        }

        private string GenerateValidationMessage(IEnumerable<string> invalidData,
            ValidationContext validationContext)
        {
            var allowedTags = new List<string>();

            if (IsContentTypeTagAllowed)
                allowedTags.Add("content type tag");

            if (IsCategoryTagAllowed)
                allowedTags.Add("category tag");

            if (IsInternalTagAllowed)
                allowedTags.Add("internal tag");

            var message = string.Format(
                LocalizationService.Current.GetString("/validations/tagrestriction/invalid_tag"),
                validationContext.DisplayName, string.Join(", ", allowedTags), string.Join(", ", invalidData));

            return message;
        }
    }
}