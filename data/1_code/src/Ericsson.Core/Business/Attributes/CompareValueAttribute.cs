using System;
using System.ComponentModel.DataAnnotations;

namespace Ericsson.Core.Business.Attributes
{
    /// <summary>
    /// Value compare to another property value, comparator is GT | GE | EQ | LE | LT
    /// </summary>
    /// <remarks>Consider null value as Success</remarks>
    [AttributeUsage(AttributeTargets.Property)]
    public class CompareValueAttribute : ValidationAttribute
    {
        private readonly string _propName;
        private readonly string _comparator;

        public CompareValueAttribute(string targetProperty, string comparator)
        {
            _propName = targetProperty;
            _comparator = comparator;
        }

        public CompareValueAttribute(string targetProperty, string comparator, string errorMessage) : base(errorMessage)
        {
            _propName = targetProperty;
            _comparator = comparator;
        }

        protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        {
            if (value == null) return ValidationResult.Success;

            if (value.GetType() == typeof(IComparable))
            {
                throw new ArgumentException("value has not implemented IComparable interface");
            }

            var tgtPropInfo = validationContext.ObjectType.GetProperty(_propName);
            if (tgtPropInfo == null)
            {
                throw new ArgumentException("Wrong property name to compare to");
            }

            var tgtValue = tgtPropInfo.GetValue(validationContext.ObjectInstance);
            // Two types could implement IComparable but not be themselves comparable, e.g. an int and a DateTime
            if (tgtValue != null && tgtValue.GetType() == typeof(IComparable))
            {
                throw new ArgumentException("Target property has not implemented IComparable interface");
            }

            var currentVal = (IComparable)value;
            var compareResult = currentVal.CompareTo(tgtValue);
            var failResult =  new ValidationResult(ErrorMessage);

            if (_comparator.Equals("ET") && compareResult != 0)
            {
                return failResult;
            }

            if (_comparator.Equals("GT") && compareResult <= 0)
            {
                return failResult;
            }

            if (_comparator.Equals("GE") && compareResult < 0)
            {
                return failResult;
            }

            if (_comparator.Equals("LT") && compareResult >= 0)
            {
                return failResult;
            }

            if (_comparator.Equals("LE") && compareResult > 0)
            {
                return failResult;
            }

            return ValidationResult.Success;
        }

    }
}