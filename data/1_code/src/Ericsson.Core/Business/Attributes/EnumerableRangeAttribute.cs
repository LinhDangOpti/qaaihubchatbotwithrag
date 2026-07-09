using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using EPiServer.Framework.Localization;

namespace Ericsson.Core.Business.Attributes
{
    /// <summary>
    /// Validation attribute for number of items in a IEnumerable property.
    /// </summary>
    /// <seealso cref="System.ComponentModel.DataAnnotations.ValidationAttribute" />
    [AttributeUsage(AttributeTargets.Property | AttributeTargets.Field)]
    public class EnumerableRangeAttribute : ValidationAttribute
    {
        public int MaxLimit { get; }

        public int MinLimit { get; }

        public string PropertyName { get; }

        public EnumerableRangeAttribute(int minLimit, int maxLimit)
        {
            MaxLimit = maxLimit;
            MinLimit = minLimit;
        }

        public EnumerableRangeAttribute(int minLimit, int maxLimit, string propertyName)
        {
            MaxLimit = maxLimit;
            MinLimit = minLimit;
            PropertyName = propertyName;
        }

        public override bool IsValid(object value)
        {
            if (!(value is IEnumerable<object> enumerable))
                return true;

            var objects = enumerable.ToList();
            return objects.Count <= MaxLimit && objects.Count >= MinLimit;
        }

        public override string FormatErrorMessage(string name)
        {
            if (string.IsNullOrWhiteSpace(PropertyName))
                return MinLimit == MaxLimit ? string.Format(LocalizationService.Current.GetString("/validations/range/exactenum"), MinLimit) 
                    : string.Format(LocalizationService.Current.GetString("/validations/range/standardenum"), MinLimit, MaxLimit);
            return MinLimit == MaxLimit ? string.Format(LocalizationService.Current.GetString("/validations/range/exactenumwithname"), PropertyName, MinLimit)
                : string.Format(LocalizationService.Current.GetString("/validations/range/standardenumwithname"), MinLimit, MaxLimit, PropertyName);
        }
    }
}