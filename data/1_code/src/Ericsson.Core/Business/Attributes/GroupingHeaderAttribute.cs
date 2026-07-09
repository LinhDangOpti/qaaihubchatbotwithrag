using System;

namespace Ericsson.Core.Business.Attributes
{
    /// <summary>
    /// Display header above the first property from the group
    /// </summary>
    [AttributeUsage(AttributeTargets.Property)]
    public class GroupingHeaderAttribute : Attribute
    {
        /// <summary>
        /// Content of header
        /// </summary>
        public string Title { get; }

        /// <summary>
        /// Gets or sets the help text.
        /// </summary>
        /// <value>
        /// The help text.
        /// </value>
        public string HelpText { get; }

        /// <summary>
        /// Client css of header
        /// </summary>
        public string ClassName { get; }

        /// <summary>
        /// Html tag will be used to display header
        /// </summary>
        public string Tag { get; }

        /// <summary>
        /// Gets or sets the css class name of the help text component.
        /// </summary>
        /// <value>
        /// The name of the help text class.
        /// </value>
        public string HelpTextClassName { get; }

        /// <summary>
        /// Html tag will be used to display the help text
        /// </summary>
        public string HelpTextTag { get; }

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="title">The title of the group</param>
        /// <param name="helpText">The help text of the group</param>
        /// <param name="className">Default value is empty</param>
        /// <param name="tag">Default value is H3</param>
        /// <param name="helpTextClassName">CSS class name of the help text component</param>
        /// <param name="helpTextTag">Html tag name for help text component, default to i</param>
        public GroupingHeaderAttribute(string title = "", string helpText = "", string className = "", string tag = "h3", string helpTextClassName = "", string helpTextTag = "i")
        {
            Title = title;
            HelpText = helpText;
            ClassName = className;
            Tag = tag;
            HelpTextClassName = helpTextClassName;
            HelpTextTag = helpTextTag;

        }
    }
}