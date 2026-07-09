using System;

namespace Ericsson.Core.Business.Attributes
{
    /// <summary>
    /// Add CSS class to property container
    /// </summary>
    [AttributeUsage(AttributeTargets.Property)]
    public class GroupingFooterAttribute : Attribute
    {
        /// <summary>
        /// CSS class name
        /// </summary>
        public string CssClassName { get; set; }

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="cssClassName">Default value is epi-bt-border</param>
        public GroupingFooterAttribute(string cssClassName = "epi-bt-border")
        {
            CssClassName = cssClassName;
        }
    }
}