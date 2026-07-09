using System;
using System.Collections.Generic;

namespace Ericsson.Core.Business.Attributes
{
    /// <summary>
    /// Allow block to be used in Content Area of specified content types.
    /// </summary>
    [AttributeUsage(AttributeTargets.Class, AllowMultiple = true, Inherited = false)]
    public class AvailableForContentAreaAttribute : Attribute
    {
        public Type ContentType { get; set; }
        
        public string? ErrorMessageXmlPath { get; set; }

        /// <summary>
        /// List all properties that allows block. Empty array means available for all properties.
        /// </summary>
        public ICollection<string> PropertyNames { get; set; } = new List<string>();

        public AvailableForContentAreaAttribute()
        {
        }
    }
}