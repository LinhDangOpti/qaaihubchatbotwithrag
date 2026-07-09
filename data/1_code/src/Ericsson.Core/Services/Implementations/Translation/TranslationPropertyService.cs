using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using EPiServer;
using EPiServer.Core;
using EPiServer.Core.Html.StringParsing;
using EPiServer.DataAbstraction;
using EPiServer.Framework.Cache;
using EPiServer.Framework.Localization;
using EPiServer.ServiceLocation;
using EPiServer.SpecializedProperties;
using Ericsson.Core.Business.Attributes;
using Ericsson.Core.Models.Pages.Abstractions;
using Ericsson.Core.Models.Translation;
using Ericsson.Core.Services.Interfaces.Translation;
using System.Collections;
using System.ComponentModel.DataAnnotations;

namespace Ericsson.Core.Services.Implementations.Translation;

[ServiceConfiguration(ServiceType = typeof(ITranslationPropertyService), Lifecycle = ServiceInstanceScope.Singleton)]
public class TranslationPropertyService(
    IContentLoader contentLoader,
    IPropertyDefinitionRepository propertyDefinitionRepository,
    ISynchronizedObjectInstanceCache cache)
    : ITranslationPropertyService
{

    public List<PropertyItem> ExtractProperties(IContent content)
    {
        var props = new List<PropertyItem>();
        // Get usable content properties
        var excludedProperties = GetExcludedProperties(content.GetType());
        var propertyDefinitionData = GetUsablePropertyDefinitionFromContentType(content.ContentTypeID, excludedProperties);

        props.AddRange(ExtractTextPropertiesFromContent(content, propertyDefinitionData));
        props.AddRange(ExtractTextPropertiesFromContentAreaRecursive(content, propertyDefinitionData));
        props.AddRange(ExtractTextFromLinkItemProperty(content, propertyDefinitionData));
        props.AddRange(ExtractTextFromXhtmlStringProperty(content, propertyDefinitionData));

        var listPropertyInfos = GetListPropertyFromContentType(content, propertyDefinitionData);
        if (listPropertyInfos.Count > 0)
        {
            props.AddRange(ExtractTextFromListProperty(content, propertyDefinitionData, listPropertyInfos));
        }

        return props;
    }

    private Dictionary<string, PropertyDefinitionData> GetUsablePropertyDefinitionFromContentType(int contentTypeId, IList<PropertyInfo> excludedProperties)
    {
        var result = new Dictionary<string, PropertyDefinitionData>();
        var propertyDefinitions = propertyDefinitionRepository.List(contentTypeId);
        foreach (var propertyDefinition in propertyDefinitions)
        {
            if (excludedProperties.Any(ep => ep.Name.Equals(propertyDefinition.Name)))
            {
                continue;
            }
            result.Add(propertyDefinition.Name, new PropertyDefinitionData()
            {
                DisplayName = propertyDefinition.EditCaption,
                GroupName = propertyDefinition.Tab.LocalizedName,
                Order = propertyDefinition.FieldOrder
            });
        }
        return result;
    }

    private IList<PropertyInfo> GetExcludedProperties(Type type)
    {
        var cacheKey = $"TranslationPropertyService_ExcludedProperties_{type.FullName}";
        if (cache.TryGet(cacheKey, ReadStrategy.Immediate,
            out IList<PropertyInfo> excludedProperties))
        {
            return excludedProperties;
        }

        var properties = type.GetProperties();
        var excludeProperties = properties
            .Where(p => p.GetCustomAttributes<NotShowInTranslationView>().Any()).ToList();

        // Add excluded properties from the content type into cache with 60 days expiration
        cache.Insert(cacheKey, excludeProperties,
            new CacheEvictionPolicy(new TimeSpan(60, 0, 0, 0), CacheTimeoutType.Absolute));
        return excludeProperties;
    }

    private List<PropertyItem> ExtractTextPropertiesFromContentAreaRecursive(IContent content,
        Dictionary<string, PropertyDefinitionData> propertyDefinitionData)
    {
        var props = new List<PropertyItem>();
        foreach (var propertyData in content.Property)
        {
            // Skip non-usable property from  property definition
            if (!propertyDefinitionData.TryGetValue(propertyData.Name, out var propertyDefinition)) continue;
            // Skip if property is not ContentArea or is empty
            if (propertyData.Value is not ContentArea {IsEmpty: false} contentArea) continue;
            var nestedContents = new List<ContentDisplay>();
            foreach (var item in contentArea.FilteredItems)
            {
                var childContent = contentLoader.Get<IContent>(item.ContentLink);
                if (!childContent.GetType().IsAssignableTo(typeof(PublicContentPage)))// hide page from content area
                {
                    nestedContents.Add(new ContentDisplay()
                    {
                        ContentName = childContent.Name,
                        ContentId = childContent.ContentLink.ID,
                        Properties = ExtractProperties(childContent)
                    });
                }
            }

            if (nestedContents.Count == 0) continue;
            var container = new PropertyItem()
            {
                PropertyName = propertyDefinition.DisplayName,
                GroupName = propertyDefinition.GroupName,
                Order = propertyDefinition.Order,
                NestedContents = nestedContents
            };

            props.Add(container);
        }

        return props;
    }

    private List<PropertyItem> ExtractTextPropertiesFromContent(IContent content, Dictionary<string, PropertyDefinitionData> propertyDefinitionData)
    {
        var result = new List<PropertyItem>();
        foreach (var property in content.Property)
        {
            // Skip non-usable property from  property definition
            if (!propertyDefinitionData.TryGetValue(property.Name, out var propertyDefinition)) continue;
            // Skip if property is not string or is null
            if (property.PropertyValueType != typeof(string) || property.Value == null) continue;
            result.Add(new PropertyItem()
            {
                PropertyName = property.TranslateDisplayName(),
                PropertyStringValue = property.Value?.ToString(),
                GroupName = propertyDefinition?.GroupName,
                Order = propertyDefinition?.Order ?? 0
            });
        }

        return result;
    }

    private List<PropertyItem> ExtractTextFromXhtmlStringProperty(IContent content, Dictionary<string, PropertyDefinitionData> propertyDefinitionData)
    {
        var result = new List<PropertyItem>();

        foreach (var property in content.Property)
        {
            // Skip non-usable property from  property definition
            if (!propertyDefinitionData.TryGetValue(property.Name, out var propertyDefinition)) continue;
            // Skip if property is not string or is null
            if (property.PropertyValueType != typeof(XhtmlString) || property.Value == null) continue;
            var propertyItem = new PropertyItem
            {
                GroupName = propertyDefinition?.GroupName,
                PropertyName = propertyDefinition?.DisplayName,
                Order = propertyDefinition?.Order ?? 0
            };

            var propertyValue = new StringBuilder();
            if (property.Value is XhtmlString xhtmlString)
            {
                foreach (var fragment in xhtmlString.Fragments)
                {
                    switch (fragment)
                    {
                        case StaticFragment staticFragment:
                            propertyValue.AppendLine(staticFragment.InternalFormat);
                            break;
                        case ContentFragment contentFragment:
                            {
                                if (ContentReference.IsNullOrEmpty(contentFragment.ContentLink)) continue;
                                var childContent = contentLoader.Get<IContent>(contentFragment.ContentLink);
                                // Skip page content from xhtml string
                                if (childContent.GetType().IsAssignableTo(typeof(PublicContentPage))) continue;

                                propertyItem.NestedContents.Add(new ContentDisplay
                                {
                                    ContentName = childContent.Name,
                                    ContentId = childContent.ContentLink.ID,
                                    Properties = ExtractProperties(childContent)
                                });
                                break;
                            }
                    }
                }
            }

            propertyItem.PropertyStringValue = propertyValue.ToString();
            result.Add(propertyItem);
        }

        return result;
    }

    private List<PropertyItem> ExtractTextFromLinkItemProperty(IContent content,
        Dictionary<string, PropertyDefinitionData> propertyDefinitionData)
    {
        var result = new List<PropertyItem>();
        foreach (var property in content.Property)
        {
            // Skip non-usable property from  property definition
            if (!propertyDefinitionData.TryGetValue(property.Name, out var propertyDefinition)) continue;
            // Skip if property is not LinkItem or is null
            if (property.PropertyValueType != typeof(LinkItem) || property.Value == null) continue;
            result.Add(new PropertyItem()
            {
                PropertyName = property.TranslateDisplayName(),
                PropertyStringValue = property.Value is LinkItem linkItem ? linkItem.Text : "",
                GroupName = propertyDefinition?.GroupName,
                Order = propertyDefinition?.Order ?? 0
            });
        }

        return result;
    }

    private List<ListProperty> GetListPropertyFromContentType(IContent content,
        Dictionary<string, PropertyDefinitionData> propertyDefinitionData)
    {
        var cacheKey = $"TranslationPropertyService_ListProperty_{content.ContentTypeID}";
        if (cache.TryGet(cacheKey, ReadStrategy.Immediate,
            out List<ListProperty> result))
        {
            return result;
        }

        var props = new List<ListProperty>();
        foreach (var property in content.Property)
        {
            // Skip non-usable property from  property definition
            if (!propertyDefinitionData.TryGetValue(property.Name, out var propertyDefinition)) continue;
            // Skip non list property from content
            if (property.Value is not IList propertyValue) continue;

            // Get item type of list property
            var itemType = propertyValue!.GetType().GetGenericArguments()[0];

            if (itemType.Assembly.GetName().Name != "Ericsson.Core")
            {
                continue;
            }

            // Get all string properties from the list item type
            var stringProperties = itemType.GetProperties()
                .Where(p => p.PropertyType == typeof(string)).ToList();
            if (stringProperties.Count == 0) continue;

            // Create a list property item for each string property
            var listPropertyItem = new List<ListPropertyItem>();
            foreach (var stringProperty in stringProperties)
            {
                var displayAttribute = stringProperty.CustomAttributes.FirstOrDefault(p => p.AttributeType.IsAssignableFrom(typeof(DisplayAttribute)));
                var displayName = displayAttribute?.NamedArguments?.FirstOrDefault(attr => attr.MemberName == "Name").TypedValue.Value?.ToString() ?? stringProperty.Name;

                // list property item display name is a localization key
                if (displayName.StartsWith('/'))
                {
                    displayName = LocalizationService.Current.GetString(displayName);
                }

                listPropertyItem.Add(new ListPropertyItem()
                {
                    DisplayName = displayName,
                    PropertyInfo = stringProperty
                });
            }

            if (listPropertyItem.Count == 0) continue;

            // Add list property to result
            props.Add(new ListProperty()
            {
                Name = property.Name,
                DisplayName = propertyDefinition.DisplayName,
                Items = listPropertyItem
            });
        }

        cache.Insert(cacheKey, props,
            new CacheEvictionPolicy(new TimeSpan(60, 0, 0, 0), CacheTimeoutType.Absolute));
        return props;
    }

    private List<PropertyItem> ExtractTextFromListProperty(IContent content, Dictionary<string, PropertyDefinitionData> propertyDefinitionData, List<ListProperty> listProperties)
    {
        var result = new List<PropertyItem>();
        foreach (var listProperty in listProperties)
        {
            if (content.Property[listProperty.Name].Value is not IList listPropertyValue) continue;

            // create a list property item for each property list
            var propertyList = new List<PropertyItem>();
            foreach (var value in listPropertyValue)
            {
                foreach (var item in listProperty.Items)
                {
                    var propValue = item.PropertyInfo.GetValue(value)?.ToString();
                    if (string.IsNullOrEmpty(propValue)) continue;
                    propertyList.Add(new PropertyItem()
                    {
                        PropertyName = item.DisplayName,
                        PropertyStringValue = propValue,
                    });
                }
            }
            if (propertyList.Count == 0) continue;
            var propertyDefinition = propertyDefinitionData[listProperty.Name];
            // Add property list to result
            result.Add(new PropertyItem
            {
                PropertyName = listProperty.DisplayName,
                GroupName = propertyDefinition?.GroupName,
                Order = propertyDefinition?.Order ?? 0,
                PropertyListValue = propertyList
            });
        }

        return result;
    }
}