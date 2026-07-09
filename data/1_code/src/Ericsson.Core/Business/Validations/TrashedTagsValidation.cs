using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using EPiServer.Core;
using EPiServer.Validation;
using Ericsson.Core.Business.Attributes;

namespace Ericsson.Core.Business.Validations;

public class TrashedTagsValidation : IValidate<IContent>
{
    /// <summary>
    /// Validate if any tag in tag container field is trashed. Only throw one error message for all fields
    /// </summary>
    /// <param name="instance"></param>
    /// <returns></returns>
    public IEnumerable<ValidationError> Validate(IContent instance)
    {
        var validationErrors = new List<ValidationError>();
        if (instance == null) return validationErrors;

        // validate if any tag is deleted in tag container
        foreach (var property in instance.Property)
        {
            if (property?.Value != null && (property.PropertyValueType == typeof(IList<ContentReference>) ||
                                            property.PropertyValueType == typeof(PageReference)))
            {
                var propertyInfo = instance.GetType().GetProperty(property.Name);
                var customAttribute = propertyInfo?.GetCustomAttribute<TagRestrictionAttribute>();
                if (customAttribute != null)
                {
                    validationErrors.AddRange(customAttribute.ValidateTrashedTags(propertyInfo.Name, property.Value));
                }
            }
        }

        if (validationErrors.Count > 1)
        {
            return validationErrors
                .GroupBy(err => err.ErrorMessage)
                .Select(err => err.First())
                .ToList();
        }

        return validationErrors;
    }
}