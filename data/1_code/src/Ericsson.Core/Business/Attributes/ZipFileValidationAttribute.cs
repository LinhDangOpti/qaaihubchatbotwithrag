using System;
using System.ComponentModel.DataAnnotations;
using EPiServer;
using EPiServer.Core;
using EPiServer.ServiceLocation;
using Ericsson.Core.Models.Media;

namespace Ericsson.Core.Business.Attributes
{
    /// <summary>
    /// This validation will validate if the selected package is a zip file or not
    /// </summary>
    [AttributeUsage(AttributeTargets.Property | AttributeTargets.Field)]
    public class ZipFileValidationAttribute : ValidationAttribute
    {
        public override bool IsValid(object value)
        {
            if (!(value is ContentReference))
                return false;

            var contentRef = (ContentReference)value;
            if (ContentReference.IsNullOrEmpty(contentRef))
                return false;

            var media = ServiceLocator.Current.GetInstance<IContentRepository>().Get<MediaData>(contentRef);
            if (!(media is ZipFile))
                return false;

            return true;
        }

        public override string FormatErrorMessage(string name)
        {
            return $"{name} must be a zip file";
        }
    }
}