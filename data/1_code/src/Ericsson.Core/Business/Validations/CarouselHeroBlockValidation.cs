using System.Collections.Generic;
using EPiServer.Core;
using EPiServer.Framework.Localization;
using EPiServer.Validation;
using Ericsson.Core.Models.Blocks;
using Ericsson.Core.Models.Properties.PropertyLists.CarouselHeroTiles;
using static Ericsson.Core.Global;

namespace Ericsson.Core.Business.Validations
{
    /// <summary>
    /// Validation for Carousel Hero Block
    /// </summary>
    public class CarouselHeroBlockValidation : IValidate<CarouselHeroBlock>
    {
        public IEnumerable<ValidationError> Validate(CarouselHeroBlock instance)
        {
            if (instance.Tiles == null || instance.Tiles.Count < 3 || instance.Tiles.Count > 4)
            {
                yield return new ValidationError
                {
                    ErrorMessage = string.Format(LocalizationService.Current.GetString(ValidationMessagePath.MustContainsItemsRange), "Carousel", 3, 4, "tiles"),
                    PropertyName = nameof(instance.Tiles),
                    ValidationType = ValidationErrorType.StorageValidation,
                    Severity = ValidationErrorSeverity.Error,
                };
            }
            else
            {
                for (int i = 0; i < instance.Tiles.Count; i++)
                {
                    CarouselHeroTile tile = instance.Tiles[i];
                    foreach (ValidationError error in ValidateTile(i + 1, tile))
                    {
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

        private IEnumerable<ValidationError> ValidateTile(int tileNo, CarouselHeroTile tile)
        {
            if (string.IsNullOrWhiteSpace(tile.Heading))
            {
                string propertyDisplayName = LocalizationService.Current.GetString("/contenttypes/CarouselHeroTile/properties/Heading/caption");
                yield return new ValidationError
                {
                    ErrorMessage = string.Format(LocalizationService.Current.GetString(ValidationMessagePath.PropertyRequired), TileValidationMessageBuilder.BuildTilePropertyName(tileNo, propertyDisplayName)),
                    Severity = ValidationErrorSeverity.Error,
                    PropertyName = nameof(tile.Heading),
                    ValidationType = ValidationErrorType.AttributeMatched
                };
            }
            else
            {
                string[] rows = tile.Heading.Split('\n');

                if (rows.Length > 2)
                {
                    string propertyDisplayName = LocalizationService.Current.GetString("/contenttypes/CarouselHeroTile/properties/Heading/caption");
                    yield return new ValidationError
                    {
                        ErrorMessage = LocalizationService.Current.GetString("/validations/bigheroblock/maximumheadingrow"),
                        PropertyName = propertyDisplayName,
                        ValidationType = ValidationErrorType.AttributeMatched,
                        Severity = ValidationErrorSeverity.Warning,
                    };
                }
            }

            if (!string.IsNullOrWhiteSpace(tile.ButtonText) && tile.Button == null)
            {
                string propertyDisplayName = LocalizationService.Current.GetString("/contenttypes/CarouselHeroTile/properties/Button/caption");
                yield return new ValidationError
                {
                    ErrorMessage = string.Format(LocalizationService.Current.GetString(ValidationMessagePath.PropertyShouldNotBeEmpty), TileValidationMessageBuilder.BuildTilePropertyName(tileNo, propertyDisplayName)),
                    Severity = ValidationErrorSeverity.Warning,
                    PropertyName = nameof(tile.Button),
                    ValidationType = ValidationErrorType.AttributeMatched,
                };
            }

            if (tile.Button != null && string.IsNullOrWhiteSpace(tile.ButtonText))
            {
                string propertyDisplayName = LocalizationService.Current.GetString("/contenttypes/CarouselHeroTile/properties/ButtonText/caption");
                yield return new ValidationError
                {
                    ErrorMessage = string.Format(LocalizationService.Current.GetString(ValidationMessagePath.PropertyShouldNotBeEmpty), TileValidationMessageBuilder.BuildTilePropertyName(tileNo, propertyDisplayName)),
                    Severity = ValidationErrorSeverity.Warning,
                    PropertyName = nameof(tile.ButtonText),
                    ValidationType = ValidationErrorType.AttributeMatched,
                };
            }

            if (ContentReference.IsNullOrEmpty(tile.Image))
            {
                string propertyDisplayName = LocalizationService.Current.GetString("/contenttypes/CarouselHeroTile/properties/Image/caption");
                yield return new ValidationError
                {
                    ErrorMessage = string.Format(LocalizationService.Current.GetString(ValidationMessagePath.PropertyRequired), TileValidationMessageBuilder.BuildTilePropertyName(tileNo, propertyDisplayName)),
                    Severity = ValidationErrorSeverity.Error,
                    PropertyName = nameof(tile.Image),
                    ValidationType = ValidationErrorType.AttributeMatched,
                };
            }

            if (!ContentReference.IsNullOrEmpty(tile.Image) && string.IsNullOrWhiteSpace(tile.ImageAltText))
            {
                string propertyDisplayName = LocalizationService.Current.GetString("/contenttypes/CarouselHeroTile/properties/ImageAltText/caption");
                yield return new ValidationError
                {
                    ErrorMessage = string.Format(LocalizationService.Current.GetString(ValidationMessagePath.PropertyRequiredRelevant), TileValidationMessageBuilder.BuildTilePropertyName(tileNo, propertyDisplayName)),
                    Severity = ValidationErrorSeverity.Error,
                    PropertyName = nameof(tile.ImageAltText),
                    ValidationType = ValidationErrorType.AttributeMatched,
                };
            }

            if (!string.IsNullOrWhiteSpace(tile.Text))
            {
                string propertyDisplayName = LocalizationService.Current.GetString("/contenttypes/CarouselHeroTile/properties/Text/caption");
                if (tile.Text.Length > 110)
                {
                    yield return new ValidationError
                    {
                        ErrorMessage = string.Format(LocalizationService.Current.GetString(ValidationMessagePath.HeroSectionMaxPreambleLength), "110", tileNo),
                        PropertyName = nameof(tile.Text),
                        ValidationType = ValidationErrorType.AttributeMatched,
                        Severity = ValidationErrorSeverity.Warning,
                    };
                }

                string[] rows = tile.Text.Split('\n');
                if (rows.Length > 2)
                {
                    yield return new ValidationError
                    {
                        ErrorMessage = string.Format(LocalizationService.Current.GetString(ValidationMessagePath.HeroSectionMaxPreambleRow), TileValidationMessageBuilder.BuildTilePropertyName(tileNo, propertyDisplayName)),
                        PropertyName = nameof(tile.Text),
                        ValidationType = ValidationErrorType.AttributeMatched,
                        Severity = ValidationErrorSeverity.Warning,
                    };
                }
            }
        }
    }
}