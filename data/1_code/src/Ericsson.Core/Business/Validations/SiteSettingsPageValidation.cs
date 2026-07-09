using EPiServer;
using EPiServer.Core;
using EPiServer.Framework.Localization;
using EPiServer.SpecializedProperties;
using EPiServer.Validation;
using EPiServer.Web.Routing;
using Ericsson.Core.ContentProviders.PropertyDefinition;
using Ericsson.Core.Models.Pages;
using Ericsson.Core.Models.Pages.Abstractions;
using System.Collections.Generic;
using System.Linq;
using EPiServer.ServiceLocation;
using Ericsson.Core.Helpers;
using Ericsson.Core.Models.Media;

namespace Ericsson.Core.Business.Validations
{
    /// <summary>Custom validation class for Site settings page.</summary>
    public class SiteSettingsPageValidation : IValidate<SiteSettingsPage>
    {
        /// <summary>Validates the specified instance.</summary>
        /// <param name="instance">The instance.</param>
        /// <returns></returns>
        public IEnumerable<ValidationError> Validate(SiteSettingsPage instance)
        {
            // Loop through 4 footer columns to identify the footer column that has link to non-public page (eg: Settings page, Placeholder page).
            for (var i = 1; i < 5; i++)
            {
                var property = instance.Property["FooterColumn" + i + "Links"];
                if (property != null)
                {
                    if (property.Value is ContentArea area && area.Items.Any())
                    {
                        // Check if content area has any link to non public content page.
                        foreach (var item in area.Items)
                        {
                            var targetContent = item.GetContent();
                            if (targetContent != null && targetContent is PageData && !(targetContent is PublicContentPage))
                            {
                                yield return new ValidationError
                                {
                                    ErrorMessage = string.Format(LocalizationService.Current.GetString("/validations/sitesettingspage/footercolumnnonpubliccontent"), i),
                                    RelatedProperties = new[] { "FooterColumn" + i + "Links" },
                                    Severity = ValidationErrorSeverity.Error,
                                    PropertyName = "FooterColumn" + i + "Links",
                                    ValidationType = ValidationErrorType.AttributeMatched
                                };

                                break;
                            }
                        }
                    }

                    if (property.Value is LinkItemCollection links && links.Any())
                    {
                        // Check if content area has any link to non public content page.
                        foreach (var link in links)
                        {
                            var targetContent = UrlResolver.Current.Route(new UrlBuilder(link.Href));
                            if (targetContent != null && targetContent is PageData && !(targetContent is PublicContentPage))
                            {
                                yield return new ValidationError
                                {
                                    ErrorMessage = string.Format(LocalizationService.Current.GetString("/validations/sitesettingspage/footercolumnnonpubliccontent"), i),
                                    RelatedProperties = new[] { "FooterColumn" + i + "Links" },
                                    Severity = ValidationErrorSeverity.Error,
                                    PropertyName = "FooterColumn" + i + "Links",
                                    ValidationType = ValidationErrorType.AttributeMatched
                                };

                                break;
                            }
                        }
                    }
                }
            }

            if (instance.EnableChatbot && !IsValidChatbotUrl(instance.ChatBotUrl))
            {
                yield return new ValidationError
                {
                    ErrorMessage = string.Format(LocalizationService.Current.GetString("/validations/sitesettingspage/chat_bot_url_invalid")),
                    Severity = ValidationErrorSeverity.Error,
                    PropertyName = nameof(instance.ChatBotUrl),
                    RelatedProperties = new[] { nameof(instance.EnableChatbot) },
                    ValidationType = ValidationErrorType.AttributeMatched,
                };
            }

            if (instance.EnableChatBotForAnonymousUser && !IsValidChatbotUrl(instance.ChatBotForAnonymousUserUrl))
            {
                yield return new ValidationError
                {
                    ErrorMessage = string.Format(LocalizationService.Current.GetString("/validations/sitesettingspage/chat_bot_url_invalid")),
                    Severity = ValidationErrorSeverity.Error,
                    PropertyName = nameof(instance.ChatBotForAnonymousUserUrl),
                    RelatedProperties = new[] { nameof(instance.EnableChatBotForAnonymousUser) },
                    ValidationType = ValidationErrorType.AttributeMatched,
                };
            }

            var providerList = instance
                ?.ProvidersMapped?.OfType<IMappedProvider>()?.ToList() ?? new List<IMappedProvider>(0);

            if (providerList.Any())
            {
                if (string.IsNullOrWhiteSpace(instance.ProviderLanguageList))
                {
                    yield return new ValidationError()
                    {
                        PropertyName = instance.GetPropertyName(m => m.ProviderLanguageList),
                        ErrorMessage = "Language is required when providers existed",
                        Severity = ValidationErrorSeverity.Error,
                        ValidationType = ValidationErrorType.StorageValidation
                    };
                }

                if (instance.AvailableTypesReferences?.Any() != true)
                {
                    yield return new ValidationError()
                    {
                        PropertyName = instance.GetPropertyName(m => m.AvailableTypesReferences),
                        ErrorMessage = "Content Type is required when providers existed",
                        Severity = ValidationErrorSeverity.Error,
                        ValidationType = ValidationErrorType.StorageValidation
                    };
                }


                var duplicateProvider = providerList.GroupBy(m => m.ToFolder).FirstOrDefault(m => m.Count() >= 2);
                if (duplicateProvider != null)
                {
                    yield return new ValidationError()
                    {
                        ErrorMessage = $"Duplicate entry folder {duplicateProvider.Key}",
                        Severity = ValidationErrorSeverity.Error,
                        PropertyName = nameof(SiteSettingsPage.ProvidersMapped),
                    };
                }

                foreach (var mappedProvider in providerList)
                {
                    if (mappedProvider.FromFolder == null && mappedProvider.ChildrenReferences?.Any() != true)
                    {
                        yield return new ValidationError()
                        {
                            ErrorMessage = $"Item ToFolder: {mappedProvider.ToFolder} Must exist From folder or any children references ",
                            Severity = ValidationErrorSeverity.Error,
                            PropertyName = nameof(SiteSettingsPage.ProvidersMapped),
                        };
                    }
                }
            }

            if (!string.IsNullOrEmpty(instance.WordCloudRelatedContentAreas) &&
                !string.IsNullOrEmpty(instance.BrightEdgeRelatedContentAreas))
            {
                var wordCloudList = instance.WordCloudRelatedContentAreas.Split(',');
                var brightEdgeList = instance.BrightEdgeRelatedContentAreas.Split(",");

                var duplicatedItems = wordCloudList.Where(i => brightEdgeList.Contains(i)).ToList();

                if (duplicatedItems.Any())
                {
                    yield return new ValidationError
                    {
                        ErrorMessage = string.Format(LocalizationService.Current.GetString("/validations/sitesettingspage/related_content_source_conflict"),
                            string.Join(",", duplicatedItems),
                            duplicatedItems.Count <= 1 ? "is" : "are"),
                        Severity = ValidationErrorSeverity.Error,
                        PropertyName = nameof(instance.WordCloudRelatedContentAreas),
                        ValidationType = ValidationErrorType.AttributeMatched,
                    };
                }
            }
            
            // throw error if list mails have duplicated or invalid mail
            if (instance.JobNotificationEmails?.Any() == true)
            {
                var invalidMails = new List<string>();
                var duplicateMails = new List<string>();
                foreach (var mailGrouping in instance.JobNotificationEmails.Select(s => s.ToLowerInvariant()).GroupBy(s=>s))
                {
                    if (!StringHelpers.IsEmailValid(mailGrouping.Key))
                    {
                        invalidMails.Add(mailGrouping.Key);
                        continue;
                    }

                    if (mailGrouping.Count() > 1)
                    {
                        duplicateMails.Add(mailGrouping.Key);
                    }
                }

                ValidationError CreateMailError(string message)
                {
                    return new ValidationError
                    {
                        Severity = ValidationErrorSeverity.Error,
                        ErrorMessage = message,
                        ValidationType = ValidationErrorType.PropertyValidation,
                        PropertyName = nameof(instance.JobNotificationEmails),
                    };
                }

                if (invalidMails.Any())
                {
                    var invalidEmailsStr = string.Join(",", invalidMails);
                    var message =
                        string.Format(
                            LocalizationService.Current.GetString(
                                "/validations/sitesettingspage/invalidJobNotificationEmail"), invalidEmailsStr);
                    yield return CreateMailError(message);
                }

                if (duplicateMails.Any())
                {
                    var duplicateMailsError = string.Join(",", duplicateMails);
                    var message =
                        string.Format(
                            LocalizationService.Current.GetString(
                                "/validations/sitesettingspage/duplicateJobNotificationEmail"), duplicateMailsError);
                    yield return CreateMailError(message);
                }
              
            }
            
            // Validation for page recommendation settings
            if (instance.NumberOfVisitWeightage + instance.ScrollPercentageWeightage + instance.TimeSpentWeightage > 100)
            {
                yield return new ValidationError
                {
                    ErrorMessage = string.Format(LocalizationService.Current.GetString("/validations/sitesettingspage/pageRecommendationWeightage")),
                    Severity = ValidationErrorSeverity.Error,
                    PropertyName = nameof(instance.NumberOfVisitWeightage),
                    ValidationType = ValidationErrorType.AttributeMatched,
                };
            }

            if (ContentReference.IsNullOrEmpty(instance.OriginQbankMediaIds)) yield break;

            var contentRepos = ServiceLocator.Current.GetInstance<IContentRepository>();

            var checkExcelFile = contentRepos.TryGet(instance.OriginQbankMediaIds, out OfficeFile excelFile);

            var excelMimeTypes = Global.ExcelFileExtension.ExcelExtensions.Select(MimeTypeHelper.GetMimeTypeForFileExtension).ToList();

            if (!(checkExcelFile && excelMimeTypes.Contains(excelFile.MimeType)))
            {
                yield return new ValidationError
                {
                    ErrorMessage = string.Format(LocalizationService.Current.GetString("/validations/sitesettingspage/invalidexcelfile")),
                    Severity = ValidationErrorSeverity.Error,
                    PropertyName = nameof(instance.OriginQbankMediaIds),
                    ValidationType = ValidationErrorType.AttributeMatched,
                };
            }
        }

        private bool IsValidChatbotUrl(string text)
        {
            return !string.IsNullOrEmpty(text) && (text.ToLower().StartsWith(@"http://") || text.ToLower().StartsWith(@"https://"));
        }
    }
}
