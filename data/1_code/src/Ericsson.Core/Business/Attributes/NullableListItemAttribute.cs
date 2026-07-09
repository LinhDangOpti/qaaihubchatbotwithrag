using EPiServer.DataAnnotations;
using EPiServer.Framework.Localization;

namespace Ericsson.Core.Business.Attributes
{
    /// <summary>
    /// Add additional allow nullable for EPiServer.DataAnnotations.ListItemsAttribute 
    /// </summary>
    /// <seealso cref="System.ComponentModel.DataAnnotations.ValidationAttribute" />
    public class NullableListItemAttribute : ListItemsAttribute
    {
        public bool AllowNullable { get; set; }
        private readonly int _maxLimit;
        private readonly int _minLimit;

        public string PropertyName { get; set; }

        public NullableListItemAttribute(int maximum, bool allowNullable = true) : base(maximum)
        {
            AllowNullable = allowNullable;
            _maxLimit = maximum;
            _minLimit = 0;
        }

        public NullableListItemAttribute(int minimum, int maximum, bool allowNullable = true) : base(minimum, maximum)
        {
            AllowNullable = allowNullable;
            _maxLimit = maximum;
            _minLimit = minimum;
        }

        public override bool IsValid(object value)
        {
            if (value == null)
            {
                return AllowNullable;
            }

            return base.IsValid(value);
        }

        public override string FormatErrorMessage(string name)
        {
            if (!string.IsNullOrWhiteSpace(ErrorMessage))
            {
                return ErrorMessage;
            }

            var isExactly = _minLimit == _maxLimit;
            
            if (string.IsNullOrWhiteSpace(PropertyName))
            {
                return isExactly
                    ? string.Format(GetMessageFormat("exactenum"), _minLimit)
                    : string.Format(GetMessageFormat("standardenum"), _minLimit, _maxLimit);
            }

            return isExactly
                ? string.Format(GetMessageFormat("exactEnumWithName"), PropertyName, _minLimit)
                : string.Format(GetMessageFormat("standardEnumWithName"), _minLimit, _maxLimit, PropertyName);
        }

        private string GetMessageFormat(string relativePath)
        {
            return LocalizationService.Current.GetString($"/validations/range/{relativePath}");
        }
    }
}