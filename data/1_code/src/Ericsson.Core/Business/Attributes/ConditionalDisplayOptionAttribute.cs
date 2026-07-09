using System;

namespace Ericsson.Core.Business.Attributes
{
    /// <summary>
    /// Validate block display options in content area based on the value of property
    /// </summary>
    [AttributeUsage(AttributeTargets.Class, AllowMultiple = true)]
    public class ConditionalDisplayOptionAttribute : Attribute
    {
        public string PropertyName { get; }

        public object ComparedValue { get; }

        /// <summary>
        /// path to error message in resource file
        /// </summary>
        public string ErrorMessage { get; set; }

        public string[] ValidDisplayOptions { get; }

        public ConditionalDisplayOptionAttribute(string propertyName, object comparedValue, string errorMessage,
            params string[] validDisplayOptions)
        {
            PropertyName = propertyName;
            ComparedValue = comparedValue;
            ErrorMessage = errorMessage;
            ValidDisplayOptions = validDisplayOptions;
        }
    }
}