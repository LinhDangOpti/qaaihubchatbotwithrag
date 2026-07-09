using EPiServer;
using EPiServer.Core;
using EPiServer.Find.Cms;
using EPiServer.Framework.Localization;
using EPiServer.ServiceLocation;
using EPiServer.Validation;
using Ericsson.Core.Models.Blocks;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Ericsson.Core.Business.Attributes;

namespace Ericsson.Core.Business.Validations
{
    public class HeroSectionValidation : IValidate<IContent>
    {
        /// <summary>
        /// Validation for Hero section in every page
        /// </summary>
        /// <param name="instance"></param>
        /// <returns></returns>
        public IEnumerable<ValidationError> Validate(IContent instance)
        {
            if (instance != null)
            {
                if (instance.GetOriginalType().GetCustomAttributes<CustomValidateContent>(false).Any())
                {
                    yield break;
                }

                var areaProps = instance.Property.Where(p => !p.Name.Equals("HeroSection") && p.Value != null && p.PropertyValueType == typeof(ContentArea));
                var contentRepository = ServiceLocator.Current.GetInstance<IContentRepository>();
                IContent content;

                foreach (var property in areaProps)
                {
                    var contentArea = property.Value as ContentArea;
                    foreach (var item in contentArea.Items)
                    {
                        if (contentRepository.TryGet(item.ContentLink, out content) && (content is IHeroSectionItem))
                        {
                            yield return new ValidationError
                            {
                                ErrorMessage = string.Format(LocalizationService.Current.GetString("/validations/bigheroblock/invalidcontentarea"), content.ContentTypeName(), property.TranslateDisplayName()),
                                PropertyName = property.TranslateDisplayName(),
                                ValidationType = ValidationErrorType.AttributeMatched,
                                Severity = ValidationErrorSeverity.Error,
                            };
                        }
                    }
                }

            }
        }
    }
}