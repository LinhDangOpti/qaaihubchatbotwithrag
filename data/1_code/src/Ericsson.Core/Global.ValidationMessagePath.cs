using EPiServer.Framework.Localization;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Ericsson.Core
{
    public partial class Global
    {
        public static class ValidationMessagePath
        {
            public const string MustContainsItemsRange = "/validations/shared/must_contains_items_range";
            public const string MustBeEricssonEmail = "/validations/shared/must_be_ericsson_email";
            public const string PropertyRequired = "/validations/required";
            public const string PropertyShouldNotBeEmpty = "/validations/shouldnotbeempty";
            public const string ShouldNotBeEmptyLimit = "/validations/shouldnotbeemptylimit";
            public const string PropertyMaxLength = "/validations/maxlength";

            public const string HeroSectionMaxHeadingRow = "/validations/herosection/maximumheadingrow";
            public const string HeroSectionMaxPreambleRow = "/validations/herosection/maximumpreamblerow";
            public const string HeroSectionMaxPreambleLength = "/validations/herosection/maximumpreamblelength";
            public const string CarouselBlockMaxHeadingLength = "/validations/carouselblock/maximumheadinglength";
            public const string PropertyRequiredRelevant = "/validations/requiredrelevant";
        }

        public static class ValidationMessageHelper
        {
            public static string PropertyRequired(string propertyName)
            {
                return string.Format(LocalizationService.Current.GetString(ValidationMessagePath.PropertyRequired), propertyName);
            }

            public static string PropertyMaxLength(string propertyName, int maxLength)
            {
                return string.Format(LocalizationService.Current.GetString(ValidationMessagePath.PropertyMaxLength), propertyName, maxLength);
            }

            public static string PropertyShouldNotBeEmpty(string propertyName)
            {
                return string.Format(LocalizationService.Current.GetString(ValidationMessagePath.PropertyShouldNotBeEmpty), propertyName);
            }

            public static string PropertyRequiredRelevant(string propertyName)
            {
                return string.Format(LocalizationService.Current.GetString(ValidationMessagePath.PropertyRequiredRelevant), propertyName);
            }

            public static string BlockTypeIsNotAllowed(Type blockType, string propertyName)
            {
                return string.Format(
                    LocalizationService.Current.GetString("/validations/shared/block_not_allowed"),
                    LocalizationService.Current.GetString($"/contenttypes/{blockType.Name}/name"),
                    propertyName);
            }

            public static string BlockTypeIsOnlyAllowed(Type blockType, IEnumerable<Type> allowedContentTypes)
            {
                var allowedContentTypeNames = string.Join(", ",
                    allowedContentTypes.Select(type =>
                        LocalizationService.Current.GetString($"/contenttypes/{type.Name}/name")));
                return string.Format(
                    LocalizationService.Current.GetString("/validations/shared/block_only_allowed"),
                    LocalizationService.Current.GetString($"/contenttypes/{blockType.Name}/name"),
                    allowedContentTypeNames);
            }
        }
    }
}