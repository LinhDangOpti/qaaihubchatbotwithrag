using System.Collections.Generic;
using System.Linq;
using EPiServer;
using EPiServer.Core;
using EPiServer.Core.Html.StringParsing;
using EPiServer.Framework.Localization;
using EPiServer.Validation;
using Ericsson.Core.Business.Attributes;

namespace Ericsson.Core.Business.Validations;

public class AllowedBlocksInTinyMceValidation : IValidate<IContent>
{
    private readonly IContentLoader _contentLoader;
    const string CommonPropertyName = "CommonPropertyName";
    
    public AllowedBlocksInTinyMceValidation(IContentLoader contentLoader)
    {
        _contentLoader = contentLoader;
    }

    public IEnumerable<ValidationError> Validate(IContent instance)
    {
        if (instance == null)
        {
            yield break;
        }

        var tinyMceProperties = instance.Property
            .Where(p => p.Value != null && p.PropertyValueType == typeof(XhtmlString));

        foreach (var tinyMceProperty in tinyMceProperties)
        {
            var tinyMceValue = tinyMceProperty.Value as XhtmlString;
            var fragments = tinyMceValue?.Fragments.Where(fragment => fragment is ContentFragment).ToList();

            // If there are no blocks in the TinyMce property, skip validation for this property
            if (fragments is {Count: 0})
            {
                continue;
            }

            foreach (var fragment in fragments)
            {
                if (fragment is not ContentFragment contentFragment || contentFragment.ContentLink == null) continue;
                if (!_contentLoader.TryGet<BlockData>(contentFragment.ContentLink, out var blockData))
                {
                    // If the block cannot be loaded, skip validation for this fragment
                    continue;
                }

                var originalBlockType = blockData.GetOriginalType();
                var attribute = originalBlockType
                    .GetCustomAttributes(typeof(AllowedBlocksInTinyMceAttribute), false)
                    .OfType<AllowedBlocksInTinyMceAttribute>().FirstOrDefault();

                if (attribute == null)
                {
                    // If no AllowedBlocksInTinyMceAttribute is found, skip validation for this block
                    continue;
                }

                var instanceType = instance.GetOriginalType();
                var allowedContentTypes = attribute.AllowedContentTypes ?? [];
                if (!allowedContentTypes.Any())
                {
                    yield return new ValidationError
                    {
                        ErrorMessage =  string.Format(
                        LocalizationService.Current.GetString("/validations/shared/typeNotAllowInXhtmlString"),
                        LocalizationService.Current.GetString($"/contenttypes/{originalBlockType.Name}/name")),
                        ValidationType = ValidationErrorType.AttributeMatched,
                        Severity = ValidationErrorSeverity.Error,
                        PropertyName = CommonPropertyName
                    };
                    continue;
                }
                if (allowedContentTypes.Any(type => !type.IsAssignableTo(instanceType)))
                {
                    var errorMessage =
                        Global.ValidationMessageHelper.BlockTypeIsOnlyAllowed(originalBlockType, allowedContentTypes);
                    yield return new ValidationError
                    {
                        ErrorMessage = errorMessage,
                        ValidationType = ValidationErrorType.AttributeMatched,
                        Severity = ValidationErrorSeverity.Error,
                        PropertyName = CommonPropertyName
                    };
                }
            }
        }
    }
}