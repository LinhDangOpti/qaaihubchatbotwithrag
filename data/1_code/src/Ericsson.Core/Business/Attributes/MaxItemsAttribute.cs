using EPiServer.Core;
using EPiServer.SpecializedProperties;
using System;
using System.ComponentModel.DataAnnotations;
using System.Linq;

namespace Ericsson.Core.Business.Attributes
{
    /// <summary>
    /// Sets the maximum item count in a content area
    /// </summary>
    [AttributeUsage(AttributeTargets.Property)]
    public class MaxItemsAttribute : ValidationAttribute
    {
        private readonly int _maxAllowed;

        public MaxItemsAttribute(int maxItemsAllowed)
        {
            _maxAllowed = maxItemsAllowed;
        }

        protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        {
            string errorMessage = $"The property \"{validationContext.DisplayName}\" is limited to {_maxAllowed} items";
            if (value == null)
            {
                return null;
            }

            if (value is LinkItemCollection collection)
            {
                return (collection.Count > _maxAllowed) ? new ValidationResult(errorMessage) : null;
            }

            if (value is ContentArea contentArea)
            {

                // Get all items or none if null
                var allItems = contentArea?.Items ?? Enumerable.Empty<ContentAreaItem>();

                var i = 0;
                var maxNumberOfItemsShown = allItems.Select(x => string.IsNullOrEmpty(x.ContentGroup) ? (i++).ToString() : x.ContentGroup).Distinct().Count();

                return (maxNumberOfItemsShown > _maxAllowed) ? new ValidationResult(errorMessage) : null;
            }

            return null;
        }
    }
}