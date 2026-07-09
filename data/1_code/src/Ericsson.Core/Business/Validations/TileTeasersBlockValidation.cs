using System.Collections.Generic;
using EPiServer.Core;
using EPiServer.Framework.Localization;
using EPiServer.Validation;
using Ericsson.Core.Models.Blocks;
using Ericsson.Core.Models.Properties.PropertyLists.TeaserTiles;
using static Ericsson.Core.Global;

namespace Ericsson.Core.Business.Validations
{
    public class TileTeasersBlockValidation : IValidate<TileTeasersBlock>
    {
        public IEnumerable<ValidationError> Validate(TileTeasersBlock instance)
        {
            IEnumerable<ValidationError> tile1Errors = ValidateTile1(instance);
            foreach (ValidationError error in tile1Errors) yield return error;

            if (instance.ImageTiles == null)
            {
                yield return new ValidationError
                {
                    ErrorMessage = ValidationMessageHelper.PropertyRequired(LocalizationService.Current.GetString("/validations/tileteasersblock/an_image_tile")),
                    Severity = ValidationErrorSeverity.Error,
                    PropertyName = nameof(instance.ImageTiles),
                    ValidationType = ValidationErrorType.AttributeMatched,
                };
            }
            else
            {
                if (instance.ImageTiles.Count != 1 && instance.ImageTiles.Count != 3)
                {
                    yield return new ValidationError
                    {
                        ErrorMessage = LocalizationService.Current.GetString("/validations/tileteasersblock/item_count_invalid"),
                        Severity = ValidationErrorSeverity.Error,
                        PropertyName = nameof(instance.ImageTiles),
                        ValidationType = ValidationErrorType.AttributeMatched
                    };
                }

                for (int i = 0; i < instance.ImageTiles.Count; i++)
                {
                    TeaserImageTile tile = instance.ImageTiles[i];
                    IEnumerable<ValidationError> errors = ValidateImageTile(tile, i + 2);
                    foreach (var error in errors) { yield return error; }
                }
            }
        }

        private IEnumerable<ValidationError> ValidateTile1(TileTeasersBlock instance)
        {
            if (string.IsNullOrWhiteSpace(instance.Headline))
            {
                string propertyName = LocalizationService.Current.GetString("/contenttypes/TileTeasersBlock/properties/Headline/caption");
                yield return new ValidationError
                {
                    ErrorMessage = ValidationMessageHelper.PropertyRequired(AddForTile(propertyName, 1)),
                    Severity = ValidationErrorSeverity.Error,
                    PropertyName = nameof(instance.Headline),
                    ValidationType = ValidationErrorType.AttributeMatched
                };
            }
            if (string.IsNullOrWhiteSpace(instance.Text))
            {
                string propertyName = LocalizationService.Current.GetString("/contenttypes/TileTeasersBlock/properties/Text/caption");
                yield return new ValidationError
                {
                    ErrorMessage = ValidationMessageHelper.PropertyRequired(AddForTile(propertyName, 1)),
                    Severity = ValidationErrorSeverity.Error,
                    PropertyName = nameof(instance.Text),
                    ValidationType = ValidationErrorType.AttributeMatched
                };
            }

            if (instance.Link == null)
            {
                string propertyName = LocalizationService.Current.GetString("/contenttypes/TileTeasersBlock/properties/Link/caption");
                yield return new ValidationError
                {
                    ErrorMessage = ValidationMessageHelper.PropertyRequired(AddForTile(propertyName, 1)),
                    Severity = ValidationErrorSeverity.Error,
                    PropertyName = nameof(instance.Link),
                    ValidationType = ValidationErrorType.AttributeMatched
                };
            }

            if (string.IsNullOrWhiteSpace(instance.LinkText))
            {
                string propertyName = LocalizationService.Current.GetString("/contenttypes/TileTeasersBlock/properties/LinkText/caption");
                yield return new ValidationError
                {
                    ErrorMessage = ValidationMessageHelper.PropertyRequired(AddForTile(propertyName, 1)),
                    Severity = ValidationErrorSeverity.Error,
                    PropertyName = nameof(instance.LinkText),
                    ValidationType = ValidationErrorType.AttributeMatched
                };
            }
        }

        private IEnumerable<ValidationError> ValidateImageTile(TeaserImageTile tile, int tileNo)
        {
            if (ContentReference.IsNullOrEmpty(tile.Image))
            {
                string propertyName = LocalizationService.Current.GetString("/contenttypes/TeaserImageTile/properties/Image/caption");
                yield return new ValidationError
                {
                    ErrorMessage = ValidationMessageHelper.PropertyRequired(AddForTile(propertyName, tileNo)),
                    Severity = ValidationErrorSeverity.Error,
                    ValidationType = ValidationErrorType.AttributeMatched
                };
            }

            if (!ContentReference.IsNullOrEmpty(tile.Image) && string.IsNullOrWhiteSpace(tile.ImageAltText))
            {
                string propertyName = LocalizationService.Current.GetString("/contenttypes/TeaserImageTile/properties/ImageAltText/caption");
                yield return new ValidationError
                {
                    ErrorMessage = ValidationMessageHelper.PropertyRequiredRelevant(AddForTile(propertyName, tileNo)),
                    Severity = ValidationErrorSeverity.Error,
                    ValidationType = ValidationErrorType.AttributeMatched,
                };
            }

            if (string.IsNullOrWhiteSpace(tile.Heading))
            {
                string propertyName = LocalizationService.Current.GetString("/contenttypes/TeaserImageTile/properties/Heading/caption");
                yield return new ValidationError
                {
                    ErrorMessage = ValidationMessageHelper.PropertyRequired(AddForTile(propertyName, tileNo)),
                    Severity = ValidationErrorSeverity.Error,
                    ValidationType = ValidationErrorType.AttributeMatched,
                };
            }
            if (tile.Link == null)
            {
                string propertyName = LocalizationService.Current.GetString("/contenttypes/TeaserImageTile/properties/Link/caption");
                yield return new ValidationError
                {
                    ErrorMessage = ValidationMessageHelper.PropertyRequired(AddForTile(propertyName, tileNo)),
                    Severity = ValidationErrorSeverity.Error,
                    ValidationType = ValidationErrorType.AttributeMatched,
                };
            }
        }

        private string AddForTile(string propertyName, int tileNo)
        {
            return string.Format(LocalizationService.Current.GetString("/validations/tileteasersblock/for_tile"), propertyName, tileNo);
        }
    }
}