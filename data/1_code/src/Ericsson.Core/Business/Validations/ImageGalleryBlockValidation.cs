using System.Collections.Generic;
using System.Linq;
using EPiServer.Core;
using EPiServer.Framework.Localization;
using EPiServer.Validation;
using Ericsson.Core.Models.Blocks;

namespace Ericsson.Core.Business.Validations;

/// <summary>
/// Validation for ImageGalleryBlock
/// </summary>
public class ImageGalleryBlockValidation : IValidate<ImageGalleryBlock>
{
    public IEnumerable<ValidationError> Validate(ImageGalleryBlock instance)
    {
        if (instance.Images == null || instance.Images.Count == 0)
        {
            yield return new ValidationError
            {
                ErrorMessage = string.Format(LocalizationService.Current.GetString("/validations/required"),
                    "gallery images"),
                PropertyName = nameof(instance.Images),
                Severity = ValidationErrorSeverity.Error,
                ValidationType = ValidationErrorType.AttributeMatched
            };
        }
        else
        {
            for (var i = 0; i < instance.Images.Count; i++)
            {
                var error = ValidateImage(i + 1, instance.Images[i]);
                
                if(error != null)
                    yield return error;
            }
        }
    }

    private ValidationError ValidateImage(int imageIndex, GalleryImageItemBlock galleryImage)
    {
        var invalidProperties = new List<KeyValuePair<string, string>>();
        
        if (ContentReference.IsNullOrEmpty(galleryImage.Image))
        {
            invalidProperties.Add(new KeyValuePair<string, string>(nameof(galleryImage.Image), "Image"));
        }

        if (string.IsNullOrWhiteSpace(galleryImage.AltText))
        {
            invalidProperties.Add(new KeyValuePair<string, string>(nameof(galleryImage.AltText), "Alt text"));
        }

        if (string.IsNullOrWhiteSpace(galleryImage.Heading))
        {
            invalidProperties.Add(new KeyValuePair<string, string>(nameof(galleryImage.Heading), "Heading"));
        }

        if (invalidProperties.Any())
        {
            return new ValidationError
            {
                ErrorMessage =
                    string.Format(
                        LocalizationService.Current.GetString(Global.ValidationMessagePath.PropertyRequiredRelevant),
                        TileValidationMessageBuilder.BuildPropertyNameForGalleryImageItemBlock(imageIndex,  string.Join(',', invalidProperties.Select(i => i.Value).ToList()))),
                PropertyName = invalidProperties[0].Key,
                ValidationType = ValidationErrorType.AttributeMatched,
                Severity = ValidationErrorSeverity.Error,
            };
        }

        return null;
    }
}