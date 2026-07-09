using EPiServer;
using EPiServer.Core;
using EPiServer.DataAbstraction;
using EPiServer.DataAnnotations;
using EPiServer.Framework.Localization;
using EPiServer.ServiceLocation;
using EPiServer.Validation;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Reflection;
using Ericsson.Core.Services.Interfaces.Logging;

namespace Ericsson.Core.Business.Attributes
{
    /// <summary>
    /// Allow or restrict content can be drop or drag to a content 
    /// </summary>
    [AttributeUsage(AttributeTargets.Class)]
    public class EricssonAvailableContentAttribute : CustomValidateContent
    {
        /// <summary>
        /// property types which can include other page references 
        /// </summary>
        protected Type[] ReferencesTypes { get; set; } = { typeof(ContentArea), typeof(ContentReference), typeof(IEnumerable<ContentReference>) };
        
        /// <summary>
        /// Content type which can be drop or drag in current content
        /// </summary>
        public Type[] Includes => _includes ?? Type.EmptyTypes;
        private readonly Type[] _includes;
        
        /// <summary>
        /// /// Content type which can not be drop or drag in current content
        /// </summary>
        public Type[] Excludes
        {
            get => _excludes ?? Type.EmptyTypes;
            set
            {
                _excludes = value?.Where(ex => !Includes.Contains(ex)).ToArray() ?? Type.EmptyTypes;
            }
        }

        private Type[] _excludes;
        /// <summary>
        /// 
        /// </summary>
        /// <param name="includes">type for content to include in</param>
        public EricssonAvailableContentAttribute(params Type[] includes)
        {
            _includes = includes;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="includes">type for content to include in, will override excludes</param>
        /// <param name="excludes">type for content to exclude in</param>
        public EricssonAvailableContentAttribute(Type[] includes, Type[] excludes)
        {
            _includes = includes;
            _excludes = excludes;
        }
        public EricssonAvailableContentAttribute(Type[] includes, Type[] excludes = null, Type[] typeToChecks = null)
        {
            _includes = includes;
            _excludes = excludes;
            if (typeToChecks != null)
            {
                ReferencesTypes = typeToChecks;
            }
        }

        public override List<ValidationError> Validate(IContent content)
        {
            var validationErrors = new List<ValidationError>();

            try
            {
                if (!Includes.Any() && !Excludes.Any())
                {
                    return validationErrors;
                }
                
                // get all properties of current content that can have other page references
                var contentAreaProperties =
                    content.Property.Where(m => !m.IsMetaData && ReferencesTypes.Contains(m.PropertyValueType)).ToList();
                if (!contentAreaProperties.Any())
                {
                    return validationErrors;
                }

                var contentAreasWithName = new List<(string contentAreaName, IEnumerable<ContentReference> contentAreaItemIds)>();
                var reflectPropertiesOfContent = content.GetOriginalType().GetProperties().Where(m => m.CanWrite).ToList();
                foreach (var property in contentAreaProperties)
                {
                    var propertyHasAllowedTypesAttribute = reflectPropertiesOfContent.FirstOrDefault(m => m.Name == property.Name)
                        ?.GetCustomAttribute<AllowedTypesAttribute>() != null;
                    
                    // the AllowedTypesAttribute of cms is the most prioritize
                    if (propertyHasAllowedTypesAttribute)
                    {
                        continue;
                    }
                    
                    switch (property.Value)
                    {
                        case ContentReference contentReference:
                            contentAreasWithName.Add((property.TranslateDisplayName(), new[] { contentReference }));
                            break;
                        case ContentArea contentArea when contentArea.Items?.Any() == true:
                            contentAreasWithName.Add((property.TranslateDisplayName(), contentArea.Items.Select(m => m.ContentLink)));
                            break;
                        case IList<ContentReference> contentReferences when contentReferences.Any():
                            contentAreasWithName.Add((property.TranslateDisplayName(), contentReferences));
                            break;
                    }
                }

                var contentIds = contentAreasWithName.SelectMany(m => m.contentAreaItemIds).Distinct().Where(m => !ContentReference.IsNullOrEmpty(m)).ToList();
                if (contentIds?.Any() != true)
                {
                    return validationErrors;
                }

                var contentsInContentArea = ServiceLocator.Current.GetInstance<IContentRepository>().GetItems(contentIds, CultureInfo.InvariantCulture).ToList();
                var invalidContents = contentsInContentArea
                    .Where(contentDb =>
                    {
                        var contentType = contentDb.GetOriginalType();
                        if (Includes.Any() && !Includes.Any(include => include.IsAssignableFrom(contentType)))
                        {
                            return true;
                        }
                        return Excludes.Any(restricted => restricted.IsAssignableFrom(contentType));
                    }).ToList();
                if (!invalidContents.Any())
                {
                    return validationErrors;
                }

                var contentTypesDictionary = ServiceLocator.Current.GetInstance<IContentTypeRepository>().List().ToDictionary(m => m.ID, m => m.LocalizedName);
                foreach (var area in contentAreasWithName)
                {
                    var invalidContentsOfArea = invalidContents
                        .Where(r => area.contentAreaItemIds.Any(c => c.Equals(r.ContentLink)))
                        .Select(m => contentTypesDictionary.TryGetValue(m.ContentTypeID, out var displayName) ? displayName : "")
                        .ToList();
                    if (invalidContentsOfArea.Any())
                    {
                        validationErrors.Add(new ValidationError()
                        {
                            ErrorMessage = string.Format(LocalizationService.Current.GetString("/validations/genericsearchblock/invalidcontentarea"), string.Join(", ", invalidContentsOfArea), area.contentAreaName),
                            //$"The block of types \"{string.Join(", ", invalidContentsOfArea)}\" is not allowed in content area field \"{area.contentAreaName}\"",
                            PropertyName = area.contentAreaName,
                            Severity = ValidationErrorSeverity.Error
                        });
                    }
                }

                return validationErrors;
            }
            catch (Exception e)
            {
                ServiceLocator.Current.GetInstance<IWebsiteLogger>().Error(e, "Validate fail");
                return new List<ValidationError>(0);

            }
        }
    }
}
