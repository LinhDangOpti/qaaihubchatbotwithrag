using System.Collections.Generic;
using EPiServer.Core;
using EPiServer.Framework.Localization;
using EPiServer.Validation;
using Ericsson.Core.Models.Blocks;
using Ericsson.Core.Models.Properties.PropertyLists.CarouselTiles;
using static Ericsson.Core.Global;

namespace Ericsson.Core.Business.Validations
{
    /// <summary>
    /// Validation for Carousel Block
    /// </summary>
    public class CarouselBlockValidation : IValidate<CarouselBlock>
    {
        public IEnumerable<ValidationError> Validate(CarouselBlock instance)
        {
            if (instance.Tiles == null || instance.Tiles.Count < CarouselTileConstants.MinNum || instance.Tiles.Count > CarouselTileConstants.MaxNum)
            {
                var propertyName = LocalizationService.Current.GetString("/contenttypes/CarouselBlock/properties/Tiles/caption");
                yield return new ValidationError
                {
                    ErrorMessage = string.Format(LocalizationService.Current.GetString(
                        ValidationMessagePath.MustContainsItemsRange), 
                        "Carousel", 
                        CarouselTileConstants.MinNum, 
                        CarouselTileConstants.MaxNum, 
                        "tiles"),
                    PropertyName = propertyName,
                    ValidationType = ValidationErrorType.StorageValidation,
                    Severity = ValidationErrorSeverity.Error,
                };
            }
            else
            {
                for (int i = 0; i < instance.Tiles.Count; i++)
                {
                    CarouselTile tile = instance.Tiles[i];
                    foreach (ValidationError error in ValidateTile(i + 1, tile))
                    {
                        error.ErrorMessage = $"{error.ErrorMessage}";
                        yield return error;
                    }
                }
            }
            if ( instance.Tiles is { Count: 3 })
            {
                yield return new ValidationError
                {
                    ErrorMessage = LocalizationService.Current.GetString("/validations/CarouselHeroBlock/shouldlargerthanthree"),
                    PropertyName = nameof(instance.Tiles),
                    Severity = ValidationErrorSeverity.Warning,
                    ValidationType = ValidationErrorType.StorageValidation
                };
            }
        }

        private IEnumerable<ValidationError> ValidateTile(int tileNo, CarouselTile tile)
        {
            if (string.IsNullOrWhiteSpace(tile.Heading) && string.IsNullOrWhiteSpace(tile.Text))
            {
                string propertyName = LocalizationService.Current.GetString("/contenttypes/CarouselTile/properties/Heading/caption");
                yield return new ValidationError
                {
                    ErrorMessage = $"{TileValidationMessageBuilder.BuildTilePropertyName(tileNo, "Either Heading or Description")} should be entered",
                    PropertyName = propertyName,
                    ValidationType = ValidationErrorType.StorageValidation,
                    Severity = ValidationErrorSeverity.Error,
                };
            }

            if (tile.Button != null && string.IsNullOrWhiteSpace(tile.ButtonText))
            {
                string propertyName = LocalizationService.Current.GetString("/contenttypes/CarouselTile/properties/ButtonText/caption");
                yield return new ValidationError
                {
                    ErrorMessage = string.Format(LocalizationService.Current.GetString(ValidationMessagePath.ShouldNotBeEmptyLimit), TileValidationMessageBuilder.BuildTilePropertyName(tileNo, propertyName), propertyName),
                    PropertyName = propertyName,
                    ValidationType = ValidationErrorType.StorageValidation,
                    Severity = ValidationErrorSeverity.Warning,
                };
            }

            if (tile.Button == null && !string.IsNullOrWhiteSpace(tile.ButtonText))
            {
                string propertyName = LocalizationService.Current.GetString("/contenttypes/CarouselTile/properties/Button/caption");
                yield return new ValidationError
                {
                    ErrorMessage = string.Format(LocalizationService.Current.GetString(ValidationMessagePath.PropertyShouldNotBeEmpty), TileValidationMessageBuilder.BuildTilePropertyName(tileNo, propertyName)),
                    PropertyName = propertyName,
                    ValidationType = ValidationErrorType.StorageValidation,
                    Severity = ValidationErrorSeverity.Warning,
                };
            }

            if (!ContentReference.IsNullOrEmpty(tile.Image) && string.IsNullOrWhiteSpace(tile.ImageAltText))
            {
                string propertyName = LocalizationService.Current.GetString("/contenttypes/CarouselTile/properties/ImageAltText/caption");
                yield return new ValidationError
                {
                    ErrorMessage = string.Format(LocalizationService.Current.GetString(ValidationMessagePath.PropertyRequiredRelevant), TileValidationMessageBuilder.BuildTilePropertyName(tileNo, propertyName)),
                    PropertyName = propertyName,
                    ValidationType = ValidationErrorType.StorageValidation,
                    Severity = ValidationErrorSeverity.Error,
                };
            }

            if (!string.IsNullOrWhiteSpace(tile.Heading) && tile.Heading.Length > 40)
            {
                var propertyName = LocalizationService.Current.GetString("/contenttypes/CarouselTile/properties/Heading/caption");
                yield return new ValidationError
                {
                    ErrorMessage = string.Format(LocalizationService.Current.GetString(ValidationMessagePath.CarouselBlockMaxHeadingLength), TileValidationMessageBuilder.BuildTilePropertyName(tileNo, propertyName)),
                    PropertyName = propertyName,
                    ValidationType = ValidationErrorType.AttributeMatched,
                    Severity = ValidationErrorSeverity.Warning,
                };
            }

        }
    }
}