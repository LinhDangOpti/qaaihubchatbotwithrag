using EPiServer.Shell.ObjectEditing;
using EPiServer.Shell.ObjectEditing.EditorDescriptors;
using System;
using System.Collections.Generic;
using System.Linq;
using EPiServer.Web;
using Ericsson.Core.Business.Attributes;
using TextareaEditorDescriptor = EPiServer.Cms.Shell.UI.ObjectEditing.EditorDescriptors.TextareaEditorDescriptor;

namespace Ericsson.Core.Business.EditorDescriptors
{
    // This descriptor will override default styling for textarea field 
    // It will merge the default styling with styling get through TextAreaStylesAttribute
    // Context: to style for some specific textarea field (like Preamble of Small Hero)
    [EditorDescriptorRegistration(EditorDescriptorBehavior = EditorDescriptorBehavior.OverrideDefault, TargetType = typeof(string), UIHint = UIHint.Textarea)]
    public class MediumTextAreaEditorDescriptor : TextareaEditorDescriptor
    {
        public override void ModifyMetadata(ExtendedMetadata metadata, IEnumerable<Attribute> attributes)
        {
            base.ModifyMetadata(metadata, attributes);
            
            var attribute = attributes.OfType<TextareaStylesAttribute>().FirstOrDefault();
            
            if (attribute == null)
                return;
            
            var previousStyles = metadata.EditorConfiguration.TryGetValue("style", out var style) ? style?.ToString() ?? string.Empty : string.Empty;
            var attributeStyles = attribute.Styles ?? string.Empty;
            
            metadata.EditorConfiguration["style"] = string.Concat(previousStyles, attributeStyles);
        }
    }
}