using System.Collections.Generic;
using System.Linq;
using EPiServer;
using EPiServer.Core;
using EPiServer.Core.Html.StringParsing;
using EPiServer.Find.Cms;
using EPiServer.Framework.Localization;
using EPiServer.ServiceLocation;
using EPiServer.Validation;
using Ericsson.Core.Models.Blocks;

namespace Ericsson.Core.Business.Validations;

public class MarketoBlockValidation : IValidate<MarketoBlock>
{
    private readonly IContentLoader _contentLoader;

    public MarketoBlockValidation(IContentLoader contentLoader)
    {
        _contentLoader = contentLoader;
    }

    public IEnumerable<ValidationError> Validate(MarketoBlock instance)
    {
        if (instance != null)
        {
            foreach (var property in instance.Property)
            {
                if (property?.Value != null && property.PropertyValueType == typeof(XhtmlString))
                {
                    var richText = property.Value as XhtmlString;
                    foreach (ContentFragment fragment in richText.Fragments.Where(x => x is ContentFragment))
                    {
                        if (!_contentLoader.TryGet(fragment.ContentLink, out IContent content)) continue;
                        if (content is not (TeaserEditorialWithVideoBlock or HighlightedTeaserBlock
                            or AutomatedHighlightBlock))
                        {
                            yield return new ValidationError
                            {
                                ErrorMessage = string.Format(LocalizationService.Current.GetString(
                                        "/validations/marketoblock/blocknotallowedinxhtmlstring"),
                                    content.ContentTypeName()),
                                PropertyName = property.TranslateDisplayName(),
                                Severity = ValidationErrorSeverity.Error,
                                ValidationType = ValidationErrorType.AttributeMatched
                            };
                        }
                    }
                }
            }
        }
    }
}