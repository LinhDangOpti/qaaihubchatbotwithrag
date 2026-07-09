using EPiServer.Core;
using System;
using System.ComponentModel.DataAnnotations;

namespace Ericsson.Core.Business.Attributes
{
    /// <summary>
    /// Required validation based on another Boolean property if it has true value
    /// </summary>
    [AttributeUsage(AttributeTargets.Property)]
    public class RequiredIfTrueAttribute : ValidationAttribute
    {
        private readonly string _propName;

        public RequiredIfTrueAttribute(string dependantProperty) : base()
        {
            _propName = dependantProperty;
        }

        public RequiredIfTrueAttribute(string dependantProperty, string errorMessage) : base(errorMessage)
        {
            _propName = dependantProperty;
        }

        protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        {
            if (validationContext.ObjectInstance is IContentData content)
            {
                var dataProp = content.Property[_propName];
                if (dataProp == null || dataProp.Type != PropertyDataType.Boolean)
                {
                    return new ValidationResult("Wrong property name to depend on.");
                }

                var boolVal = Convert.ToBoolean(dataProp.Value);

                return !boolVal ? ValidationResult.Success : base.IsValid(value, validationContext);
            }

            return ValidationResult.Success;
        }

        public override bool IsValid(object value)
        {
            return value != null;
        }
    }
}