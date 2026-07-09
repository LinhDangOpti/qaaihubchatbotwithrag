using EPiServer.Core;
using EPiServer.Framework.Localization;
using System;
using System.ComponentModel.DataAnnotations;
using System.Linq;

namespace Ericsson.Core.Business.Attributes
{
    /// <summary>
    /// Validation attribute for number of items in a content area.
    /// </summary>
    /// <seealso cref="System.ComponentModel.DataAnnotations.ValidationAttribute" />
    [AttributeUsage(AttributeTargets.Property | AttributeTargets.Field)]
    public class ContentAreaItemsRangeAttribute : ValidationAttribute
    {
        public int MaxLimit { get; }

        public int MinLimit { get; }

        public string ContentAreaName { get; }

        public ContentAreaItemsRangeAttribute(int minLimit, int maxLimit)
        {
            MaxLimit = maxLimit;
            MinLimit = minLimit;
        }

        public ContentAreaItemsRangeAttribute(int minLimit, int maxLimit, string contentAreaName)
        {
            MaxLimit = maxLimit;
            MinLimit = minLimit;
            ContentAreaName = contentAreaName;
        }

        public override bool IsValid(object value)
        {
            return ValidateContentArea(value as ContentArea);
        }

        private bool ValidateContentArea(ContentArea contentArea)
        {
            if (contentArea?.Items == null || !contentArea.Items.Any())
                return true;

            return contentArea.Items.Count <= MaxLimit && contentArea.Items.Count >= MinLimit;
        }

        public override string FormatErrorMessage(string name)
        {
            if (string.IsNullOrWhiteSpace(ContentAreaName))
            {
                return MinLimit == MaxLimit ? string.Format(LocalizationService.Current.GetString("/validations/range/exactcontentarea"), MinLimit) 
                    : string.Format(LocalizationService.Current.GetString("/validations/range/standardcontentarea"), MinLimit, MaxLimit);
            }

            return MinLimit == MaxLimit ? string.Format(LocalizationService.Current.GetString("/validations/range/exactcontentareawithname"), ContentAreaName, MinLimit)
                : string.Format(LocalizationService.Current.GetString("/validations/range/standardcontentareawithname"), MinLimit, MaxLimit, ContentAreaName);
        }
    }
}