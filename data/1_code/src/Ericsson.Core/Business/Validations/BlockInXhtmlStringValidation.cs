using EPiServer;
using EPiServer.Core;
using EPiServer.Core.Html.StringParsing;
using EPiServer.Framework.Localization;
using EPiServer.ServiceLocation;
using EPiServer.Validation;
using Ericsson.Core.Models.Interfaces;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using EPiServer.Forms.Implementation.Elements;
using Ericsson.Core.Business.Attributes;
using Ericsson.Core.Business.Extensions;
using Ericsson.Core.Models.Blocks;
using Ericsson.Core.Models.Pages;

namespace Ericsson.Core.Business.Validations
{
    /// <summary>Validation class to ensure only block types implement IAllowedInXhtmlString interface can be dragged into the Xhtml string</summary>
    public class BlockInXhtmlStringValidation : IValidate<IContent>
    {
        private readonly IContentRepository _contentRepository;

        public BlockInXhtmlStringValidation(IContentRepository contentRepository)
        {
            _contentRepository = contentRepository;
        }

        public IEnumerable<ValidationError> Validate(IContent instance)
        {
            var validationErrors = new List<ValidationError>();
            // Ticket 11585 allow Markerto block's tinymce include various blocks
            if (instance == null  || instance is MarketoBlock) return validationErrors;

            // etr page or expandable block use custom attribute validation
            if (instance is EtrReportPage
                or EtrStartPage
                or SectionStartPage
                or ArticlePage
                or BlogPostPage
                or NewsItemPage
                or MarketingLandingPage
                or EventPage
                or ContributorPage
                or PodcastPage
                or TagPage
                or VideoPage
                or PressReleasePage
                or ChannelPartnerListPage)
            {
                var propertyInfos = instance.GetPropertyInfosFromContent();
                foreach (var property in instance.Property)
                {
                    if (property?.Value != null && property.PropertyValueType == typeof(XhtmlString))
                    {
                        if (!propertyInfos.TryGetValue(property.Name, out var propertyInfo)) continue;
                        var customAttribute =
                            propertyInfo.GetCustomAttribute<XhtmlStringNotAllowedBlockTypesAttribute>();
                        if (customAttribute != null)
                        {
                            validationErrors.AddRange(customAttribute.Validate(property.Name, instance));
                        }
                    }
                }
            }
            else
            {
                foreach (var property in instance.Property)
                {
                    if (property?.Value == null || property.PropertyValueType != typeof(XhtmlString)) continue;
                    
                    var richText = property.Value as XhtmlString;

                    // Get block from xhtml string to validate
                    foreach (ContentFragment fragment in richText.Fragments.Where(x => x is ContentFragment))
                    {
                        if(!_contentRepository.TryGet(fragment.ContentLink, out IContent content))
                            continue;

                        // New ticket 10689 requires tiny mce in block doesn't allow block inside except EpiForm block 
                        // in Expandable block and Expandable block in teaser editorial block
                        if (instance is BlockData && content is BlockData)
                        {
                            var isExcludedCase = (instance is ExpandableBlock && content is FormContainerBlock) ||
                                                 (instance is TeaserEditorialWithVideoBlock && content is ExpandableBlock);
                            if (!isExcludedCase)
                            {
                                validationErrors.Add(new ValidationError
                                {
                                    ErrorMessage =
                                        LocalizationService.Current.GetString(
                                            "/validations/blocknotallowedinxhtmlstringofblock"),
                                    PropertyName = property.TranslateDisplayName(),
                                    Severity = ValidationErrorSeverity.Error,
                                    ValidationType = ValidationErrorType.AttributeMatched
                                });
                            }
                        }
                        else if ((!(content is FormContainerBlock) && content is BlockData &&
                                  !(content is IAllowedInXhtmlString)) ||
                                 IsChartInTinyMceOfBlock(instance, content))
                        {
                            var errorMsg =
                                string.Format(
                                    LocalizationService.Current.GetString(
                                        "/validations/tinymce/blocknotallowedinxhtmlstring/pagetype"),
                                    content.Name);
                                
                            validationErrors.Add(new ValidationError
                            {
                                ErrorMessage = errorMsg,
                                PropertyName = property.TranslateDisplayName(),
                                Severity = ValidationErrorSeverity.Error,
                                ValidationType = ValidationErrorType.AttributeMatched
                            });
                        }
                    }
                }
            }

            return validationErrors;
        }

        private bool IsChartInTinyMceOfBlock(IContent instance, IContent content)
        {
            return instance is BlockData && content is LineChartBlock or BarChartBlock or DonutChartBlock or AreaChartBlock or BubbleChartBlock;
        }
    }
}