using EPiServer;
using EPiServer.Core;
using EPiServer.ServiceLocation;
using EPiServer.Shell.ObjectEditing;
using EPiServer.Web;
using EPiServer.Web.Routing;
using Ericsson.Core.Helpers;
using Microsoft.AspNetCore.Mvc.ModelBinding.Metadata;
using Microsoft.CSharp.RuntimeBinder;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using EPiServer.Logging;

namespace Ericsson.Core.Business.Attributes
{   
    /// <summary>
    /// Get friendly URL for content reference in a property list
    /// </summary>
    public class FriendlyUrlItemListAttribute : Attribute, IDisplayMetadataProvider
    {
        private readonly IContentRepository _contentRepository = ServiceLocator.Current.GetInstance<IContentRepository>();
        private readonly ILogger _logger = LogManager.GetLogger(typeof(FriendlyUrlItemListAttribute));

        public string UrlField { get; }
        public string ContentNameField { get; }

        public FriendlyUrlItemListAttribute(string urlField, string contentNameField)
        {
            if (string.IsNullOrEmpty(urlField) && string.IsNullOrEmpty(contentNameField))
            {
                throw new ArgumentNullException($"{nameof(urlField)} and {nameof(contentNameField)} can not be null at the same time.");
            }

            UrlField = urlField;
            ContentNameField = contentNameField;
        }

        public void CreateDisplayMetadata(DisplayMetadataProviderContext context)
        {
            var extendedMetadata = context.DisplayMetadata.AdditionalValues[ExtendedMetadata.ExtendedMetadataDisplayKey] as ExtendedMetadata;
            if (extendedMetadata == null)
            {
                return;
            }

            if (!string.IsNullOrEmpty(UrlField))
            {
                extendedMetadata.EditorConfiguration.Add("urlField", UrlField.ToCamelCase());
            }

            if (!string.IsNullOrEmpty(ContentNameField))
            {
                extendedMetadata.EditorConfiguration.Add("nameField", ContentNameField.ToCamelCase());
            }

            var model = extendedMetadata.Model as dynamic;
            // Test if property List exists on model
            try
            {
                if (model?.List == null)
                {
                    return;
                }
            }
            catch (RuntimeBinderException)
            {
                return;
            }

            // Dictionary contains mappings if both ContentReferences and URLs to friendly URLs and contents' name.
            var urlMaps = new Dictionary<string, object>(StringComparer.OrdinalIgnoreCase);
            PropertyInfo propUrl = null;

            foreach (var item in model.List)
            {
                if (propUrl == null)
                {
                    if (item.GetType().GetProperties() is IEnumerable<PropertyInfo> properties)
                        propUrl = properties.FirstOrDefault(prop =>
                            prop.Name.Equals(UrlField, StringComparison.InvariantCultureIgnoreCase));
                }

                var url = GetValue<Url>(propUrl, item);
                var surl = url != null && !url.IsEmpty() ? url.ToString() : string.Empty;

                if (!string.IsNullOrWhiteSpace(surl) && !urlMaps.ContainsKey(surl))
                {
                    // Get content reference from provided url
                    try
                    {
                        ContentReference contentRef =
                            PermanentLinkUtility.FindContentReference(PermanentLinkUtility.GetGuid(url));
                        if (surl != null)
                        {
                            if (!ContentReference.IsNullOrEmpty(contentRef) &&
                                _contentRepository.TryGet<IContent>(contentRef, out var content))
                            {
                                urlMaps.Add(surl, new
                                {
                                    url = UrlResolver.Current.GetUrl(content),
                                    contentName = content.Name
                                });
                            }
                            else
                            {
                                urlMaps.Add(surl, new
                                {
                                    url = surl,
                                    contentName = string.Empty
                                });
                            }
                        }
                    }
                    catch (Exception e)
                    {
                        _logger.Error(e.StackTrace);
                    }
                }
            }

            // Add our URL mappings to the metadata.
            extendedMetadata.EditorConfiguration.Add("urlMappings", urlMaps);
        }

        /// <summary>
        /// Gets the value of a property as the correct type.
        /// </summary>
        /// <typeparam name="T">Type of the property.</typeparam>
        /// <param name="property">The property.</param>
        /// <param name="item">The parent object.</param>
        /// <returns>The property value.</returns>
        private static T GetValue<T>(dynamic property, dynamic item)
        {
            if (typeof(T).IsAssignableFrom(property.PropertyType))
            {
                return (T)property.GetValue(item, null);
            }

            return default;
        }
    }
}