using System.Collections.Generic;
using EPiServer.Core;
using EPiServer.Framework.Localization;
using EPiServer.Validation;
using Ericsson.Core.Models.Blocks;
using Ericsson.Core.Models.Properties.PropertyLists.CarouselTiles;
using Ericsson.Core.Models.Properties.PropertyLists.SmallCarouselTiles;

namespace Ericsson.Core.Business.Validations;

public class SmallCarouselBlockValidation : IValidate<SmallCarouselBlock>
{
    public IEnumerable<ValidationError> Validate(SmallCarouselBlock instance)
        {
            if (instance.Tiles == null || instance.Tiles.Count < Global.CarouselTileConstants.MinNumForSmallCarousel || instance.Tiles.Count > Global.CarouselTileConstants.MaxNum)
            {
                var propertyName = LocalizationService.Current.GetString("/contenttypes/CarouselBlock/properties/Tiles/caption");
                yield return new ValidationError
                {
                    ErrorMessage = string.Format(LocalizationService.Current.GetString(
                        Global.ValidationMessagePath.MustContainsItemsRange), 
                        "Small carousel", 
                        Global.CarouselTileConstants.MinNumForSmallCarousel, 
                        Global.CarouselTileConstants.MaxNum, 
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
                    SmallCarouselTile tile = instance.Tiles[i];
                    foreach (ValidationError error in ValidateTile(i + 1, tile))
                    {
                        error.ErrorMessage = $"{error.ErrorMessage}";
                        yield return error;
                    }
                }
            }
        }

        private IEnumerable<ValidationError> ValidateTile(int tileNo, SmallCarouselTile tile)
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

            if (!ContentReference.IsNullOrEmpty(tile.Image) && string.IsNullOrWhiteSpace(tile.ImageAltText))
            {
                string propertyName = LocalizationService.Current.GetString("/contenttypes/CarouselTile/properties/ImageAltText/caption");
                yield return new ValidationError
                {
                    ErrorMessage = string.Format(LocalizationService.Current.GetString(Global.ValidationMessagePath.PropertyRequiredRelevant), TileValidationMessageBuilder.BuildTilePropertyName(tileNo, propertyName)),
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
                    ErrorMessage = string.Format(LocalizationService.Current.GetString(Global.ValidationMessagePath.CarouselBlockMaxHeadingLength), TileValidationMessageBuilder.BuildTilePropertyName(tileNo, propertyName)),
                    PropertyName = propertyName,
                    ValidationType = ValidationErrorType.AttributeMatched,
                    Severity = ValidationErrorSeverity.Warning,
                };
            }

        }
}