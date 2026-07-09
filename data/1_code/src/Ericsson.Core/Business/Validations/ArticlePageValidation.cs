using EPiServer;
using EPiServer.Core;
using EPiServer.Find.Cms;
using EPiServer.Framework.Localization;
using EPiServer.ServiceLocation;
using EPiServer.Validation;
using Ericsson.Core.Models.Blocks;
using Ericsson.Core.Models.Pages;
using System.Collections.Generic;
using System.Linq;
using Ericsson.Core.Models.Interfaces;

namespace Ericsson.Core.Business.Validations
{
    /// <summary>
    /// Validator for Article Page
    /// </summary>
    public class ArticlePageValidation : IValidate<ArticlePage>
    {
        public IEnumerable<ValidationError> Validate(ArticlePage instance)
        {
            if (instance != null)
            {
                var firstContentArea = instance.Property.Where(p =>
                    p.Name.Equals("ContentAreaMainBodyWidth") && p.Value != null &&
                    p.PropertyValueType == typeof(ContentArea));
                var contentRepository = ServiceLocator.Current.GetInstance<IContentRepository>();

                foreach (var property in firstContentArea)
                {
                    if (property.Value is ContentArea contentArea)
                        foreach (var item in contentArea.Items)
                        {
                            if (contentRepository.TryGet(item.ContentLink, out IContent content)
                                && content is IFullWidthBlock)
                            {
                                yield return new ValidationError
                                {
                                    ErrorMessage =
                                        string.Format(
                                            LocalizationService.Current.GetString(
                                                "/validations/articlepage/invalidcontentarea"),
                                            content.ContentTypeName(), property.TranslateDisplayName()),
                                    PropertyName = property.TranslateDisplayName(),
                                    ValidationType = ValidationErrorType.AttributeMatched,
                                    Severity = ValidationErrorSeverity.Error,
                                };
                            }
                        }
                }

                if (!instance.ShowLeftMenu && instance.ShowLeftMenuOnlyOneParentPage)
                {
                    yield return new ValidationError
                    {
                        ErrorMessage =
                            LocalizationService.Current.GetString(
                                "/validations/publiccontentpage/showleftmenuonlyoneparentpage"),
                        PropertyName = nameof(instance.ShowLeftMenuOnlyOneParentPage),
                        Severity = ValidationErrorSeverity.Warning,
                        ValidationType = ValidationErrorType.StorageValidation
                    };
                }
            }
        }
    }
}