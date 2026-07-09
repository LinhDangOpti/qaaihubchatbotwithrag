using System;
using System.ComponentModel.DataAnnotations;

namespace Ericsson.Core.Business.Attributes
{
    // This attribute used to inject custom styling for some specific textarea field 
    // like Preamble field of Small Hero
    [AttributeUsage(AttributeTargets.Property, AllowMultiple = false, Inherited = false)]
    public class TextareaStylesAttribute : Attribute
    {
        public string Styles { get; private set; }
        
        public TextareaStylesAttribute(string styles)
        {
            Styles = styles;
        }
    }

    public static class TextAreaStyleConstant
    {
        public const string MediumTextAreaStyling = "width: 360px !important; min-width: 360px !important";
    }
}