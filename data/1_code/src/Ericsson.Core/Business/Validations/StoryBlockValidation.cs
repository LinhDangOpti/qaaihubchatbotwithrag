using System.Collections.Generic;
using EPiServer.Core;
using EPiServer.Framework.Localization;
using EPiServer.Validation;
using Ericsson.Core.Models.Blocks;

namespace Ericsson.Core.Business.Validations;

/// <summary>
/// Check StoryBlock and StorySlideItemBlock
/// </summary>
public class StoryBlockValidation : IValidate<StoryBlock>
{
    public IEnumerable<ValidationError> Validate(StoryBlock instance)
    {
        if (!ContentReference.IsNullOrEmpty(instance.SlideBackgroundImage) &&
            string.IsNullOrWhiteSpace(instance.AltText))
        {
            yield return new ValidationError
            {
                ErrorMessage = string.Format(LocalizationService.Current.GetString("/validations/required"),
                    "Background image alt text"),
                PropertyName = nameof(instance.AltText),
                Severity = ValidationErrorSeverity.Error,
                ValidationType = ValidationErrorType.AttributeMatched
            };
        }

        if (!ContentReference.IsNullOrEmpty(instance.SlideMobileBackgroundImage) &&
            string.IsNullOrWhiteSpace(instance.MobileAltText))
        {
            yield return new ValidationError
            {
                ErrorMessage = string.Format(LocalizationService.Current.GetString("/validations/required"),
                    "Mobile background image alt text"),
                PropertyName = nameof(instance.MobileAltText),
                Severity = ValidationErrorSeverity.Error,
                ValidationType = ValidationErrorType.AttributeMatched
            };
        }

        if (instance.Slides == null || instance.Slides.Count == 0)
        {
            yield return new ValidationError
            {
                ErrorMessage = string.Format(LocalizationService.Current.GetString("/validations/required"), "Slides"),
                PropertyName = nameof(instance.Slides),
                Severity = ValidationErrorSeverity.Error,
                ValidationType = ValidationErrorType.AttributeMatched
            };
        }
        else
        {
            switch (instance.Slides)
            {
                case { Count: > 5 and <= 10 }:
                    yield return new ValidationError
                    {
                        ErrorMessage = LocalizationService.Current.GetString("/validations/storyblock/invalidmaxitem"),
                        PropertyName = nameof(instance.Slides),
                        Severity = ValidationErrorSeverity.Warning,
                        ValidationType = ValidationErrorType.AttributeMatched
                    };
                    for (var i = 0; i < instance.Slides.Count; i++)
                    {
                        var tile = instance.Slides[i];
                        foreach (var error in ValidateTile(i + 1, tile))
                        {
                            error.ErrorMessage = $"{error.ErrorMessage}";
                            yield return error;
                        }
                    }

                    break;
                case { Count: > 10 }:
                    yield return new ValidationError
                    {
                        ErrorMessage = LocalizationService.Current.GetString("/validations/storyblock/invalidmaxitem"),
                        PropertyName = nameof(instance.Slides),
                        Severity = ValidationErrorSeverity.Error,
                        ValidationType = ValidationErrorType.AttributeMatched
                    };
                    for (var i = 0; i < instance.Slides.Count; i++)
                    {
                        var tile = instance.Slides[i];
                        foreach (var error in ValidateTile(i + 1, tile))
                        {
                            error.ErrorMessage = $"{error.ErrorMessage}";
                            yield return error;
                        }
                    }

                    break;
                default:
                {
                    for (var i = 0; i < instance.Slides.Count; i++)
                    {
                        var tile = instance.Slides[i];
                        foreach (var error in ValidateTile(i + 1, tile))
                        {
                            error.ErrorMessage = $"{error.ErrorMessage}";
                            yield return error;
                        }
                    }

                    break;
                }
            }
        }
    }

    private IEnumerable<ValidationError> ValidateTile(int tileNo, StorySlideItemBlock tile)
    {
        if (string.IsNullOrWhiteSpace(tile.Heading))
        {
            yield return new ValidationError
            {
                ErrorMessage =
                    string.Format(
                        LocalizationService.Current.GetString(Global.ValidationMessagePath.PropertyRequiredRelevant),
                        TileValidationMessageBuilder.BuildTilePropertyNameForStory(tileNo, nameof(tile.Heading))),
                PropertyName = nameof(tile.Heading),
                ValidationType = ValidationErrorType.StorageValidation,
                Severity = ValidationErrorSeverity.Error,
            };
        }

        if (!ContentReference.IsNullOrEmpty(tile.SlideImage) && string.IsNullOrWhiteSpace(tile.AltText))
        {
            yield return new ValidationError
            {
                ErrorMessage =
                    string.Format(
                        LocalizationService.Current.GetString(Global.ValidationMessagePath.PropertyRequiredRelevant),
                        TileValidationMessageBuilder.BuildTilePropertyNameForStory(tileNo, "Alt text")),
                PropertyName = nameof(tile.AltText),
                ValidationType = ValidationErrorType.StorageValidation,
                Severity = ValidationErrorSeverity.Error,
            };
        }

        if (tile.Buttons is { Count: > 3 })
        {
            yield return new ValidationError
            {
                ErrorMessage = TileValidationMessageBuilder.BuildTilePropertyNameForStoryButtons(tileNo, "Slide"),
                PropertyName = nameof(tile.Buttons),
                ValidationType = ValidationErrorType.StorageValidation,
                Severity = ValidationErrorSeverity.Error
            };
        }
    }
}