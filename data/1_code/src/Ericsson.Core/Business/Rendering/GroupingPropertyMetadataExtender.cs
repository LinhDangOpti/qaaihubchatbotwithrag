using EPiServer;
using EPiServer.Core;
using EPiServer.Framework.Localization;
using EPiServer.ServiceLocation;
using EPiServer.Shell.ObjectEditing;
using Ericsson.Core.Business.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Ericsson.Core.Business.Rendering
{
    /// <summary>
    /// Customize editor UI when render group header and footer
    /// </summary>
    [ServiceConfiguration(IncludeServiceAccessor = false)]
    public class GroupingPropertyMetadataExtender : IMetadataExtender
    {
        private readonly LocalizationService _localizationService;

        public GroupingPropertyMetadataExtender(LocalizationService localizationService)
        {
            _localizationService = localizationService;
        }

        public void ModifyMetadata(ExtendedMetadata metadata, IEnumerable<Attribute> attributes)
        {
            var contenTypeName = string.Empty;
            foreach (var property in metadata.Properties)
            {
                var groupingHeader = property.Attributes.OfType<GroupingHeaderAttribute>().FirstOrDefault();
                if (groupingHeader != null)
                {
                    if (string.IsNullOrWhiteSpace(contenTypeName))
                    {
                        contenTypeName = ((IContentData)property.Parent.Model).GetOriginalType().Name;
                    }

                    var headerKey = $"/contenttypes/{contenTypeName}/properties/{property.PropertyName}/groupingHeader";
                    var helpTextKey = $"/contenttypes/{contenTypeName}/properties/{property.PropertyName}/groupingHelpText";
                    var title = _localizationService.GetString(headerKey, groupingHeader.Title);
                    var helpText = _localizationService.GetString(helpTextKey, groupingHeader.HelpText);

                    property.EditorConfiguration["groupingHeader"] = new
                    {
                        title,
                        helpText,
                        groupingHeader.ClassName,
                        groupingHeader.Tag,
                        groupingHeader.HelpTextClassName,
                        groupingHeader.HelpTextTag
                    };
                }

                var groupingFooter = property.Attributes.OfType<GroupingFooterAttribute>().FirstOrDefault();
                if (groupingFooter != null)
                {
                    if (string.IsNullOrWhiteSpace(contenTypeName))
                    {
                        contenTypeName = ((IContentData)property.Parent.Model).GetOriginalType().Name;
                    }

                    property.EditorConfiguration["groupingFooter"] = new
                    {
                        groupingFooter.CssClassName
                    };
                }
            }
        }
    }
}